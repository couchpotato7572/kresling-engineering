# Validation report

Date: 30 November 2026. Complete source: [kreslingEngineering.fs](kreslingEngineering.fs), pinned to FeatureScript 2144 and standard library 2144.0. Display name: **Kressling V3**.

**No Onshape compilation, Parasolid regeneration, measured Onshape timing, Bambu import/slicing or physical assembly has been performed for this revision.** The tests below execute independent Python geometry, not FeatureScript. They cannot prove FeatureScript type correctness, CAD-kernel behavior, spring deformation, retention or medical suitability.

## Current single-material revision: checks actually run

| Check | Local result |
|---|---|
| Source guards | Pass: 144 unique parameter IDs, 79 complete local helpers, balanced delimiters, two pinned imports, reserved-name checks and no obsolete multi-material source paths. Not a compiler. |
| Core regression | 13 designs pass in Folded and Net; five intentionally invalid designs reject. See the matrix below. |
| `verify_refinements` | 12 methods pass: rigid maps, rotations, full-length modifiers, normal bore axes, rounded dovetails, walls, continuous rails, stops and invalid dimensions. |
| `verify_single_material.py` | Nine methods pass: six additional closure families, two/three alternating modules, countersinks, multiple stations, swapped/reversed joints, separated coupons, a 144-panel net, integral webs and modifiers. |
| `verify_connections_v3.py` | Eight methods pass, with 180 recorded configurations including 12 intended unspaced keyed-net rejections. Eyelet counts include 1–6 and 8, Auto/Manual, compact spacing, taper, normal/horizontal rows, projecting tabs, segmented/continuous dovetails and keyed/laced modules. |
| Python syntax / whitespace | Python compilation and `git diff --check` pass. |

Total connection/refinement methods: **29**, with parameterized subcases. [closure_validation_results.json](closure_validation_results.json) records 24 new mechanical-closure states; [connection_validation_results.json](connection_validation_results.json) records 180 eyelet/dovetail/module states. Additional assertions, including coupons and continuous pin insertion, run in the suites rather than adding JSON rows. Every JSON record states that Onshape and physical tests were not performed.

The independent mechanical checks cover nominal body validity, connected owners, positive attachment, mating clearance, interference with unrelated panels/hinges, module separation, snap-tip clearance/engagement dimensions, and one continuous pin for coaxial stations. The pin's entire local shaft/head translation is checked against its mating hardware. Existing dovetails retain continuous local swept-profile and conservative owner-prism checks. These do **not** prove a whole-tube assembly path or elastic snap/strap/detent movement. Optional chamfer/reference operations received API/schema review; the numerical reference uses a conservative unchamfered pin/key envelope where stated.

## Performance evidence

[performance_results.json](performance_results.json) contains five-sample median timings for the paired **Python eyelet planner**, comparing the former unconditional search with the manual fast path and shared pair pitch. Before/after centers agree within 1e-8 mm. The latest recorded run measured about **17.5 → 4.3 ms manual** and **18.6 → 12.3 ms automatic**. Timings vary with host load; these are not Onshape regeneration results.

For the 12-sided, six-cell reference model, conservative panel bounds reduce 10,296 possible pairs to 980 exact-test candidates. The test independently checks enclosure and zero mesh-volume intersection for skipped pairs. A source API-call inventory for six eyelets drops from 54 to nine sketch/extrude/delete/cut/union calls. This inventory is not a wall-clock speedup measurement. Exact candidate collision checks, attachment and connectivity validation remain enabled.

The benchmark restores the former planner search in a Python AST and runs both paths against identical geometry. It does not require an old checkout and does not benchmark an Onshape document.

## Changes and compatibility

The existing panel/ring math and cut development remain. The current revision removes the former multi-material modes, anchors, per-material UI/color controls and material-assignment paths. Their historical tests/previews were removed; single-material core/modifier coverage was retained and expanded. Older multi-material reports in git history do not describe this output. [V3_CONNECTIONS.md](V3_CONNECTIONS.md) documents all eight closures, module methods, revised controls, datum frames and migration. [MANUFACTURING.md](MANUFACTURING.md) covers the nonprinting modifier workflow.

## What was actually checked

