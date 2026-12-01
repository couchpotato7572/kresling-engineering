"""Independent mesh coupons and assembly-state checks; not an Onshape compiler."""
import math,json,unittest
from dataclasses import dataclass,replace
from pathlib import Path
import numpy as np
from shapely.geometry import Polygon,MultiPoint,box
import manifold3d as mesh
import verify_geometry as v
import geometry_test_utils as u
import verify_refinements as r
from verify_connections_v3 import seam_edges,module_edges,eyelet_row,Eyelet

@dataclass
class Settings:
    width:float=6
    reach:float=6
    thickness:float=.8
    clearance:float=.2
    wall:float=1.2
    radius:float=.2
    position:float=.5
    count:int=1
    pin:float=3
    fingers:int=3
    hook:float=.6
    positions:int=4
    pitch:float=4
    selected:int=2
    countersink:bool=False
    reverse:bool=False
    swap:bool=False
    exterior:bool=False
    standoff:float=0


def rounded(poly,radius):
    pts=np.asarray(poly.exterior.coords)[:-1];arcs=[]
    for i,p in enumerate(pts):
        a=v.unit(pts[i-1]-p);b=v.unit(pts[(i+1)%len(pts)]-p);half=math.acos(np.clip(a@b,-1,1))/2
        tangent=radius/math.tan(half);center=p+radius/math.sin(half)*v.unit(a+b)
        start=p+tangent*a;end=p+tangent*b;r0=v.unit(start-center);r1=v.unit(end-center)
        sweep=math.atan2((r0[0]*r1[1]-r0[1]*r1[0]),r0@r1)
        arcs.append((tangent,np.array([center+radius*(math.cos(t*sweep)*r0+math.sin(t*sweep)*np.array([-r0[1],r0[0]])) for t in np.linspace(0,1,12)])))
    for i,(tangent,_) in enumerate(arcs):assert tangent+arcs[(i+1)%len(arcs)][0]<np.linalg.norm(pts[(i+1)%len(pts)]-pts[i])-1e-5,'corner radius'
    out=Polygon(np.vstack([arc for _,arc in arcs]));assert out.is_valid,'rounded profile invalid';return out


def frame(c,faces,g,cr,d,span,minx,maxx,half):
    a,b=faces[cr['a']],faces[cr['b']];ra=dict(a,p=a['ref_p'],n=a['ref_n']);rb=dict(b,p=b['ref_p'],n=b['ref_n'])
    i=cr['ia'];p0,p1=(ra['p'][i],ra['p'][(i+1)%len(ra['p'])]) if ra['ids'][i]<ra['ids'][(i+1)%len(ra['p'])] else (ra['p'][(i+1)%len(ra['p'])],ra['p'][i])
    if d.reverse != d.exterior:p0,p1=p1,p0
    ev=v.unit(p1-p0);y=(-1 if d.exterior else 1)*v.unit(ra['n']+rb['n']);x=v.unit(np.cross(ev,y));ua,ub=v.inward(ra,i),v.inward(rb,cr['ib'])
    if x@ub<0:x=-x
    ga,gb=g[cr['a']][i],g[cr['b']][cr['ib']]
    interval=[c.relief,np.linalg.norm(p1-p0)-c.relief]
    v.clip(interval,ra,i,g[cr['a']],p0,ev,ua,ga,replace(c,corner=d.radius));v.clip(interval,rb,cr['ib'],g[cr['b']],p0,ev,ub,gb,replace(c,corner=d.radius))
    available=interval[1]-interval[0];used=d.count*span+(d.count-1)*d.clearance
    assert available>=used,'connection span does not fit'
    maxx=max(abs(minx),abs(maxx))+d.wall
    bottom=max(max(((0 if d.exterior else face['t'])+d.clearance+maxx*abs(x@face['n']))/(y@((-1 if d.exterior else 1)*face['n'])) for face in [ra,rb]),d.wall+d.clearance+.1)+d.standoff
    height=bottom+half+d.wall+d.clearance
    stations=[interval[0]+(available-used)*d.position+i*(span+d.clearance)+span/2 for i in range(d.count)]
    return dict(p0=p0,ev=ev,x=x,y=y,a=ra,b=rb,ua=ua,ub=ub,ga=ga,gb=gb,root=max(c.overlap,.8),height=height,half=half,stations=stations)


