"""Independent V3 CAD-design checks. Does not execute or compile FeatureScript."""
import json
import math
import unittest
from dataclasses import dataclass,replace
from pathlib import Path
import numpy as np
import verify_geometry as v
import geometry_test_utils as m
import verify_refinements as r

@dataclass
class Eyelet:
    count:int=2
    pitch:float=6
    auto:bool=False
    horizontal:bool=True
    stagger:bool=False
    width:float=5
    hole:float=2
    depth:float=5
    collar:float=.4
    projected:bool=False
    gap:float=.2


def clip_polygon(points,origin,inward):
    if len(points)==0:return np.empty((0,3))
    out=[]
    for a,b in zip(points,np.roll(points,-1,axis=0)):
        da=(a-origin)@inward;db=(b-origin)@inward
        if da>=-1e-9:out.append(a)
        if da*db<0:out.append(a+da/(da-db)*(b-a))
    return np.array(out)


def row_vector(f,e,d):
    ev=v.unit(f['p'][(e+1)%len(f['p'])]-f['p'][e])
    return r.row_direction(f) if d.horizontal else (ev if f['ids'][e]<f['ids'][(e+1)%len(f['ids'])] else -ev)


def feasible_region(f,e,g,c,d,pitch):
    row=row_vector(f,e,d);p0=f['p'][e];edge=f['p'][(e+1)%len(f['p'])]-p0;ev=v.unit(edge);u=v.inward(f,e)
    half=(d.count-1)*pitch/2;radius=d.width/2
    if d.projected:
        lo,hi=radius+c.clearance,np.linalg.norm(edge)-radius-c.clearance
        for j,point in enumerate(f['p']):
            if j==e:continue
            inward=v.inward(f,j);slope=ev@inward
            for width in [g[e],g[e]+c.overlap]:
                need=g[j]+c.clearance+radius*abs(ev@inward)+half*abs((row@ev)*(ev@inward))-(p0+width*u-point)@inward
                if abs(slope)<1e-9:
                    if need>1e-7:return np.empty((0,3))
                elif slope>0:lo=max(lo,need/slope)
                else:hi=min(hi,need/slope)
        if hi<lo+1e-5:return np.empty((0,3))
        return np.array([p0+lo*ev+(-d.depth+radius)*u,p0+hi*ev+(-d.depth+radius)*u])
    out=f['p'].copy()
    for i,point in enumerate(f['p']):
        inward=v.inward(f,i);out=clip_polygon(out,point+(g[i]+radius+max(.8,c.corner)+half*abs(row@inward))*inward,inward)
        if len(out)<3:return np.empty((0,3))
    out=clip_polygon(out,p0+(g[e]+d.depth)*u,u)
    if len(out)<3 or np.linalg.norm(np.cross(out[1]-out[0],out[2]-out[0]))<1e-7:return np.empty((0,3))
    return out


def closest(region,desired):
    if len(region)>2:
        face=dict(p=region,c=region.mean(axis=0))
        if all((desired-point)@v.inward(face,i)>=-1e-7 for i,point in enumerate(region)):return desired
    candidates=[]
    for a,b in zip(region,np.roll(region,-1,axis=0)):
        delta=b-a
        if delta@delta>1e-12:candidates.append(a+np.clip((desired-a)@delta/(delta@delta),0,1)*delta)
    return min(candidates,key=lambda p:np.linalg.norm(p-desired)) if candidates else region[0]


def at_level(region,origin,direction,level,desired):
    points=[]
    for a,b in zip(region,np.roll(region,-1,axis=0)):
        da=(a-origin)@direction-level;db=(b-origin)@direction-level
        if abs(da)<1e-7:points.append(a)
        if da*db<0:points.append(a+da/(da-db)*(b-a))
    assert points,'row level outside region'
    if len(points)==1:return points[0]
    a,b=max(((a,b) for a in points for b in points),key=lambda pair:np.linalg.norm(pair[1]-pair[0]))
    return closest(np.array([a,b]),desired)


