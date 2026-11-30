# Kressling V3 for Onshape

A single-material parametric Kresling generator for folded design states and matching printable cut-panel nets. FeatureScript **2144**, standard library **2144.0**. This extends the existing generator; it does not simulate rigid folding.

![Independent single-material connection coupons](closure_preview.png)

## Use

1. Open [kreslingEngineering.fs](kreslingEngineering.fs) and copy the **entire file**.
2. Replace all starter/current text in an Onshape Feature Studio. Keep exactly one version header on line 1 and both supplied imports below it.
3. Commit and add **Kressling V3** through the custom-feature menu.
4. Choose Folded solid or Printable net. Keep the same geometry settings for a matching pair. Use **Connection coupon only** for quick closure fit studies.

Defaults retain a six-sided, 60 mm circumdiameter, 30 mm cell with 75° twist, 1.2 mm panels and 0.4 mm integral webs.

## Current capabilities

- Exact panel development, repeated/alternating cells, constant/progressive/custom taper and offsets.
- Panel/web dimensions, clearance, caps, ventilation, reinforcement, corner rounding and strap tabs.
- Eight post-print closures: dovetail, snap hooks, fingers with pin, pin/clevis, lacing, hook-and-slot, adjustable strap/loop and external screw/bolt.
- Independent modules with keyed splices, dovetail rails, tab/slot, pin/socket, lacing or snap connections.
- Optional native coordinate/plane references and separate slicer-only crease ribbons.
- Batched eyelet geometry, cached conservative collision bounds, one spacing search per pair and no folded identity-copy operations.

See [connections, all revised controls and limits](V3_CONNECTIONS.md), [printing and Bambu workflow](MANUFACTURING.md), [core geometry guide](ENGINEERING_GUIDE.md), and [actual validation evidence](VALIDATION.md).

## Validation and reproduction

The checks use independent NumPy/Shapely/Manifold geometry and source guards. **They do not compile or execute FeatureScript in Onshape.** Physical assembly, compliant motion, fatigue, retention and medical suitability are unverified. Raised hardware may require support and padding clearance; print a coupon first.

```bash
python -m venv .venv
.venv/bin/pip install -r requirements-validation.txt
.venv/bin/python check_featurescript_source.py
.venv/bin/python -m unittest test_featurescript_source -v
.venv/bin/python verify_geometry.py
.venv/bin/python -m unittest verify_refinements -v
.venv/bin/python verify_single_material.py
.venv/bin/python verify_connections_v3.py
.venv/bin/python benchmark_regeneration.py
```

On Windows use `.venv\Scripts\python.exe` and `.venv\Scripts\pip.exe`. Performance results distinguish measured Python planning times from unmeasured Onshape regeneration time. Compression redesigns panel dimensions; it does not prove travel of a fixed printed mechanism.