def section(poly,origin,x,y,axis,length):
    return v.extrude(np.array([origin+a*x+b*y for a,b in np.asarray(poly.exterior.coords)[:-1]]),axis,length)

def rr(poly,origin,x,y,axis,length,radius):return section(rounded(poly,radius),origin,x,y,axis,length)

def mount(raw,F,side,start,length,left,right,top,owner,faces,c,d):
    face=F['a'] if side==0 else F['b'];inside=F['ua'] if side==0 else F['ub'];gap=F['ga'] if side==0 else F['gb'];origin=F['p0']+start*F['ev'];x,y=F['x'],F['y']
    root=u.rectangle(origin,inside,face['n'],gap,gap+F['root'],face['t']-.8,face['t']);root=np.column_stack([(root-origin)@x,(root-origin)@y])
    xmin,ymin=root.min(axis=0);xmax=root[:,0].max();normal=(-1 if d.exterior else 1)*face['n'];bed=(max(-left*(x@normal),-right*(x@normal))+.05)/(y@normal)
    route=max(bed,min(ymin,F['height']-F['half']-d.clearance-d.wall));assert route+d.wall<=F['height']-F['half']-d.clearance+1e-6,'support bed route'
    foot=box(xmin,route,xmax,route+d.wall);support=MultiPoint(np.vstack([root,np.asarray(foot.exterior.coords)[:-1]])).convex_hull
    support=support.union(box(min(left,xmin),route,max(right,xmax),route+d.wall)).union(box(left,route,right,F['height']+top))
    body=raw+section(support,origin,x,y,F['ev'],length)
    assert len(u.components(body))==1,'floating connection support'
    return r.map_solid(body,faces[owner]),owner


def window(origin,x,y,z,width,height,wall,c):
    return rr(box(-height/2-wall,-width/2-wall,height/2+wall,width/2+wall),origin,y,z,x,wall,min(.2,wall/4))-rr(box(-height/2,-width/2,height/2,width/2),origin-.1*x,y,z,x,wall+.2,min(.15,c/2))


