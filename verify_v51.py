"""V5.1 query-model and independent mesh checks; never an Onshape compiler."""
from dataclasses import replace
from pathlib import Path
import json,unittest
import numpy as np
import manifold3d as mesh
import verify_geometry as v
import verify_refinements as r
import verify_single_material as m
import geometry_test_utils as u
from flexible_reference import Anchor,material_parts
from verify_connections_v3 import Eyelet,eyelet_row,seam_edges,module_edges

RESULTS=[]

def bed_pose(solids,flip,physical_count=None):
    rotation=np.diag([1.,-1.,-1.]) if flip else np.eye(3)
    oriented=[solid.transform(np.column_stack([rotation,np.zeros(3)])) for solid in solids]
    lo=np.vstack([s.to_mesh().vert_properties[:,:3] for s in oriented[:physical_count]]).min(axis=0)
    return [s.translate(-lo) for s in oriented]


def eyelet_panels(c,f,g,cr,count=3,auto=False,exterior=False,width=3,hole=1,pitch=3.2):
    panels=[v.extrude(v.inset(face,gs),face['n'],face['t']) for face,gs in zip(f,g)];holes=[[] for _ in f]
    settings=Eyelet(count=count,width=width,hole=hole,pitch=pitch,auto=auto)
    pair_pitch=None
    for owner,edge,peer,pe in [(cr['a'],cr['ia'],cr['b'],cr['ib']),(cr['b'],cr['ib'],cr['a'],cr['ia'])]:
        face=f[owner]
        d=replace(settings,auto=False,pitch=pair_pitch) if pair_pitch is not None else settings
        centers,pair_pitch,_=eyelet_row(face,edge,g[owner],(f[peer],pe,g[peer]),c,d,owner==cr['a'])
        below=settings.collar if exterior else 0
        collars=[u.cylinder(center-below*face['n'],face['n'],width/2,face['t']+settings.collar) for center in centers]
        cutters=[u.cylinder(center-(below+.1)*face['n'],face['n'],hole/2,face['t']+settings.collar+.2) for center in centers]
        panels[owner]=u.union([panels[owner]]+collars)-u.union(cutters)
        assert len(u.components(panels[owner]))==1
        for cut in cutters:assert u.vol(panels[owner]^cut)<u.partition_tolerance(panels[owner]),'blocked normal hole'
        for i,a in enumerate(collars):
            for b in collars[:i]:assert u.vol(a^b)<1e-7,'collar overlap'
            for j,panel in enumerate(panels):
                if j!=owner and j!=peer:assert u.vol(a^panel)<1e-7,'collar hits unrelated panel'
        for center in centers:holes[owner].append((center,hole/2))
        points=panels[owner].to_mesh().vert_properties[:,:3]
        if exterior:assert ((points-face['p'][0])@face['n']).max()<=face['t']+1e-4,'eyelet enters inner space'
    assert u.vol(panels[cr['a']] ^ panels[cr['b']]) < 1e-7, 'opposite eyelet owners interfere'
    return panels,holes


class BooleanOwnershipTests(unittest.TestCase):
    def test_creation_prefix_target_would_capture_its_cutter(self):
        # Small identity model for the reported query failure. It models the
        # live ancestor query, not the Onshape API or kernel.
        created={'panel/base':{'panel'}}
        live=lambda prefix:set().union(*(b for op,b in created.items() if op.startswith(prefix)))
        captured=live('panel/')
        created['panel/holes/ext']={'cutter'}
        tools=live('panel/holes/ext')
        self.assertEqual(live('panel/')&tools,{'cutter'})
        self.assertFalse(captured&tools)
        self.assertEqual(captured,{'panel'})
    def test_source_captures_before_cutter_and_guards_all_subtractions(self):
        from check_featurescript_source import check
        check()
        source=Path('kreslingEngineering.fs').read_text()
        self.assertEqual(source.count('BooleanOperationType.SUBTRACTION'),1)
        self.assertIn('qIntersection([targetBodies, toolBodies])',source)
        self.assertNotIn('try silent',source)


