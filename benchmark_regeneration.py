"""Measured Python planning work only; never an Onshape regeneration timing."""
import ast,copy,inspect,json,statistics,time
from pathlib import Path
from dataclasses import replace
import numpy as np
import verify_geometry as v
import verify_refinements as r
import geometry_test_utils as u
import verify_connections_v3 as eye


def benchmark():
    # Restore exactly the former unconditional binary search in the reference
    # planner. Both implementations use the same geometric feasibility engine.
    tree=ast.parse(inspect.getsource(eye.eyelet_row))
    for node in ast.walk(tree):
        if isinstance(node,ast.If) and isinstance(node.test,ast.BoolOp) and ast.unparse(node.test).startswith('d.count > 1 and'):
            node.test=ast.parse('d.count > 1',mode='eval').body
    namespace=dict(eye.__dict__);exec(compile(ast.fix_missing_locations(tree),'<baseline-reference>','exec'),namespace)
    old=namespace['eyelet_row'];new=eye.eyelet_row
    c=v.Config(radius=40,top_radius=40,height=40);f,_,g=r.frames(c);cr=eye.seam_edges(f,c)[0]
    def pair(fn,d,cached):
        ia,ib,ea,eb=cr['a'],cr['b'],cr['ia'],cr['ib']
        a=fn(f[ia],ea,g[ia],(f[ib],eb,g[ib]),c,d,True)
        b=fn(f[ib],eb,g[ib],(f[ia],ea,g[ia]),c,replace(d,auto=False,pitch=a[1]) if cached else d,False)
        return a,b
    rows=[]
    for automatic in [False,True]:
        d=eye.Eyelet(count=3,pitch=5.2,auto=automatic)
        before=pair(old,d,False);after=pair(new,d,True)
        for a,b in zip(before,after):assert np.allclose(a[0],b[0],atol=1e-8) and abs(a[1]-b[1])<1e-8,'planner geometry changed'
        timings=[]
        for fn,cached in [(old,False),(new,True)]:
            samples=[]
            for _ in range(5):
                start=time.perf_counter();pair(fn,d,cached);samples.append((time.perf_counter()-start)*1000)
            timings.append(statistics.median(samples))
        rows.append(dict(mode='automatic' if automatic else 'manual',before_ms=timings[0],after_ms=timings[1],geometry_equal_at_mm=1e-8))
    large=v.Config(n=12,cells=6,radius=60,top_radius=60,height=40,twist=40)
    f,links,g=r.frames(large)
    bounds=[]
    for face in f:
        pts=np.vstack([face['p'],face['p']+face['t']*face['n']]);bounds.append((pts.min(axis=0),pts.max(axis=0)))
    all_pairs=len(f)*(len(f)-1)//2
    candidates=sum(np.all(a[1]+1e-4>=b[0]) and np.all(b[1]+1e-4>=a[0]) for i,a in enumerate(bounds) for b in bounds[i+1:])
    result=dict(scope='Independent Python planner timings and conservative candidate counts; NOT Onshape/Parasolid regeneration times',planner=rows,
        large_model=dict(sides=12,cells=6,panels=len(f),all_panel_pairs=all_pairs,broad_phase_candidates=int(candidates)),
        circle_operation_budget=dict(eyelets_per_face=6,before_modeling_calls=54,after_modeling_calls=9,note='Sketch/extrude/delete/cut API call inventory; not a measured wall-clock speedup'))
    Path('performance_results.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))

if __name__=='__main__':benchmark()