1. Reviewed the original implementation and checked the replacement's public API names and argument schemas against published Onshape documentation.
2. Scanned the source for balanced delimiters, complete helper definitions, and the expected parameter groups. Reviewed conditional parameters, body-query ownership, operation identifier nesting, tool consumption, and the distinction between a tree used for unfolding and additional compatible cell-boundary connections.
3. Implemented an independent Python numerical model of the same intended geometry, using NumPy for coordinates, Shapely for planar profile validity/overlap, and Manifold 3.5.5 for mesh solids and Boolean operations. **The Python model does not execute or compile the FeatureScript.** It can detect mistakes in the underlying design math while leaving FeatureScript-specific errors undiscovered.
4. Checked all pairwise distances within reference polygons and within inset panels before/after exact development, as well as the endpoint alignment of retained creases.
5. Checked inset half-planes, printable attachment lengths, panel-panel interference, every hinge's positive-volume connection to its two panels, unintended hinge-panel interference, hinge-hinge interference, final mesh status, and the count of connected solid components.
6. Checked end-plate clearance at vertices, not only shared edges. Tested holes with reinforcement, rounded panel outlines, slotted tabs, and inverted web placement. Circles and rounded corners in these independent checks use polygonal approximations; Onshape's analytic surfaces and fillets are not tested here.
7. Exercised invalid twist, offset, inset, compression, and net-overlap cases and confirmed rejection in the independent model.

These are selected-state checks. They are not a sweep over the entire UI domain or the mechanical motion path. Mesh intersection checks use a 1e-7 mm³ numerical threshold. The FeatureScript instead uses Onshape `evCollision`, including unintended touching contacts, and requires positive-volume hinge attachment; the two kernels can disagree near tolerances.

## Core geometry regression results

13 representative designs passed in both modes: **26 single-component mesh solids**. Five intentionally invalid designs were rejected. No unexpected verification failures occurred in the final run.

Defaults in this run: six sides, 60 mm circumdiameter, 30 mm per cell, **75° twist**, 1.2 mm panels, 0.4 mm web, 1.6 mm minimum hinge span, 0.6 mm minimum total gap, 0.2 mm extra clearance, 0.8 mm overlap, and 1 mm minimum end relief. The default example has six mountain creases and five valley creases after opening its seam.

| Case | Faces | Retained hinges | Folded / net solid components | Outcome |
|---|---:|---:|---:|---|
| basic | 12 | 11 | 1 / 1 | Pass |
| extended | 36 | 45 | 1 / 1 | Pass |
| alternating | 36 | 45 | 1 / 1 | Pass |
| tapered | 36 | 35 | 1 / 1 | Pass |
| progressive_offset | 36 | 35 | 1 / 1 | Pass |
| clockwise | 12 | 11 | 1 / 1 | Pass |
| caps_holes_ribs | 14 | 13 | 1 / 1 | Pass |
| compressed_redesign | 12 | 11 | 1 / 1 | Pass |
| custom_schedule | 36 | 35 | 1 / 1 | Pass |
| custom_overlap_rejection | — | — | — | Rejected: net overlaps 15,4 |
| rounded_panels | 12 | 11 | 1 / 1 | Pass |
| slotted_tabs | 12 | 11 | 1 / 1 | Pass |
| inverted_hinges | 12 | 11 | 1 / 1 | Pass |
| seam_changed | 24 | 28 | 1 / 1 | Pass |
| twist_too_large | — | — | — | Rejected: twist range |
| offset_too_large | — | — | — | Rejected: offset range |
| collapsed_inset | — | — | — | Rejected: collapsed inset |
| excess_compression | — | — | — | Rejected: compressed height |

Maximum reference-panel distance discrepancy: 3.91e-14 mm. Maximum inset-panel distance discrepancy: 5.33e-14 mm. These are floating-point residuals in a numerical reference, **not CAD manufacturing tolerances**. The assertion tolerance for these distance checks was 1e-8 mm.

`validation_results.json` records volumes and shortest retained hinge lengths. Folded and net volumes differ because finite-thickness hinge cross-sections are rebuilt rather than developed with a neutral-axis model. This is an acknowledged limitation, not a panel-unfolding error.

The `caps_holes_ribs` case includes both 2 mm end plates, 6 mm plate holes, 3 mm panel ventilation holes, 0.8 mm raised reinforcement and 3 mm reinforcement setbacks. The tab case uses the UI's 16 mm width, 10 mm extension, 2 mm slot opening and 2 mm ligaments. The rounded case uses a 0.3 mm radius. The checked custom schedule and rejected overlapping schedule are recorded explicitly in `verify_geometry.py`.

