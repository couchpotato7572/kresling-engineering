# V5.1 validation report

Source: [kreslingEngineering.fs](kreslingEngineering.fs), display name **Kressling V5.1**, pinned to FeatureScript 2144 and both standard-library 2144.0 imports.

**No Onshape compilation/Parasolid regeneration, actual Onshape timing, Bambu import/slicing or physical assembly was performed.** These checks execute independent Python geometry and source/query models. They can miss FeatureScript type, query-lifetime and CAD-kernel errors.

## Checks actually run

| Check | Local result |
|---|---|
| Source guards | Pass: 162 globally unique UI IDs, 86 complete helpers, pinned imports, delimiters, reserved names, scoped UI dependency order, crease-setback calculations, target capture before tool creation and one guarded subtraction implementation. |
| Source regression tests | Nine methods pass, including negative mutations for late/missing target capture, an unguarded subtraction and earlier compiler errors. |
| Existing core matrix | 13 designs pass in Folded and Net; five invalid designs reject. Matrix below. |
| Existing connection/refinement suites | All 29 methods pass, retaining 180 V3 connection records and the earlier material-independent functionality, modifiers and 144-panel check. |
| V5.1 suite | All 13 methods pass, with 127 recorded configuration rows and additional module, standoff, orientation and anchor assertions. |
| Python syntax / whitespace | Python compilation and `git diff --check` pass. |

Total: **51 test methods**, plus the separate core geometry matrix. [v51_validation_results.json](v51_validation_results.json) records 56 mechanical-closure states, 56 eyelet arrangements, eight material/modifier states and seven exterior closure/TPU/modifier combinations. Every row explicitly says Onshape and physical assembly were not executed/tested. [connection_validation_results.json](connection_validation_results.json) retains 180 earlier states, including 12 intended unspaced keyed-net rejections.

V5.1 checks cover:

- A query-identity model reproduces the live ancestor target absorbing a descendant cutter; the pre-creation snapshot remains disjoint. This is a model of the source defect, **not** an Onshape query/API execution.
- Both placements for seven mechanical closure families in basic and tapered/repeated Folded/Net states; eyelets provide the eighth family. Tests check positive owner attachment, nominal clearance, connected cores and interference with unrelated panels/hinges. Exterior roots stay within their owning wall thickness.
- Eyelet counts 1–6 and 8, automatic/manual pitch, compact collars, both placements and tapered Folded/Net frames. Bore cutters clear the entire collar/panel thickness, opposite owners do not intersect, and collars remain separated.
- Exterior keyed/dovetail, snap, tab/finger and pin module couplers, including default-size two-cell and tapered alternating three-cell cases with the actual 14 mm net spacing. Existing suites cover lacing and other placement/retention combinations. Arbitrary module assembly paths remain unproven.
- All four independent TPU/modifier combinations in both modes; material reservation, captive round/rectangular heads, repeated/alternating/tapered/capped cases, selected TPU creases, hole keepouts and combined exterior closures with TPU/modifiers. Material union connectivity and small numerical material-overlap bounds are checked.
- Common build-face/bed transforms preserve volumes and align material/modifier bodies. Printable bodies determine the bed height; modifiers can extend outside them. These numerical checks do not execute `opTransform`, export or slicing.

## Source correction and limits of the evidence

The previous broad panel query included later operations below its ID, including batched hole cutters. Targets now resolve before tool creation; panel construction uses explicit pieces. Every subtraction checks nonempty, disjoint solid identities. No failed operation is suppressed and no conflicting tool/target is silently dropped. Material reservation and modifier trimming retain their separate tools. See [V51_CORRECTIONS.md](V51_CORRECTIONS.md).

Earlier fixes for reserved `hit.type`/`box`, duplicate array `twist`, the missing chamfer enum import, UI forward/scope references and deleted convex crease setbacks remain. The source guards address these known source patterns; they are not a compiler. The user-reported Onshape errors demonstrate why passing mesh checks must not be described as successful CAD regeneration.

## Performance

Existing batching, shared pitch planning, valid-manual fast paths, cached broad-phase bounds and folded identity-operation skips remain. Eyelet vent/inset work is computed once per row. TPU anchors are generated only when enabled; a contact graph checks material assembly without scratch copies/unions.

[performance_results.json](performance_results.json) contains the latest five-sample median **Python planner** comparison, with centers unchanged to 1e-8 mm. It compares the earlier unconditional search with the optimized planner; it is not a full V5.1-versus-V3 CAD benchmark. No measured Onshape speedup is claimed. For the 144-panel reference, 10,296 possible panel pairs reduce to 980 exact-test candidates; skipped pairs were independently checked for zero mesh-volume overlap. The six-eyelet modeling-call inventory remains 54 versus nine, excluding query/validation calls and not predicting wall-clock speed.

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

## Numerical tolerances

Reference circles use 48-sided meshes and rounded corners use tessellated arcs. Positional simplification tolerance is 1e-5 mm. Connectivity excludes only near-zero components below 1e-7 mm³. Re-intersection residue near coincident surfaces is bounded by mesh surface area times four positional tolerances; that is a numerical error bound, not designed material overlap. Onshape analytic surfaces can classify near-tolerance contacts differently.

## Reproduce and remaining acceptance

Run the commands in [README.md](README.md), including `verify_v51.py`. Existing calculated preview figures are earlier independent illustrations, not V5.1 Onshape screenshots.

Compile the **entire** source in Onshape, keeping one version header and both imports. Exercise default Folded/Net, each side/closure, multiple eyelets, the four TPU/modifier combinations and spaced modules. Inspect actual body counts, open holes, exact partitions, native references and modifiers after changing parameters. Measure real regeneration with identical before/after configurations. Actually export/import and inspect layers in the installed Bambu Studio version.

Rigid connectivity, nominal clearance or a contact graph do not establish elastic motion, assembly access, retention, support removal, bond strength, fatigue, creep, comfort, hand clearance or clinical safety. Whole-assembly motion, neutral-axis allowance and arbitrary parameter combinations remain unverified. Print fit/flexure coupons and test on fixtures before any functional prototype; the CAD does not establish medical suitability.

Source SHA-256: `5969cc32d1651e08340ad1c0e588d2b26af71becfc5da5e0940834c66c900f7f`.