class PlacementTests(unittest.TestCase):
    def test_all_mechanical_closures_both_sides_and_modes(self):
        configs=[v.Config(),v.Config(radius=40,top_radius=35,height=40,cells=2)]
        for c in configs:
            for net in [False,True]:
                for exterior in [False,True]:
                    f,l,g=r.frames(c,net)
                    for kind in ['snap','finger','pin','hook_slot','strap','bolt','dovetail']:
                        with self.subTest(cells=c.cells,net=net,exterior=exterior,kind=kind):
                            parts=[];pins=[]
                            for cr in seam_edges(f,c):
                                if kind=='dovetail':p=[(p,o) for p,o,_ in r.closure_parts(c,f,g,cr,r.Dovetail(exterior=exterior))];pi=[]
                                else:p,pi=m.build_pair(c,f,g,cr,kind,m.Settings(exterior=exterior))
                                parts+=p;pins+=pi
                            panels,webs=m.validate_parts(c,f,l,g,parts,pins,net,allow_below=exterior)
                            self.assertEqual(len(u.components(u.union(panels+webs+[p for p,_ in parts]))),1)
                            if exterior:
                                for part,owner in parts:
                                    points=part.to_mesh().vert_properties[:,:3];face=f[owner]
                                    self.assertLessEqual(((points-face['p'][0])@face['n']).max(),face['t']+1e-4)
                            if net:
                                posed=bed_pose(panels+webs+[p for p,_ in parts],exterior)
                                self.assertAlmostEqual(min(p.to_mesh().vert_properties[:,2].min() for p in posed),0,places=4)
                            RESULTS.append(dict(kind=kind,cells=c.cells,mode='net' if net else 'folded',placement='exterior' if exterior else 'interior',outcome='pass',onshape='not executed',physical='not tested'))
    def test_multiple_eyelets_both_sides(self):
        for count in [1,2,3,4,5,6,8]:
            c=v.Config(radius=60,top_radius=55,height=50,cells=2)
            for net in [False,True]:
                f,l,g=r.frames(c,net)
                for exterior in [False,True]:
                    for auto in [False,True]:
                        with self.subTest(count=count,net=net,exterior=exterior,auto=auto):
                            for cr in seam_edges(f,c):eyelet_panels(c,f,g,cr,count,auto,exterior)
                            RESULTS.append(dict(kind='eyelets',count=count,mode='net' if net else 'folded',placement='exterior' if exterior else 'interior',auto=auto,outcome='pass',onshape='not executed',physical='not tested'))
    def test_module_connectors_exterior(self):
        from verify_connections_v3 import module_solids
        for c in [v.Config(cells=2),v.Config(cells=3,alternate=True,radius=40,top_radius=35,height=40)]:
            for kind in ['snap','finger','pin','dovetail']:
                for net in [False,True]:
                    f,l,g=r.frames(c,net)
                    if net:
                        cursor=0
                        for cell in range(c.cells):
                            members=[face for face in f if face['cell']==cell];points=np.vstack([face['p'] for face in members]);delta=np.array([cursor-points[:,0].min(),-points[:,1].min(),0])
                            for face in members:face['p']+=delta;face['net_p']+=delta
                            cursor+=np.ptp(points[:,0])+14
                    parts=[];pins=[]
                    for cr in module_edges(f,c):
                        if kind=='dovetail':pp=[(p,o) for p,o,_ in r.closure_parts(c,f,g,cr,r.Dovetail(count=1,exterior=True))];pi=[]
                        else:pp,pi=m.build_pair(c,f,g,cr,kind,m.Settings(exterior=True))
                        parts+=pp;pins+=pi
                    with self.subTest(kind=kind,net=net,cells=c.cells):m.validate_parts(c,f,l,g,parts,pins,net,True,True)
            for net in [False,True]:
                for continuous in [False,True]:
                    with self.subTest(cells=c.cells,net=net,continuous=continuous):
                        modules=module_solids(c,net,net,r.Dovetail(count=1,exterior=True,continuous=continuous))
                        self.assertEqual(len(modules),c.cells)
    def test_exterior_orientation_and_standoff(self):
        c=v.Config(radius=45,top_radius=40,height=50);f,l,g=r.frames(c,False);cr=seam_edges(f,c)[0]
        for kind in ['snap','finger','pin','strap','hook_slot','bolt']:
            for reverse,swap in [(False,False),(True,False),(False,True),(True,True)]:
                with self.subTest(kind=kind,reverse=reverse,swap=swap):
                    p,pins=m.build_pair(c,f,g,cr,kind,m.Settings(exterior=True,reverse=reverse,swap=swap,standoff=.5))
                    m.validate_parts(c,f,l,g,p,pins,False)
    def test_continuous_external_dovetail_stop_and_reverse(self):
        for net in [False,True]:
            c=v.Config(radius=40,top_radius=35,height=40);f,l,g=r.frames(c,net);cr=seam_edges(f,c)[0]
            for d in [r.Dovetail(exterior=True,continuous=True),r.Dovetail(exterior=True,stop=True),r.Dovetail(exterior=True,reverse=True)]:
                with self.subTest(net=net,joint=d):
                    parts=[(p,o) for p,o,_ in r.closure_parts(c,f,g,cr,d)];m.validate_parts(c,f,l,g,parts,[],net,allow_below=True)