def build_pair(c,faces,g,cr,kind,d=Settings()):
    if d.swap:cr=dict(a=cr['b'],b=cr['a'],ia=cr['ib'],ib=cr['ia'])
    W,L,T,C,B=d.width,d.reach,d.thickness,d.clearance,d.wall
    parts=[];pins=[]
    if kind in ['finger','pin','bolt']:
        dia=d.pin;count=d.fingers if kind=='finger' else 3;lug=(W-(count-1)*C)/count;bore=dia/2+C;R=max(bore+B,3+B if kind=='bolt' and d.countersink else 0);extra=0 if kind=='bolt' else 2*B+.8
        assert count%2 and lug>=.8
        F=frame(c,faces,g,cr,d,W+extra+2*B+2*C,-R-B,R+B,R)
        for station in F['stations']:
            start=station-W/2
            for finger in range(count):
                side=finger%2;owner=cr['a'] if side==0 else cr['b'];s=start+finger*(lug+C);origin=F['p0']+s*F['ev']+F['height']*F['y']
                raw=rr(box(-R,-R,R,R),origin,F['x'],F['y'],F['ev'],lug,d.radius) if kind=='finger' else u.cylinder(origin,F['ev'],R,lug)
                part,_=mount(raw,F,side,s,lug,-R-B if side==0 else R-.05,-R+.05 if side==0 else R+B,R,owner,faces,c,d)
                oc=r.map_reference(faces[owner],origin);axis=v.unit(r.map_reference(faces[owner],origin+F['ev'])-oc)
                part-=u.cylinder(oc-.1*axis,axis,bore,lug+.2)
                if kind=='bolt' and d.countersink and station==F['stations'][0] and finger==0:
                    assert lug>=1+.8
                    xx=v.unit(np.cross(axis,[1,0,0]) if abs(axis[0])<.9 else np.cross(axis,[0,1,0]));yy=np.cross(axis,xx)
                    cone=mesh.Manifold.cylinder(1.05,3,bore,48).transform(np.column_stack([xx,yy,axis,oc-.05*axis]));part-=cone
                parts.append((part,owner))
        if kind!='bolt':
            start=F['stations'][0]-W/2;po=F['p0']+(start-C)*F['ev']+F['height']*F['y'];length=F['stations'][-1]-F['stations'][0]+W+2*C+extra
            pin=u.cylinder(po-B*F['ev'],F['ev'],dia/2+B,B+.05)+u.cylinder(po,F['ev'],dia/2,length)
            cross=v.unit(np.cross(F['ev'],[1,0,0]) if abs(F['ev'][0])<.9 else np.cross(F['ev'],[0,1,0]))
            pin-=u.cylinder(po+(length-B-.4)*F['ev']-dia*cross,cross,.4,2*dia);pins.append(pin)
    elif kind=='snap':
        E=d.hook;F=frame(c,faces,g,cr,d,W+2*B+2*C,-L-B,2*B,T/2+E+B+C)
        assert E>C+.2 and 1.5*T*E/L**2<=.04
        for station in F['stations']:
            mid=F['p0']+station*F['ev']+F['height']*F['y'];start=station-W/2;tooth=B+C
            poly=Polygon([(-L-.05,-T/2),(tooth+E,-T/2),(tooth+E+B,0),(tooth+E,T/2+E),(tooth,T/2+E),(tooth,T/2),(-L-.05,T/2)])
            raw=rr(poly,mid-W/2*F['ev'],F['x'],F['y'],F['ev'],W,min(d.radius,T/4,E/4))
            parts.append(mount(raw,F,0,start,W,-L-B,-L,T/2,cr['a'],faces,c,d))
            raw=window(mid-E/2*F['y'],F['x'],F['y'],F['ev'],W+2*C,T+E+2*C,B,C)
            parts.append(mount(raw,F,1,start-C-B,W+2*C+2*B,B-.05,2*B,-T/2-E-C-B/2,cr['b'],faces,c,d))
    elif kind=='strap':
        postD=2.4;holeR=postD/2+C;headR=postD/2+B/2;button=2*B+headR;first=button-(d.selected-1)*d.pitch;last=first+(d.positions-1)*d.pitch;left=min(-L,first-holeR-B);right=last+holeR+B
        assert d.pitch>=2*holeR+.8 and W>=2*holeR+1.6 and headR>holeR+.1
        F=frame(c,faces,g,cr,d,W+2*C+2*B,left-B,right+B,T+2*B+C)
        for station in F['stations']:
            mid=F['p0']+station*F['ev']+F['height']*F['y'];start=station-W/2
            raw=rr(box(left,-W/2,right,W/2),mid-T/2*F['y'],F['x'],F['ev'],F['y'],T,min(d.radius,T/4))
            part,owner=mount(raw,F,0,start,W,left-B,left+.05,T/2,cr['a'],faces,c,d)
            for h in range(d.positions):
                hc=r.map_reference(faces[owner],mid+(first+h*d.pitch)*F['x']-(T/2+.1)*F['y']);axis=v.unit(r.map_reference(faces[owner],mid+F['y'])-r.map_reference(faces[owner],mid));part-=u.cylinder(hc,axis,holeR,T+.2)
            parts.append((part,owner))
            raw=window(mid,F['x'],F['y'],F['ev'],W+2*C,T+2*C,B,C)
            raw+=section(box(B-.05,-W/2-C-B,button+headR+B,W/2+C+B),mid-(T/2+C+B)*F['y'],F['x'],F['ev'],F['y'],B)
            raw+=u.cylinder(mid+button*F['x']-(T/2+C+.05)*F['y'],F['y'],postD/2,T+2*C+.1)
            raw+=u.cylinder(mid+button*F['x']+(T/2+C)*F['y'],F['y'],headR,B)
            parts.append(mount(raw,F,1,start-C-B,W+2*C+2*B,button+headR+B-.05,button+headR+2*B,-T/2-C,cr['b'],faces,c,d))
    elif kind=='hook_slot':
        nr=d.pin/2;hr=nr+B;shift=max(W/2,2*hr+B);hx=hr+C+B;z0=-shift-hr-C-B;z1=hr+C+B
        F=frame(c,faces,g,cr,d,z1-z0+2*C,-hx-B,hx+B,2*B+C)
        for station in F['stations']:
            cs=station-(z0+z1)/2;mid=F['p0']+cs*F['ev']+F['height']*F['y']
            raw=rr(box(-hx-B,-hr-B,nr+B,hr+B),mid-(B+C)*F['y'],F['x'],F['ev'],F['y'],B,d.radius)
            raw+=u.cylinder(mid-(C+.05)*F['y'],F['y'],nr,B+2*C+.1);raw+=u.cylinder(mid+(B+C)*F['y'],F['y'],hr,B)
            parts.append(mount(raw,F,0,cs-hr-B,2*(hr+B),-hx-B,-hx+.05,-C,cr['a'],faces,c,d))
            raw=rr(box(-hx,z0,hx,z1),mid,F['x'],F['ev'],F['y'],B,d.radius)
            part,owner=mount(raw,F,1,cs+z0,z1-z0,hx-.05,hx+B,B,cr['b'],faces,c,d)
            mb=r.map_reference(faces[owner],mid);my=v.unit(r.map_reference(faces[owner],mid+F['y'])-mb);mx=v.unit(r.map_reference(faces[owner],mid+F['x'])-mb);mz=v.unit(r.map_reference(faces[owner],mid+F['ev'])-mb)
            part-=u.cylinder(mb-shift*mz-.1*my,my,hr+C,B+.2)
            part-=rr(box(-nr-C,-shift,nr+C,nr+C),mb-.1*my,mx,mz,my,B+.2,min(.15,C/2))
            nib=min(.4,B/3)
            for sign in [-1,1]:
                x0=-nr-C-B/2 if sign<0 else nr+C-nib;x1=-nr-C+nib if sign<0 else nr+C+B/2
                part+=rr(box(x0,-nr-C-B,x1,-nr-C),mb,mx,mz,my,B,min(.15,nib/3))
            parts.append((part,owner))
    else:raise ValueError(kind)
    return parts,pins


