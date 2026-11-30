"""Independent single-material connection gallery, not an Onshape rendering."""
from pathlib import Path
import numpy as np
import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
from mpl_toolkits.mplot3d.art3d import Poly3DCollection
import verify_geometry as v
import verify_refinements as r
import geometry_test_utils as u
from verify_connections_v3 import Eyelet,eyelet_row
from verify_single_material import build_pair


def draw(ax,solid,color):
    data=solid.to_mesh();vertices=data.vert_properties[:,:3];triangles=vertices[data.tri_verts]
    collection=Poly3DCollection(triangles,facecolor=color,edgecolor='none',alpha=1)
    ax.add_collection3d(collection)
    return vertices


def main():
    points=np.array([[-40,0,0],[0,0,0],[0,60,0],[-40,60,0],[40,0,0],[40,60,0]],float)
    faces=[v.face([0,1,2,3],points,1.2,np.array([0,0,10]),0,0),v.face([1,4,5,2],points,1.2,np.array([0,0,10]),0,11)]
    for f in faces:f['ref_p']=f['p'].copy();f['ref_n']=f['n'].copy();f['net_p']=f['p'].copy()
    cr=dict(a=0,b=1,ia=1,ib=3);g=[[0,.8,0,0],[0,0,0,.8]];c=v.Config();colors=['#5994bd','#d6a155']
    fig=plt.figure(figsize=(15,8),facecolor='#f7f9fb')
    names=[('dovetail','Sliding dovetail'),('snap','Snap hooks / release pad'),('finger','Interlocking fingers + pin'),('pin','Pin-and-hole'),('lacing','Lacing eyelets'),('hook_slot','Hook-and-slot bayonet'),('strap','Adjustable strap-and-loop'),('bolt','External screw / bolt')]
    for i,(kind,label) in enumerate(names):
        ax=fig.add_subplot(2,4,i+1,projection='3d');ax.set_facecolor('#f7f9fb');verts=[]
        if kind=='dovetail':parts=[(p,o) for p,o,_ in r.closure_parts(c,faces,g,cr,r.Dovetail(count=1))];pins=[]
        elif kind=='lacing':
            parts=[];pins=[]
            for owner,edge,other,oe in [(0,1,1,3),(1,3,0,1)]:
                f=faces[owner];centers,_,_=eyelet_row(f,edge,g[owner],(faces[other],oe,g[other]),c,Eyelet(count=3,pitch=5.2))
                panel=v.extrude(v.inset(f,g[owner]),f['n'],f['t'])
                panel=u.union([panel]+[u.cylinder(p,f['n'],2.5,1.6) for p in centers])-u.union([u.cylinder(p-.1*f['n'],f['n'],1,1.8) for p in centers])
                # Crop the broad reference panels to expose the small collar row.
                crop=v.extrude([np.array([-20,18,-1]),np.array([20,18,-1]),np.array([20,42,-1]),np.array([-20,42,-1])],np.array([0,0,1]),5)
                parts.append((panel ^ crop,owner))
        else:parts,pins=build_pair(c,faces,g,cr,kind)
        for p,o in parts:verts.append(draw(ax,p,colors[o]))
        for pin in pins:verts.append(draw(ax,pin,'#87978c'))
        all_vertices=np.vstack(verts);lo=all_vertices.min(axis=0);hi=all_vertices.max(axis=0);center=(lo+hi)/2;extent=np.maximum(hi-lo,1)
        ax.set_xlim(lo[0]-1,hi[0]+1);ax.set_ylim(lo[1]-1,hi[1]+1);ax.set_zlim(min(0,lo[2]),hi[2]+1);ax.set_box_aspect(extent+2);ax.view_init(25,-65)
        if kind=='lacing':
            ax.view_init(80,-90)
            # Trace the actual normal bores/collars so they remain legible in
            # Matplotlib's triangle-depth sorting at the gallery scale.
            for owner,edge,other,oe in [(0,1,1,3),(1,3,0,1)]:
                centers,_,_=eyelet_row(faces[owner],edge,g[owner],(faces[other],oe,g[other]),c,Eyelet(count=3,pitch=5.2))
                theta=np.linspace(0,2*np.pi,80)
                for center in centers:
                    ax.plot(center[0]+np.cos(theta),center[1]+np.sin(theta),np.full_like(theta,1.61),color='#243749',linewidth=.8)
                    ax.plot(center[0]+2.5*np.cos(theta),center[1]+2.5*np.sin(theta),np.full_like(theta,1.61),color=colors[owner],linewidth=1)
        ax.set_title(label,fontsize=11,pad=2);ax.set_axis_off()
    fig.suptitle('Kressling V3 — single-material closure prototypes',fontsize=17,fontweight='bold')
    fig.text(.5,.025,'Independent mesh coupons • colors distinguish bodies, not materials • assembly and fatigue need physical tests',ha='center',fontsize=10)
    fig.tight_layout(rect=(0,.05,1,.95));fig.savefig(Path(__file__).with_name('closure_preview.png'),dpi=150)

if __name__=='__main__':main()