def eyelet_row(f,e,g,peer,c,d=Eyelet(),first=True):
    pf,pe,pg=peer;minimum=max(d.width,d.hole+1.6)+d.gap
    assert d.width>=d.hole+1.6,'collar wall'
    low,high=minimum,max(np.linalg.norm(f['p'][(e+1)%len(f['p'])]-f['p'][e]),np.linalg.norm(pf['p'][(pe+1)%len(pf['p'])]-pf['p'][pe]))
    assert len(feasible_region(f,e,g,c,d,minimum)) and len(feasible_region(pf,pe,pg,c,d,minimum)),'count cannot fit minimum pitch'
    pitch=d.pitch
    if d.count>1 and (d.auto or pitch<minimum-1e-6 or not len(feasible_region(f,e,g,c,d,pitch)) or not len(feasible_region(pf,pe,pg,c,d,pitch))):
        for _ in range(24):
            trial=(low+high)/2
            if len(feasible_region(f,e,g,c,d,trial)) and len(feasible_region(pf,pe,pg,c,d,trial)):low=trial
            else:high=trial
        if d.auto:pitch=max(minimum,low-.001)
        assert minimum-1e-6<=pitch<=low+1e-6,f'pitch outside [{minimum}, {low}]'
    region=feasible_region(f,e,g,c,d,pitch);other=feasible_region(pf,pe,pg,c,d,pitch)
    p0=f['p'][e];p1=f['p'][(e+1)%len(f['p'])];u=v.inward(f,e)
    desired=(p0+p1)/2+((-d.depth+d.width/2) if d.projected else g[e]+d.depth)*u
    center=closest(region,desired);own_y=np.cross(f['n'],r.row_direction(f));other_y=np.cross(pf['n'],r.row_direction(pf))
    band=(region-f['p'][0])@own_y;other_band=(other-pf['p'][0])@other_y;offset=f['net_p'][0,1]-pf['net_p'][0,1]
    lo=max(min(band),min(other_band)-offset);hi=min(max(band),max(other_band)-offset)
    shared=False
    if d.horizontal and f['cell']==pf['cell'] and hi>=lo+1e-6:
        center=at_level(region,f['p'][0],own_y,(lo+hi)/2,desired);shared=True
    else:
        origin=p0 if f['ids'][e]<f['ids'][(e+1)%len(f['ids'])] else p1;direction=v.unit((p1 if np.allclose(origin,p0) else p0)-origin)
        po=pf['p'][pe];pq=pf['p'][(pe+1)%len(pf['p'])]
        other_origin=po if pf['ids'][pe]<pf['ids'][(pe+1)%len(pf['ids'])] else pq;other_direction=v.unit((pq if np.allclose(other_origin,po) else po)-other_origin)
        own_range=(region-origin)@direction;other_range=(other-other_origin)@other_direction
        lo=max(min(own_range),min(other_range));hi=min(max(own_range),max(other_range))
        if hi>=lo+1e-6:
            station=(lo+hi)/2
            if not d.horizontal and d.stagger:station=np.clip(station+(-.25 if first else .25)*pitch,lo,hi)
            center=at_level(region,origin,direction,station,desired)
    return np.array([center+(i-(d.count-1)/2)*pitch*row_vector(f,e,d) for i in range(d.count)]),pitch,shared


def seam_edges(f,c):
    return [cr for cr in m.adjacent_edges(f) if not(f[cr['a']]['cap'] or f[cr['b']]['cap']) and f[cr['a']]['cell']==f[cr['b']]['cell'] and abs(f[cr['a']]['order']-f[cr['b']]['order'])==2*c.n-1]


def module_edges(f,c,edge=0):
    return [cr for cr in m.adjacent_edges(f) if not(f[cr['a']]['cap'] or f[cr['b']]['cap']) and f[cr['a']]['cell']!=f[cr['b']]['cell'] and set([f[cr['a']]['ids'][cr['ia']]%c.n,f[cr['a']]['ids'][(cr['ia']+1)%len(f[cr['a']]['ids'])]%c.n])==set([edge,(edge+1)%c.n])]


RESULTS=[]
def record(kind,case,**data):RESULTS.append(dict(kind=kind,case=case,onshape_regeneration='not run',physical_assembly='not tested',**data))