def validate_parts(c,faces,links,g,parts,pins,net=False,modular=False,allow_below=False):
    panels=[v.extrude(v.inset(f,gs),f['n'],f['t']) for f,gs in zip(faces,g)]
    for i,(part,owner) in enumerate(parts):
        assert len(u.components(part))==1,'connection disconnected'
        assert u.vol(part^panels[owner])>1e-7,'missing owner overlap'
        for j,panel in enumerate(panels):
            if j!=owner:assert u.vol(part^panel)<1e-7,f'connection hits panel {j}'
        for other,_ in parts[:i]:assert u.vol(part^other)<1e-7,'mating parts intersect'
        if net and not allow_below:assert part.to_mesh().vert_properties[:,2].min()>=-1e-4,'connection below bed'
    webs=[]
    for l in links:
        if modular and faces[l['a']]['cell']!=faces[l['b']]['cell']:continue
        fa,fb,p0,ev,ua,ub,ga,gb,interval=u.link_frame(c,faces,g,l)
        web=v.extrude(u.web_profile(c,fa,fb,p0+interval[0]*ev,ua,ub,ga,gb,l['outer'],net,c.hinge),ev,interval[1]-interval[0]);webs.append(web)
        for part,_ in parts:assert u.vol(part^web)<1e-7,'connection blocks hinge'
    if not net:
        fixed=u.union(panels+webs+[p for p,_ in parts])
        for pin in pins:assert u.vol(pin^fixed)<1e-7,'pin interference'
    return panels,webs


RESULTS=[]

