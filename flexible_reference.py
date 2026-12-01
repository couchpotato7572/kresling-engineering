"""Independent continuous TPU/captive-anchor reference, not FeatureScript execution."""
from dataclasses import dataclass
import math
import numpy as np
import verify_geometry as v
import geometry_test_utils as u
from geometry_test_utils import rectangle, cylinder, union, vol

@dataclass
class Anchor:
    shaft:float=1.6
    head:float=2.6
    head_h:float=.4
    embed:float=2.2
    beam:float=1.2
    pitch:float=5
    count:int=2
    ligament:float=.6
    key:bool=False

def clip_circle(interval,f,g,origin,ev,offset,radius):
    for i,p in enumerate(f['p']):
        u=v.inward(f,i);need=g[i]+radius-(origin+offset-p)@u;slope=ev@u
        if abs(slope)<1e-9:assert need<1e-6,'anchor head edge ligament'
        elif slope>0:interval[0]=max(interval[0],need/slope)
        else:interval[1]=min(interval[1],need/slope)
    return interval

def anchor(f,base,ev,u,gap,outer,t,c,a):
    center=base+(gap+a.embed)*u;n=f['n'];z=0 if outer else f['t']-t
    beam=v.extrude(rectangle(base+z*n,ev,u,-a.beam/2,a.beam/2,gap+c.overlap/2,gap+a.embed),n,t)
    if a.key:
        shaft=v.extrude(rectangle(center,ev,u,-a.shaft/2,a.shaft/2,-a.shaft/2,a.shaft/2),n,f['t'])
        bottom=v.extrude(rectangle(center,ev,u,-a.head/2,a.head/2,-a.head/2,a.head/2),n,a.head_h)
        top=v.extrude(rectangle(center+(f['t']-a.head_h)*n,ev,u,-a.head/2,a.head/2,-a.head/2,a.head/2),n,a.head_h)
    else:
        shaft=cylinder(center,n,a.shaft/2,f['t']);bottom=cylinder(center,n,a.head/2,a.head_h);top=cylinder(center+(f['t']-a.head_h)*n,n,a.head/2,a.head_h)
    # Both heads extend laterally past the neck: a true captive shape, not adhesion-only overlap.
    assert vol(bottom-shaft)>0 and vol(top-shaft)>0
    assert len(union([shaft,bottom,top,beam]).decompose())==1
    return union([shaft,bottom,top,beam])


def material_parts(c,faces,links,g,panels=None,enabled=True,selection='all',settings=Anchor(),keepouts=None):
    a=settings;envelope=a.head/2*(math.sqrt(2) if a.key else 1)
    assert a.head>=a.shaft+.6 and a.embed>=envelope+a.ligament,'anchor capture/ligament'
    assert c.t>=2*a.head_h+.4-1e-9 and a.head_h>=.3,'rigid retention layer'
    panels=panels or [v.extrude(v.inset(f,gs),f['n'],f['t']) for f,gs in zip(faces,g)]
    flexible=[];rigid_webs=[];all_webs=[];owned=[]
    for k,l in enumerate(links):
        fa,fb,p0,ev,ua,ub,ga,gb,interval=u.link_frame(c,faces,g,l)
        mountain=l['outer']!=c.invert
        selected=enabled and (selection=='all' or selection=='mountain' and mountain or selection=='valley' and not mountain)
        poly=u.web_profile(c,fa,fb,p0+interval[0]*ev,ua,ub,ga,gb,l['outer'],np.allclose(fa['n'],fb['n']),c.hinge)
        pieces=[v.extrude(poly,ev,interval[1]-interval[0])]
        if selected:
            ai=interval.copy()
            clip_circle(ai,fa,g[l['a']],p0,ev,(ga+a.embed)*ua,envelope+a.ligament+c.corner)
            clip_circle(ai,fb,g[l['b']],p0,ev,(gb+a.embed)*ub,envelope+a.ligament+c.corner)
            available=ai[1]-ai[0]
            assert available>0 and (a.count==1 or available/a.count>=a.pitch),'anchor pitch'
            for i in range(a.count):
                base=p0+(ai[0]+available*(i+.5)/a.count)*ev
                for f,inside,gap,owner in [(fa,ua,ga,l['a']),(fb,ub,gb,l['b'])]:
                    center=base+(gap+a.embed)*inside
                    if keepouts:
                        for hc,hr in keepouts[owner]:assert np.linalg.norm(center-hc)>=hr+envelope+a.ligament,'anchor reaches hole'
                    pieces.append(anchor(f,base,ev,inside,gap,l['outer'],c.hinge,c,a))
        web=union(pieces)
        assert len(u.components(web))==1,'disconnected anchor/web'
        for i,panel in enumerate(panels):
            if i in [l['a'],l['b']]:assert vol(web^panel)>1e-7,'missing web owner'
            else:assert vol(web^panel)<1e-7,'anchor hits unrelated panel'
        for other in all_webs:assert vol(web^other)<1e-7,'anchor/web interference'
        all_webs.append(web);owned.append((l,web,selected))
        (flexible if selected else rigid_webs).append(web)
    if enabled:assert flexible,'no selected TPU'
    flex=union(flexible) if flexible else None
    reserved=[]
    for panel in panels:
        rest=(panel-flex).set_tolerance(u.MESH_TOLERANCE) if flexible else panel
        assert len(u.components(rest))==1,'cavity splits panel'
        if flexible:assert vol(rest^flex)<u.partition_tolerance(panel),'material overlap'
        reserved.append(rest)
    return reserved,rigid_webs,flexible,owned