class EyeletTests(unittest.TestCase):
    def test_count_spacing_layout_and_representation_matrix(self):
        cases=[(v.Config(),i) for i in [1,2,3,4]]+[(v.Config(radius=50,top_radius=45,height=60,cells=2),5),
            (v.Config(radius=70,top_radius=70,height=90),6),(v.Config(radius=100,top_radius=95,height=120),8),(v.Config(n=5,radius=45,top_radius=45,height=40),3),(v.Config(n=8,radius=45,top_radius=45,height=40),3)]
        for c,count in cases:
            for net in [True,False]:
                f,_,g=r.frames(c,net);panels=[v.extrude(v.inset(ff,gg),ff['n'],ff['t']) for ff,gg in zip(f,g)]
                for auto,horizontal in [(True,True),(False,True),(True,False),(False,False)]:
                    d=Eyelet(count=count,pitch=5.2,auto=auto,horizontal=horizontal)
                    with self.subTest(n=c.n,count=count,cells=c.cells,net=net,auto=auto,horizontal=horizontal):
                        for cr in seam_edges(f,c):
                            for idx,e,pidx,pe in [(cr['a'],cr['ia'],cr['b'],cr['ib']),(cr['b'],cr['ib'],cr['a'],cr['ia'])]:
                                face=f[idx];points,pitch,shared=eyelet_row(face,e,g[idx],(f[pidx],pe,g[pidx]),c,d,first=idx==cr['a'])
                                self.assertEqual(len(points),count)
                                if count>1:self.assertTrue(np.allclose(np.linalg.norm(np.diff(points,axis=0),axis=1),pitch))
                                if horizontal:self.assertLess(np.ptp((points-face['p'][0])@np.cross(face['n'],r.row_direction(face))),1e-7)
                                for point in points:
                                    for j,vertex in enumerate(face['p']):self.assertGreaterEqual((point-vertex)@v.inward(face,j)-g[idx][j],d.width/2+.8-1e-6)
                                collars=[m.cylinder(p,face['n'],d.width/2,face['t']+d.collar) for p in points]
                                cutters=[m.cylinder(p-.1*face['n'],face['n'],d.hole/2,face['t']+d.collar+.2) for p in points]
                                owner=m.union([panels[idx]]+collars)-m.union(cutters)
                                self.assertEqual(len(m.components(owner)),1)
                                for i,collar in enumerate(collars):
                                    for other in collars[:i]:self.assertLess(m.vol(collar^other),1e-7)
                                    for j,panel in enumerate(panels):
                                        if j!=idx:self.assertLess(m.vol(collar^panel),1e-7)
                                for cut in cutters:self.assertLess(m.vol(owner^cut),m.partition_tolerance(owner))
                        record('eyelets',f'{c.n} sides / {c.cells} cells / {count} per row',net=net,auto=auto,horizontal=horizontal,connected_owner=True,hole_count=count)
    def test_compact_manual_spacing_and_invalid_inputs(self):
        c=v.Config();f,_,g=r.frames(c);cr=seam_edges(f,c)[0];a,b,e,pe=cr['a'],cr['b'],cr['ia'],cr['ib']
        points,pitch,_=eyelet_row(f[a],e,g[a],(f[b],pe,g[b]),c,Eyelet(count=3,width=3,hole=1,pitch=3.2))
        self.assertEqual(len(points),3);self.assertAlmostEqual(pitch,3.2)
        near,_,_=eyelet_row(f[a],e,g[a],(f[b],pe,g[b]),c,Eyelet(count=2,width=3,hole=1,pitch=3.2,depth=.2))
        for point in near:
            for i,vertex in enumerate(f[a]['p']):self.assertGreaterEqual((point-vertex)@v.inward(f[a],i)-g[a][i],2.3-1e-6)
        for d in [Eyelet(count=2,pitch=4),Eyelet(count=6,pitch=6),Eyelet(width=2,hole=1)]:
            with self.subTest(settings=d),self.assertRaises(AssertionError):eyelet_row(f[a],e,g[a],(f[b],pe,g[b]),c,d)
        record('eyelets','compact 3.2 mm spacing',connected_owner=True,hole_count=3)
    def test_projected_tabs_and_staggered_legacy(self):
        c=v.Config(radius=45,top_radius=45,height=40);f,_,g=r.frames(c);cr=seam_edges(f,c)[0]
        for horizontal in [True,False]:
            d=Eyelet(count=3,auto=True,horizontal=horizontal,projected=True,stagger=True,depth=8)
            for idx,e,other,pe in [(cr['a'],cr['ia'],cr['b'],cr['ib']),(cr['b'],cr['ib'],cr['a'],cr['ia'])]:
                face=f[idx];points,_,_=eyelet_row(face,e,g[idx],(f[other],pe,g[other]),c,d,idx==cr['a']);p0=face['p'][e];ev=v.unit(face['p'][(e+1)%len(face['p'])]-p0);u=v.inward(face,e)
                parts=[v.extrude(v.inset(face,g[idx]),face['n'],face['t'])]
                for point in points:
                    base=p0+(point-p0)@ev*ev;depth=(point-base)@u
                    parts.extend([v.extrude(m.rectangle(base,ev,u,-d.width/2,d.width/2,min(depth,g[idx][e]+c.overlap),max(depth,g[idx][e]+c.overlap)),face['n'],face['t']),m.cylinder(point,face['n'],d.width/2,face['t'])])
                owner=m.union(parts)-m.union([m.cylinder(point-.1*face['n'],face['n'],d.hole/2,face['t']+.2) for point in points])
                self.assertEqual(len(m.components(owner)),1)
        record('eyelets','projected 3-tab horizontal and legacy',connected_owner=True,hole_count=3)


