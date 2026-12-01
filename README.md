# Kressling V5.1 for Onshape

A parametric Kresling generator with matching folded design states and printable cut-panel nets. FeatureScript **2144**, standard library **2144.0**. This extends the existing generator; it does not simulate rigid folding.

## Use

1. Open [kreslingEngineering.fs](kreslingEngineering.fs) and copy the **entire file**.
2. Replace all starter/current text in an Onshape Feature Studio. Keep exactly one version header on line 1 and both supplied imports below it.
3. Commit and add **Kressling V5.1** through the custom-feature menu.
4. Keep geometry settings identical for Folded and Net. Select Exterior for end hardware and Automatic net build face; use Connection coupon only for fit studies.

[V5.1 changes and controls](V51_CORRECTIONS.md): resolve subtraction targets before cutter creation, preserve multiple rounded eyelets, independent TPU/modifier switches, inside/outside placement for eight closures, and common print orientation. The default geometry remains six sides, 60 mm circumdiameter, 30 mm cell, 75° twist, 1.2 mm panels and 0.4 mm webs.

Preserved features include repeated/alternating cells, taper/custom schedules, offsets, vents, ribs, tabs, caps, module connectors, fit/release controls, native references, colors and optional slicer-only volumes. See the [core geometry guide](ENGINEERING_GUIDE.md), [connection comparison](V3_CONNECTIONS.md), [printing/export workflow](MANUFACTURING.md) and [actual validation](VALIDATION.md).

## Reproduce independent checks

```bash
python -m venv .venv
.venv/bin/pip install -r requirements-validation.txt
.venv/bin/python check_featurescript_source.py
.venv/bin/python -m unittest test_featurescript_source -v
.venv/bin/python verify_geometry.py
.venv/bin/python -m unittest verify_refinements -v
.venv/bin/python verify_single_material.py
.venv/bin/python verify_connections_v3.py
.venv/bin/python verify_v51.py
.venv/bin/python benchmark_regeneration.py
```

On Windows use `.venv\Scripts\python.exe` and `.venv\Scripts\pip.exe`.

Tests use independent NumPy/Shapely/Manifold geometry and source/query guards. **They do not compile or execute FeatureScript in Onshape.** Onshape compilation/timing, Bambu import, mechanical behavior and medical suitability remain unverified. Compression redesigns panel dimensions; it does not prove travel of a fixed printed mechanism.