class SingleMaterialTests(unittest.TestCase):
    def test_new_connections_reference_models(self):
        for kind in ['snap','finger','pin','hook_slot','strap','bolt']:
            for c in [v.Config(),v.Config(radius=40,top_radius=35,height=40,cells=2)]:
                for net in [False,True]:
                    with self.subTest(kind=kind,cells=c.cells,net=net):
                        faces,links,g=r.frames(c,net);parts=[];pins=[]
                        for cr in seam_edges(faces,c):
                            a,b=build_pair(c,faces,g,cr,kind);parts+=a;pins+=b
                        panels,webs=validate_parts(c,faces,links,g,parts,pins,net)
                        core=u.union(panels+webs+[part for part,_ in parts]);self.assertEqual(len(u.components(core)),1)
                        RESULTS.append(dict(connection=kind,cells=c.cells,mode='net' if net else 'folded',connected_core=True,assembly_pins=len(pins),nominal_interference=False,onshape_compilation='not performed',physical_assembly='not tested'))
    def test_module_mechanisms_and_alternating_rows(self):
        for kind in ['snap','finger','pin']:
            for c in [v.Config(cells=2),v.Config(cells=3,alternate=True,radius=40,top_radius=35,height=40)]:
                for net in [False,True]:
                    with self.subTest(kind=kind,cells=c.cells,net=net):
                        faces,links,g=r.frames(c,net)
                        if net:
                            cursor=0
                            for cell in range(c.cells):
                                selected=[f for f in faces if f['cell']==cell];pts=np.vstack([f['p'] for f in selected]);delta=np.array([cursor-pts[:,0].min(),-pts[:,1].min(),0])
                                for f in selected:f['p']+=delta;f['net_p']+=delta
                                cursor+=np.ptp(pts[:,0])+30
                        parts=[];pins=[]
                        for cr in module_edges(faces,c):
                            pp,pi=build_pair(c,faces,g,cr,kind,Settings(fingers=3));parts+=pp;pins+=pi
                        panels,webs=validate_parts(c,faces,links,g,parts,pins,net,True)
                        modules=[]
                        for cell in range(c.cells):
                            owned=[p for i,p in enumerate(panels) if faces[i]['cell']==cell]+[p for p,o in parts if faces[o]['cell']==cell]
                            for l in links:
                                if faces[l['a']]['cell']!=cell or faces[l['b']]['cell']!=cell:continue
                                fa,fb,p0,ev,ua,ub,ga,gb,interval=u.link_frame(c,faces,g,l)
                                owned.append(v.extrude(u.web_profile(c,fa,fb,p0+interval[0]*ev,ua,ub,ga,gb,l['outer'],net,c.hinge),ev,interval[1]-interval[0]))
                            body=u.union(owned);self.assertEqual(len(u.components(body)),1);modules.append(body)
                        self.assertEqual(len(u.components(u.union(modules))),c.cells)
    def test_countersink_and_multiple_positions(self):
        for c in [v.Config(radius=50,top_radius=50,height=70),v.Config(n=8,radius=60,top_radius=55,height=70)]:
            for kind in ['bolt','snap','finger','pin','strap','hook_slot']:
                with self.subTest(kind=kind,sides=c.n):
                    faces,links,g=r.frames(c,False);parts=[];pins=[]
                    for cr in seam_edges(faces,c):
                        pp,pi=build_pair(c,faces,g,cr,kind,Settings(count=2,countersink=True));parts+=pp;pins+=pi
                    validate_parts(c,faces,links,g,parts,pins,False)
    def test_snap_entry_and_retention_envelopes(self):
        d=Settings();slot_low=-d.thickness/2-d.hook-d.clearance;slot_high=d.thickness/2+d.clearance
        required=d.hook-d.clearance
        self.assertLessEqual(d.thickness/2+d.hook-required,slot_high+1e-9)
        self.assertGreaterEqual(-d.thickness/2-required,slot_low-1e-9)
        self.assertGreater(d.hook-d.clearance,.2)
        # This checks clearance for a deflected tip envelope, not material strain.
    def test_coupon_panels(self):
        for kind in ['snap','finger','pin','hook_slot','strap','bolt']:
            c=v.Config();pts=np.array([[-40,0,0],[0,0,0],[0,60,0],[-40,60,0],[40,0,0],[40,60,0]],float)
            faces=[v.face([0,1,2,3],pts,1.2,np.array([0,0,10]),0,0),v.face([1,4,5,2],pts,1.2,np.array([0,0,10]),0,11)]
            for face in faces:face['ref_p']=face['p'].copy();face['ref_n']=face['n'].copy();face['net_p']=face['p'].copy()
            faces[1]['p']+=np.array([100,0,0]);faces[1]['net_p']=faces[1]['p'].copy();g=[[0,.8,0,0],[0,0,0,.8]]
            with self.subTest(kind=kind):
                parts,pins=build_pair(c,faces,g,dict(a=0,b=1,ia=1,ib=3),kind)
                panels,_=validate_parts(c,faces,[],g,parts,[],True)
                for i in range(2):self.assertEqual(len(u.components(u.union([panels[i]]+[p for p,o in parts if o==i]))),1)
    def test_reverse_and_swapped_connections(self):
        c=v.Config(radius=45,top_radius=40,height=50)
        for kind in ['snap','finger','pin','strap','hook_slot','bolt']:
            for reverse,swap in [(True,False),(False,True),(True,True)]:
                with self.subTest(kind=kind,reverse=reverse,swap=swap):
                    f,l,g=r.frames(c,False);cr=seam_edges(f,c)[0];parts,pins=build_pair(c,f,g,cr,kind,Settings(reverse=reverse,swap=swap))
                    validate_parts(c,f,l,g,parts,pins,False)
    def test_multiple_knuckles_use_one_continuous_pin(self):
        c=v.Config(radius=50,top_radius=50,height=80);f,l,g=r.frames(c,False);cr=seam_edges(f,c)[0]
        for kind in ['finger','pin']:
            d=Settings(count=3,width=10,fingers=5);parts,pins=build_pair(c,f,g,cr,kind,d)
            self.assertEqual(len(pins),1)
            validate_parts(c,f,l,g,parts,pins,False)
            R=d.pin/2+d.clearance+d.wall;extra=2*d.wall+.8
            F=frame(c,f,g,cr,d,d.width+extra+2*d.wall+2*d.clearance,-R-d.wall,R+d.wall,R)
            start=F['stations'][0]-d.width/2-d.clearance;length=F['stations'][-1]-F['stations'][0]+d.width+2*d.clearance+extra
            po=F['p0']+start*F['ev']+F['height']*F['y'];fixed=u.union([p for p,_ in parts])
            shaft_sweep=u.cylinder(po-(length+d.wall)*F['ev'],F['ev'],d.pin/2,2*length+d.wall)
            head_sweep=u.cylinder(po-(length+2*d.wall)*F['ev'],F['ev'],d.pin/2+d.wall,length+2*d.wall)
            self.assertLess(u.vol(shaft_sweep^fixed),1e-7);self.assertLess(u.vol(head_sweep^fixed),1e-7)
    def test_large_model_and_broad_phase_enclosure(self):
        c=v.Config(n=12,cells=6,radius=60,top_radius=60,height=40,twist=40)
        faces,links,g=r.frames(c,True);panels=[];bounds=[];webs=[]
        for face,gs in zip(faces,g):
            panels.append(v.extrude(v.inset(face,gs),face['n'],face['t']))
            corners=np.vstack([face['p'],face['p']+face['t']*face['n']]);lo,hi=corners.min(axis=0),corners.max(axis=0);bounds.append((lo,hi))
            verts=panels[-1].to_mesh().vert_properties[:,:3]
            self.assertTrue(np.all(verts>=lo-1e-4) and np.all(verts<=hi+1e-4))
        for i,a in enumerate(panels):
            for j,b in enumerate(panels[i+1:],i+1):
                candidate=np.all(bounds[i][1]+1e-4>=bounds[j][0]) and np.all(bounds[j][1]+1e-4>=bounds[i][0])
                if not candidate:self.assertLess(u.vol(a^b),1e-7)
        for link in links:
            fa,fb,p0,ev,ua,ub,ga,gb,interval=u.link_frame(c,faces,g,link)
            webs.append(v.extrude(u.web_profile(c,fa,fb,p0+interval[0]*ev,ua,ub,ga,gb,link['outer'],True,c.hinge),ev,interval[1]-interval[0]))
        self.assertEqual(len(u.components(u.union(panels+webs))),1)
    def test_single_material_integral_webs_and_modifiers(self):
        for c in [v.Config(),v.Config(cells=3,alternate=True),v.Config(cells=3,top_radius=25)]:
            faces,links,g=r.frames(c,True);panels=[v.extrude(v.inset(f,gs),f['n'],f['t']) for f,gs in zip(faces,g)];webs=[]
            for l in links:
                fa,fb,p0,ev,ua,ub,ga,gb,interval=u.link_frame(c,faces,g,l)
                webs.append(v.extrude(u.web_profile(c,fa,fb,p0+interval[0]*ev,ua,ub,ga,gb,l['outer'],True,c.hinge),ev,interval[1]-interval[0]))
            self.assertEqual(len(u.components(u.union(panels+webs))),1)
            for i,l in enumerate(links):r.ribbon(c,faces,g,l,panels,[w for j,w in enumerate(webs) if i!=j])

if __name__=='__main__':
    result=unittest.main(exit=False,verbosity=2).result
    if result.wasSuccessful():Path('closure_validation_results.json').write_text(json.dumps(RESULTS,indent=2)+'\n')
    raise SystemExit(not result.wasSuccessful())