class JointTests(unittest.TestCase):
    def test_seam_dimensions_full_insertion_and_mating_solids(self):
        configs=[v.Config(),v.Config(n=5,radius=40,top_radius=40,height=40,twist=65),
                 v.Config(n=8,radius=40,top_radius=40,height=35,twist=85),v.Config(cells=2,top_radius=25)]
        for c in configs:
            for net in [True,False]:
                f,_,g=r.frames(c,net)
                for d in [r.Dovetail(count=1),r.Dovetail(),r.Dovetail(continuous=True),r.Dovetail(stop=True),
                          r.Dovetail(clearance=.1),r.Dovetail(depth=3,width=5,angle=20,clearance=.45),r.Dovetail(lead_in=.2)]:
                    with self.subTest(n=c.n,cells=c.cells,net=net,joint=d):
                        for cr in seam_edges(f,c):
                            parts=r.closure_parts(c,f,g,cr,d)
                            for i,(part,owner,_) in enumerate(parts):
                                self.assertEqual(len(m.components(part)),1)
                                panel=v.extrude(v.inset(f[owner],g[owner]),f[owner]['n'],f[owner]['t']);self.assertGreater(m.vol(part^panel),1e-7)
                                for other,_,_ in parts[:i]:self.assertLess(m.vol(part^other),1e-7)
                        record('dovetail',f'{c.n} sides / {c.cells} cells',net=net,count=1 if d.continuous else d.count,continuous=d.continuous,stop=d.stop,clearance=d.clearance,lead_in='conservative envelope only' if d.lead_in else 'off',fit='continuous envelope clear')
    def test_true_receiver_wall_survives_clearance(self):
        from shapely.geometry import Polygon,box
        for clearance in [.1,.2,.45]:
            d=r.Dovetail(width=5,depth=3,angle=20,clearance=clearance,wall=.8)
            neck=d.width-2*d.depth*math.tan(math.radians(d.angle));raw=Polygon([(0,-neck/2),(d.depth,-d.width/2),(d.depth,d.width/2),(0,neck/2)])
            cavity=r.rounded(raw.buffer(clearance,join_style='mitre'),d.radius+clearance)
            h=d.width/2+clearance/math.tan((math.pi/2-math.radians(d.angle))/2)+d.wall
            outer=r.rounded(box(-d.wall-clearance,-h,d.depth+clearance+d.wall,h),min(d.radius,d.wall/3))
            self.assertTrue(outer.buffer(1e-7).contains(cavity.buffer(d.wall-1e-3)))


def module_solids(c,net,spaced,d,edge=0):
    f,links,g=r.frames(c,net)
    if spaced:
        cursor=0
        for cell in range(c.cells):
            members=[face for face in f if face['cell']==cell];pts=np.vstack([face['p'] for face in members]);shift=np.array([cursor-pts[:,0].min(),-pts[:,1].min(),0])
            for face in members:face['p']=face['p']+shift;face['net_p']=face['net_p']+shift
            cursor+=np.ptp(pts[:,0])+14
    panels=[v.extrude(v.inset(face,gs),face['n'],face['t']) for face,gs in zip(f,g)]
    webs=[]
    for link in links:
        if f[link['a']]['cell']!=f[link['b']]['cell']:continue
        fa,fb,p0,ev,ua,ub,ga,gb,interval=m.link_frame(c,f,g,link)
        web=v.extrude(m.web_profile(c,fa,fb,p0+interval[0]*ev,ua,ub,ga,gb,link['outer'],net,c.hinge),ev,interval[1]-interval[0])
        webs.append((web,fa['cell']))
    for cr in module_edges(f,c,edge):
        for part,owner,_ in r.closure_parts(c,f,g,cr,d):
            if net and not d.exterior:assert part.to_mesh().vert_properties[:,2].min()>=-1e-4,'joint below bed'
            for j,panel in enumerate(panels):
                if j!=owner:assert m.vol(part^panel)<1e-7,'splice hits another panel; use spaced layout'
            for web,_ in webs:assert m.vol(part^web)<1e-7,'splice blocks an internal hinge'
            panels[owner]+=part
    modules=[]
    for cell in range(c.cells):
        parts=[panel for face,panel in zip(f,panels) if face['cell']==cell]+[web for web,owner in webs if owner==cell]
        module=m.union(parts);assert len(m.components(module))==1,'module disconnected';modules.append(module)
    for i,part in enumerate(modules):
        for other in modules[:i]:assert m.vol(part^other)<1e-7,'modules interfere'
    assert len(m.components(m.union(modules)))==c.cells,'modules fused'
    return modules


