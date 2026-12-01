# Kressling V5.1 corrections

Use the entire [kreslingEngineering.fs](kreslingEngineering.fs), replacing the whole Feature Studio editor. It retains FeatureScript 2144 and both 2144.0 imports. The exported feature ID remains `kreslingEngineering`; the display name is **Kressling V5.1**.

## Boolean and eyelet correction

The previous panel target used `qCreatedBy(panelId, BODY)`. That is a live ancestor query: the batched hole extrusion created later under `panelId + "holes"` could also enter the target. The same cutter then appeared as a tool and a target. Coupon eyelet queries had the same risk. This explains a concrete source path to “Cannot subtract a part from itself”; the screenshot alone does not identify every possible failing operation in a particular document.

Targets now resolve to current solid identities **before** any hole tool is created. Panel queries use explicit panel/collar pieces. Every subtraction goes through `kSubtract`, which checks nonempty solid inputs and disjoint body identities. It neither silently removes conflicting bodies nor catches/skips a failed operation. Material reservation and modifier trimming explicitly retain their tool bodies.

Multiple eyelets keep the exact half-plane row solver, horizontal/along-edge alignment, automatic/manual pitch, batch collars and normal-axis holes. Minimum pitch is `max(collar diameter, hole diameter + 2 × minimum wall) + collar gap`; the collar gap is independent of crease clearance. Smaller safe pitch therefore needs only the spacing/gap controls. Impossible counts and insufficient hole ligaments still reject.

Default collars are 5 mm with 2 mm holes; manual pitch is 6 mm and collar gap 0.2 mm. A compact tested set is 3 mm collars, 1 mm holes and 3.2 mm pitch. Count 1–12 is available, but larger counts need larger faces. Exterior collars add height outside the wall, and cutters start below those collars so their holes remain open through the whole section.

## Independent material and modifier switches

Generation Mode has two independent controls:

| Separate TPU hinge components | Slicer modifiers | Output |
|---|---|---|
| Off | Off | One-material printable structure/modules and any assembly pins |
| Off | On | Same printable geometry plus nonprinting modifier bodies |
| On | Off | Separate rigid panels/web groups and captive TPU hinge components |
| On | On | Both material groups plus separate nonprinting modifiers |

Structure layout controls continuous versus independent modules; it does not assign materials. All eight end closures remain available in each combination. End hardware remains in the primary material; TPU selection changes retained hinge components.

TPU settings include crease selection, round/rectangular captive anchors, anchor count, shaft/head size, flush head thickness, engagement, beam width, minimum pitch and edge ligament. Defaults restore 1.6 mm shafts, 2.6 mm heads, 0.4 mm flush heads, 2.2 mm engagement and two anchors per side. Rectangular heads need at least about 2.44 mm engagement with the default ligament; use 2.6 mm. Hinge thickness uses the existing common hinge controls.

Actual TPU volumes are subtracted from rigid panels with the TPU bodies retained. Heads are flush within the panel thickness. Rigid panels must remain intact; anchors cannot reach lacing/vent holes or unrelated hinges. A bounded exact-contact graph checks assembly connectivity without generating scratch union copies. Rigid components may intentionally be separate pieces connected by the TPU; they are not falsely required to be one rigid solid.

The optional components do not execute when TPU is off. Continuous captive webs are restored; the older removed segmented/fold-specific material modes and TPU-assisted dovetail male are not restored. Saved instances using those obsolete enum values need migration/recreation. Current single-material parameter IDs remain.

## Interior / exterior placement

**End Connection → Connection placement** applies to all eight end closures and module couplers. New features default to **Exterior**. Older instances lacking this parameter retain Interior through compatibility defaults; explicitly select Exterior when updating one.

- Mechanical hardware uses an outward or inward common seam frame. Exterior changes the frame and axial insertion direction together; supports route to actual embedded panel roots rather than mirroring them away from their owners.
- Lacing keeps the same centers and normal bores, with collar height added on the selected surface.
- **Extra hardware standoff**, default 0 mm, adds bisector clearance for mechanical hardware. Larger values increase protrusion and support requirements.
- Existing swap/reverse, fit, thickness, width, count, position, lead-in, stop, countersink and strap-position controls remain. Invalid interference is rejected.

Independent exterior mesh checks constrain accessory roots to the owner's wall thickness and check neighboring panels/hinges. This is not a measured hand-clearance envelope. Optional ribs, tabs, caps and the panel wall itself also affect internal space. Hand fit, pressure and snagging require a physical fixture/padded prototype evaluation.

## Print orientation and coupons

**Net build face** supports Automatic, panel inner surface up and panel outer surface up. Automatic puts exterior hardware upward. The entire structure, TPU components and modifiers receive the same rigid transform. Printable bodies set the nonnegative XY/Z bed placement; nonprinting modifier allowances may extend past them without lifting the print. Loose printed pins are oriented and laid out afterward, so a long pin cannot lift the whole net off the bed. Guides and seam references follow the final net pose; folded cell-base references deliberately remain in the assembled reference frame.

**Connection coupon only** builds separated mating panels and any loose pin, using the same side/build-face settings. It omits full-tube TPU and modifier generation. Coupons are useful for fit studies, not evidence of secure retention.

Turning the hardware upward does not eliminate undercuts or raised supports. Inspect bridge lengths, pin orientation, strap/snap release access and support removal. The default 0.2 mm per-side fit is a calibration starting point. Material strain, fatigue and assembly sequence remain unverified.

## Actual checks and remaining work

[VALIDATION.md](VALIDATION.md) and [v51_validation_results.json](v51_validation_results.json) distinguish source guards/query models from independent mesh tests. The tests cover both placements, folded/net/tapered states, multiple eyelets, the four material/modifier combinations and existing connections. The query identity regression models the ancestor-query failure; it does not execute the Onshape API.

**Onshape compilation/Parasolid regeneration, real before/after Onshape timings, Bambu import/slicing and physical assembly/fatigue testing have not been performed.** No clinical suitability follows from the CAD or mesh checks.
