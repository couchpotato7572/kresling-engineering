"""Shared single-material mesh validation primitives; not FeatureScript execution."""
import math
import numpy as np
import manifold3d as m
import verify_geometry as v
def rectangle(origin,x,y,x0,x1,y0,y1):
    return np.array([origin+x0*x+y0*y,origin+x1*x+y0*y,origin+x1*x+y1*y,origin+x0*x+y1*y])
def cylinder(center,normal,radius,depth):
    normal=v.unit(normal)
    x=v.unit(np.cross(normal,np.array([1.,0,0]) if abs(normal[0])<.9 else np.array([0.,1,0])))
    y=np.cross(normal,x)
    p=np.array([center+radius*(math.cos(a)*x+math.sin(a)*y) for a in np.linspace(0,2*math.pi,48,endpoint=False)])
    return v.extrude(p,normal,depth)
# Coincident polygonal surfaces produce near-zero debris in Manifold. Ignore
# only components under 1e-7 mm^3. Simplification moves surfaces by at most
# MESH_TOLERANCE; bound re-intersection residue by surface area times four
# such movements rather than pretending a tessellated Boolean is exact CAD.
MESH_TOLERANCE = 1e-5

def partition_tolerance(solid):return max(1e-7,solid.surface_area()*MESH_TOLERANCE*4)

def components(solid):return [p for p in solid.decompose() if p.volume()>1e-7]
def union(parts):return m.Manifold.batch_boolean(parts,m.OpType.Add).set_tolerance(MESH_TOLERANCE)
def vol(x):return max(0.,x.volume())
def link_frame(c,f,g,l):
    a,b=l['a'],l['b'];fa,fb=f[a],f[b];ia,ib=l['ia'],l['ib']
    p0=fa['p'][ia];p1=fa['p'][(ia+1)%len(fa['p'])];ev=v.unit(p1-p0)
    ua,ub=v.inward(fa,ia),v.inward(fb,ib);ga,gb=g[a][ia],g[b][ib]
    interval=[c.relief+c.corner,np.linalg.norm(p1-p0)-c.relief-c.corner]
    v.clip(interval,fa,ia,g[a],p0,ev,ua,ga,c);v.clip(interval,fb,ib,g[b],p0,ev,ub,gb,c)
    assert interval[1]-interval[0]>=max(1,3*c.hinge),'short hinge'
    return fa,fb,p0,ev,ua,ub,ga,gb,interval

def web_profile(c,fa,fb,pw,ua,ub,ga,gb,outer,net,t):
    na,nb,ta,tb=fa['n'],fb['n'],fa['t'],fb['t']
    if outer:
        pa=pw+(ga+c.overlap)*ua;pb=pw+(gb+c.overlap)*ub;middle=pw+v.offset(na,nb,t,t)
        return np.array([pa,pw,pb,pb+t*nb,middle,pa+t*na])
    if net:
        pa=pw+(ga+c.overlap)*ua+ta*na;pb=pw+(gb+c.overlap)*ub+tb*nb;middle=pw+(ta+tb)/2*na
    else:
        pi=pw+v.offset(na,nb,ta,tb);pa=pi+(ga+c.overlap-(pi-pw)@ua)*ua;pb=pi+(gb+c.overlap-(pi-pw)@ub)*ub;middle=pw+v.offset(na,nb,ta-t,tb-t)
        return np.array([pa,pi,pb,pb-t*nb,middle,pa-t*na])
    return np.array([pa,middle,pb,pb-t*nb,middle-t*na,pa-t*na])

def module_of(face,c):return face['cell'] if not face['cap'] else (0 if face['ids'][0]<c.n else c.cells-1)
def adjacent_edges(faces):
    table={};out=[]
    for b,f in enumerate(faces):
        for ib,v0 in enumerate(f['ids']):
            v1=f['ids'][(ib+1)%len(f['ids'])];key=tuple(sorted([v0,v1]))
            if key in table:
                a,ia=table[key];out.append(dict(a=a,b=b,ia=ia,ib=ib))
            else:table[key]=(b,ib)
    return out