class FlexibleMaterialTests(unittest.TestCase):
    def test_four_independent_material_modifier_combinations(self):
        for net in [False,True]:
            c=v.Config();f,l,g=r.frames(c,net)
            for tpu in [False,True]:
                for mods in [False,True]:
                    with self.subTest(net=net,tpu=tpu,modifiers=mods):
                        rigid,rigid_webs,flex,owned=material_parts(c,f,l,g,enabled=tpu)
                        self.assertEqual(bool(flex),tpu)
                        self.assertEqual(len(u.components(u.union(rigid+rigid_webs+flex))),1)
                        modifiers=[]
                        if mods:
                            panels=[v.extrude(v.inset(face,gs),face['n'],face['t']) for face,gs in zip(f,g)]
                            for i,link in enumerate(l):
                                ribbon,_=r.ribbon(c,f,g,link,panels,[w for k,(_,w,_) in enumerate(owned) if k!=i]);modifiers.append(ribbon)
                        self.assertEqual(len(modifiers),len(l) if mods else 0)
                        if net:
                            physical_count=len(rigid+rigid_webs+flex)
                            solids=rigid+rigid_webs+flex+modifiers;posed=bed_pose(solids,True,physical_count)
                            self.assertTrue(all(abs(a.volume()-b.volume())<1e-3 for a,b in zip(solids,posed)))
                            self.assertAlmostEqual(min(p.to_mesh().vert_properties[:,2].min() for p in posed[:physical_count]),0,places=4)
                        RESULTS.append(dict(kind='materials',mode='net' if net else 'folded',tpu=tpu,modifiers=mods,rigid_parts=len(u.components(u.union(rigid+rigid_webs))),tpu_parts=len(flex),outcome='pass',onshape='not executed',physical='not tested'))
    def test_taper_repeat_and_selected_tpu(self):
        for c in [v.Config(cells=2,alternate=True),v.Config(cells=2,top_radius=25),v.Config(caps='both')]:
            for net in [False,True]:
                for selection in ['all','mountain']:
                    with self.subTest(cells=c.cells,caps=c.caps,net=net,selection=selection):
                        f,l,g=r.frames(c,net);rigid,webs,flex,_=material_parts(c,f,l,g,selection=selection,settings=Anchor(count=1))
                        self.assertEqual(len(u.components(u.union(rigid+webs+flex))),1)
    def test_eyelets_and_tpu_keep_holes_clear(self):
        c=v.Config(radius=50,top_radius=45,height=50);f,l,g=r.frames(c,True);cr=seam_edges(f,c)[0]
        for exterior in [False,True]:
            with self.subTest(exterior=exterior):
                panels,holes=eyelet_panels(c,f,g,cr,count=3,exterior=exterior)
                rigid,webs,flex,_=material_parts(c,f,l,g,panels=panels,keepouts=holes,settings=Anchor(count=1))
                self.assertEqual(len(u.components(u.union(rigid+webs+flex))),1)
    def test_rectangular_captive_anchors(self):
        c=v.Config();f,l,g=r.frames(c,True);rigid,webs,flex,_=material_parts(c,f,l,g,settings=Anchor(key=True,embed=2.6))
        self.assertEqual(len(u.components(u.union(rigid+webs+flex))),1)
    def test_exterior_closures_with_tpu_and_modifiers(self):
        c=v.Config(radius=40,top_radius=35,height=40)
        for kind in ['snap','finger','pin','strap','hook_slot','bolt','dovetail']:
            with self.subTest(kind=kind):
                f,l,g=r.frames(c,True);cr=seam_edges(f,c)[0]
                if kind=='dovetail':parts=[(p,o) for p,o,_ in r.closure_parts(c,f,g,cr,r.Dovetail(exterior=True))]
                else:parts,_=m.build_pair(c,f,g,cr,kind,m.Settings(exterior=True))
                panels=[v.extrude(v.inset(face,gs),face['n'],face['t']) for face,gs in zip(f,g)]
                mounted=[u.union([panel]+[part for part,owner in parts if owner==i]) for i,panel in enumerate(panels)]
                rigid,webs,flex,owned=material_parts(c,f,l,g,panels=mounted,settings=Anchor(count=1))
                self.assertEqual(len(u.components(u.union(rigid+webs+flex))),1)
                for i,(link,web,_) in enumerate(owned):
                    for part,_ in parts:self.assertLess(u.vol(web^part),1e-7)
                    r.ribbon(c,f,g,link,panels,[w for j,(_,w,_) in enumerate(owned) if i!=j]+[p for p,_ in parts])
                RESULTS.append(dict(kind=kind,mode='net',placement='exterior',tpu=True,modifiers=True,outcome='pass',onshape='not executed',physical='not tested'))

    def test_invalid_anchor_capture_rejects(self):
        c=v.Config();f,l,g=r.frames(c,True)
        for d in [Anchor(head=1.8),Anchor(embed=1),Anchor(head_h=.6),Anchor(count=6,pitch=20)]:
            with self.subTest(settings=d),self.assertRaises(AssertionError):material_parts(c,f,l,g,settings=d)

if __name__=='__main__':
    result=unittest.main(exit=False,verbosity=2).result
    if result.wasSuccessful():Path('v51_validation_results.json').write_text(json.dumps(RESULTS,indent=2)+'\n')
    raise SystemExit(not result.wasSuccessful())