class ModuleTests(unittest.TestCase):
    def test_keyed_splices_keep_two_or_three_modules_separate(self):
        for c in [v.Config(cells=2),v.Config(cells=3,alternate=True),v.Config(cells=2,top_radius=25),v.Config(cells=3,schedule=[(35,29,65,0,0),(40,27,70,1,0),(35,25,65,2,0)])]:
            for net,spaced in [(False,False),(True,False),(True,True)]:
                for retention in ['none','stop','cord']:
                    d=r.Dovetail(count=1,stop=retention=='stop',width=6 if retention=='cord' else 4,depth=4 if retention=='cord' else 2,keeper=1.5 if retention=='cord' else 0)
                    with self.subTest(cells=c.cells,net=net,spaced=spaced,retention=retention):
                        if net and not spaced:
                            with self.assertRaisesRegex(AssertionError,'use spaced layout'):module_solids(c,net,spaced,d)
                            record('modules',f'{c.cells} cells / {retention}',net=net,spaced=spaced,intended_reject='hardware interferes in unspaced net')
                        else:
                            self.assertEqual(len(module_solids(c,net,spaced,d)),c.cells)
                            record('modules',f'{c.cells} cells / {retention}',net=net,spaced=spaced,expected_bodies=c.cells,connected_per_module=True,fit='continuous local insertion envelope clear')
    def test_module_clearances_and_edge_placements(self):
        c=v.Config(cells=2,radius=40,top_radius=35,height=40)
        for clearance in [.1,.4]:
            for edge in [0,3,5]:
                for net in [True,False]:
                    d=r.Dovetail(count=1,width=5,depth=3,angle=20,clearance=clearance)
                    with self.subTest(clearance=clearance,edge=edge,net=net):
                        self.assertEqual(len(module_solids(c,net,net,d,edge)),2)
                        record('modules','taper / alternate placement',net=net,spaced=net,expected_bodies=2,clearance=clearance,edge=edge,fit='continuous local insertion envelope clear')
    def test_multi_eyelet_module_lacing(self):
        for net in [True,False]:
            c=v.Config(cells=2,radius=45,top_radius=40,height=40);f,_,g=r.frames(c,net)
            for cr in module_edges(f,c):
                for idx,e,other,pe in [(cr['a'],cr['ia'],cr['b'],cr['ib']),(cr['b'],cr['ib'],cr['a'],cr['ia'])]:
                    points,_,_=eyelet_row(f[idx],e,g[idx],(f[other],pe,g[other]),c,Eyelet(count=3,auto=True))
                    self.assertEqual(len(points),3)
                    face=f[idx];panel=v.extrude(v.inset(face,g[idx]),face['n'],face['t'])
                    collars=[m.cylinder(point,face['n'],2.5,face['t']+.4) for point in points]
                    cutters=[m.cylinder(point-.1*face['n'],face['n'],1,face['t']+.6) for point in points]
                    owner=m.union([panel]+collars)-m.union(cutters)
                    self.assertEqual(len(m.components(owner)),1)
                    for cutter in cutters:self.assertLess(m.vol(owner^cutter),m.partition_tolerance(owner))
            record('module lacing','3 eyelets / side',net=net,hole_count=3)


if __name__=='__main__':
    result=unittest.main(exit=False,verbosity=2).result
    if result.wasSuccessful():Path('connection_validation_results.json').write_text(json.dumps(RESULTS,indent=2)+'\n')
    raise SystemExit(not result.wasSuccessful())