Additional exploratory checks before the final matrix covered the original 25° configuration and 60°, 65°, 90°, 100°, 120° and 150° one-cell configurations with the default material dimensions. These are exploratory results, not a guarantee that every high-twist combination is feasible.

## Reproduce

See the complete commands in [README.md](README.md). Install [requirements-validation.txt](requirements-validation.txt), then run the source guard, core regression, refinement suite, single-material suite, V3 connection suite and benchmark. `make_closure_preview.py` and `make_refinement_preview.py` generate independent calculated illustrations; neither is an Onshape screenshot.

The reference uses 48-sided circle meshes, tessellated corner arcs and a positional simplification tolerance of 1e-5 mm. Connectivity excludes only components below 1e-7 mm³. Coincident-surface Boolean residue is bounded by mesh surface area times four positional tolerances; that numerical bound is not a designed gap. Analytic Onshape geometry may classify near-tolerance contacts differently.

## Compiler-feedback correction: UI scope and missing crease setbacks

The user compiled the previous revision in Onshape and reported precondition-analysis errors for `sectionConnection`, plus an unused `creaseHalfGap` and undefined `gA`/`gB`. These were actual defects in the source despite the earlier independent mesh suite passing.

- The module selector is now declared unconditionally in Tiling Connections, before every shared visibility comparison. Previously it was declared later and inside a conditional block; comparisons outside that block could not use it. Module-specific dimensions still appear only in modular layout.
- Removing the old multi-material branch had accidentally removed the gap initialization and convex-clearance calculation with it. Both setbacks now start from `halfGap`; convex creases again enlarge them using the inward panel plane intersection and half the clearance. The unused intermediate variable is removed. This restores the single-material equation already used by the numerical reference.
- The source guard now checks ordered, scoped UI dependencies and the presence/order of the complete executable crease-setback block. Seven regression tests cover valid/invalid scopes, forward references and deleted gap calculations. Both new guards reject the previous broken revision independently.

These checks address the reported source causes. The corrected file has not yet been recompiled or regenerated in Onshape; static checks and numerical geometry are not a substitute for that acceptance test.

## Compiler corrections retained

Earlier user-reported parser errors led to these source fixes:

- Reserved member access `hit.type` became `hit["type"]`.
- The custom schedule parameter became `cell.cellTwist`, avoiding a duplicate global `twist` ID.
- Reserved local name `box` became `ribbonBounds`.
- `onshape/std/chamfertype.gen.fs` is explicitly imported at 2144.0 so `ChamferType.EQUAL_OFFSETS` is available.

The static guards cover these known issues; they do not establish successful recompilation. Replace the **entire** Feature Studio editor, including its starter header, so `FeatureScript 2144;` occurs exactly once on line 1 and both imports remain.

## Remaining acceptance work

1. Compile the complete source in Onshape against the pinned library; resolve actual diagnostics. Check default Folded and Net, then the basic/extended/tapered examples and invalid inputs.
2. Exercise each closure and the coupon option; inspect mate alignment, exact solid count, keeper holes, release access, clearance and connected owners. Try 1/2/3/4/5/6/8 eyelets where they fit. Check vents remain open after mounting hardware.
3. Generate two/three modules with every connector, assembled Folded and spaced Net. Unspaced mechanical module nets must reject. Inspect continuous pins, swap/reverse controls, entry chamfers, countersinks and native datum entities.
4. Benchmark actual document regeneration before/after under identical Onshape settings, including a larger model. No Onshape timing is inferred from Python tests.
5. Inspect full modifier coverage, continuity and body separation, then actually export/import into the installed Bambu Studio version. Native references and modifiers are not printed material.
6. Print same-material fit/flexure coupons on a fixture. Test assembly/disassembly, pin retainers, snap/strap/detent release, fatigue, support removal, creep and accidental opening before a full nonclinical prototype. Compression still redesigns panels; it does not simulate a folding path.

Whole-assembly motion, arbitrary parameter combinations, neutral-axis allowance, printability, pressure distribution, load capacity and clinical suitability remain unverified. This CAD prototype must not be treated as a validated medical device.

Source SHA-256: `62514d6a6e20d828918e1a6a3482183a05e100ffdd1e6b288d586a1ad06872ac`.
