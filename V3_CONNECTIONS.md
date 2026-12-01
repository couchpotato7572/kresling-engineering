# Connection dimensions and tradeoffs (V5.1)

[V51_CORRECTIONS.md](V51_CORRECTIONS.md) is the current reference for independent TPU/modifier switches, interior/exterior placement, common bed orientation and safe Boolean targets. The tables below retain the closure sizing and mechanical tradeoffs.

Use the complete [kreslingEngineering.fs](kreslingEngineering.fs), replacing the whole Feature Studio editor including its starter header. The feature is **Kressling V5.1**, pinned to FeatureScript/library 2144. The existing ring/facet math, exact cut development, taper schedules, alternation, caps, vents, ribs, tabs and crease settings are retained.

This is a CAD prototype generator. **Onshape compilation, Parasolid regeneration, whole-assembly motion and physical tests have not been performed for this revision.** Mesh tests below do not execute FeatureScript. No load capacity, fatigue life, retention force or orthopedic suitability is established.

![Independent connection coupons](closure_preview.png)

## What changed

- V5.1 independently enables separate TPU hinge components and nonprinting modifiers. Both work with continuous or modular layouts; see [V51_CORRECTIONS.md](V51_CORRECTIONS.md) for the current controls and query/placement fixes.
- Eyelet pairs are solved once, valid manual pitch skips the maximum-pitch search, and collars/holes are batched per panel.
- Conservative analytical bounding boxes reject distant collision candidates before exact tests. Candidate contacts still receive the original geometric checks. Modifier trimming uses the same broad phase. The 0.0001 mm box padding is a numerical guard, not a manufacturing clearance.
- Folded joints skip identity transforms and reference copies. Axial knuckles use one bore tool per owner instead of one per finger.
- Several coaxial couplers use **one continuous headed pin**; separate heads cannot pass earlier knuckles. Countersinking is limited to the external fastener entry. Original panel holes are re-cut after mounting connections so reinforcement cannot refill them.
- A small **Connection coupon only** output exercises the selected closure without building the tube, hinges or modifiers.

## Eyelets: cause and fix

The earlier failure came from a fixed-inset row being forced onto a shared net height even when two contained rows could not share that height. The solver now intersects actual panel half-planes with the complete collar row footprint. It moves the row inward as needed, shares a horizontal level where feasible and otherwise uses matching physical edge stations where possible. Compact/tapered rows may need different net heights; containment takes priority over an impossible extra alignment constraint.

Collars and cutters share the same centers. Collars join their owner before normal through-holes are cut. The new batch follows that same sequence and validates row/collar spacing. Protruding tabs have separate connected necks. No eyelet-count-one workaround is used.

| Eyelet control | Meaning / default |
|---|---|
| Eyelets on each side | 1–12; default 1. Counts must fit the panel. |
| Eyelet spacing mode | Automatic spreads the row over feasible space; Manual uses the exact requested pitch. |
| Eyelet Center-to-Center Spacing | Manual default 6 mm. Separate from hole size and edge distance. |
| Minimum gap between eyelet collars | 0.2 mm; permits compact spacing without changing the crease clearance. |
| Collar diameter / tab width | 5 mm. |
| Lacing hole diameter | 2 mm. |
| Eyelet edge distance / tab extension | 5 mm minimum from the trimmed edge; the contained row may move inward. |
| Connection hole layout | Horizontal in the unrotated net, or along the connection edge. Automatic spacing follows that selected row direction. |
| Prefer staggered opposite rows | Optional along-edge staggering where space permits. |
| Collar height / projecting tabs | 0.4 mm inside collar, or Net-only outward tabs. |

Minimum pitch is `max(collar diameter, hole diameter + 2 × minimum wall) + collar gap`. An impossible count/spacing gets an error with the available range. Tested counts include 1–6 and 8. A compact example uses 3 mm collars, 1 mm holes and 3.2 mm manual pitch. Larger counts require larger panels; changing one dimension does not make every pattern valid.

## Eight post-print end closures

Select **End Connection → Connection Type**. These generate actual complementary bodies, not decorative placeholders. Connections repeat at each cell's longitudinal cut. CAD clearance intentionally leaves mating bodies unmerged until assembly; the rest of the net remains connected through its integral hinges.

| Method | Generated design / retention | Tradeoffs and release |
|---|---|---|
| Sliding dovetail | Rounded key and clearance-offset receiver, segmented or continuous; optional terminal stop. | Rigid local joint; axial sliding and assembly order matter. A one-way stop does not prevent reverse withdrawal. |
| Snap-fit hooks | Rounded-root cantilever, entry ramp, engagement tooth, enlarged deflection opening and exposed release pad. | Press the pad to release. Single-material spring response and fatigue require material-specific coupons. |
| Interlocking finger joint | Alternating rounded rectangular fingers, coaxial holes and a separate continuous printed pin. | Good geometric alignment; install cord/cotter in the pin's keeper hole to retain it. Finger count must be odd. |
| Pin-and-hole | Round clevis knuckles with aligned bores and a separate headed pin with keeper hole. | Local articulation about the pin axis; pin and retainer are separate assembly items. |
| Lacing eyelets | Reinforced normal holes with configurable rows. | Flexible transition; cord is installed after printing and is not generated or load-rated. |
| Hook-and-slot | Headed stud enters a large keyhole, then slides along the narrow slot; integral side detents obstruct the return path. | Lift, slide and flex the receiver sides to release. Detent stiffness, access and repeated cycling require testing. |
| Adjustable strap-and-loop | Integral perforated strap, receiving loop and headed button engaging the selected hole. | Bend/stretch the strap over the button for release. Requires a suitably compliant single material; the adjustment pitch is discrete. |
| Screw/bolt closure | Reinforced aligned clevis lugs with hardware clearance bores and optional conical countersink. | Replaceable external hardware is required and not printed. Select compatible bolt length/head/nut and check access. |

End hardware and assembly pins use the primary material; optional captive TPU hinge components are separate bodies. Cord, cotters and metal fasteners are external assembly items where stated. A printable hole or interlock does not prove secure retention. Avoid applying a CAD-only prototype to a person.

### Common mechanical controls

Defaults are deliberately compact to clear the reference two-module tube. Enlarging a connector may require a larger cell or a different placement; the feature rejects interference rather than silently shrinking it.

| Control | Default / effect |
|---|---|
| Connection count | 1 per cell seam or selected module interface. |
| Connection width along seam | 6 mm. |
| Reach across seam / free spring length | 6 mm. |
| Flexible member thickness | 0.8 mm, at least the minimum wall. |
| Connection fit clearance per side | 0.2 mm. |
| Reinforcement / receiver wall | 1.2 mm. |
| Root corner radius | 0.2 mm, limited by the spring thickness and actual profile edges. |
| Connection position | 0.5 of the unused usable edge span; 0–1 changes placement. |
| Swap male and receiver sides | Off; exchanges which edge carries each half. |
| Reverse mechanical axial insertion | Off; reverses pin/rail direction and bayonet slide direction. |
| Hook engagement | 0.6 mm. A slenderness/required-deflection guard rejects very short/thick beams; it is not a material strain certification. |
| Printed pin / stud diameter | 3 mm. A printed pin includes a head, entry chamfer and transverse keeper hole. |
| Pin entry chamfer | 0.2 mm; 0 disables it. |
| Interlocking finger count | 3; choose an odd value up to 9 and increase width when needed. |
| Strap positions / pitch / selected position | 4 / 4 mm / 2. The model shows the selected hole engaged; changing position changes overlap. |
| Fastener diameter | 3 mm; the bore adds per-side clearance. |
| Countersink / head diameter / depth | Off / 6 mm / 1 mm. Head recess must leave the minimum wall in the entry lug. |
| Connection coupon only | Off. Produces two separated small mating panels and any loose printed pin. |

Only relevant dimension groups appear for the selected type. Shared dimensions also size non-dovetail module couplers.

## Dovetail details retained and corrected

Both halves use one folded reference frame and are rigidly transported into the net. The cavity is an offset of the rounded male; the **requested receiver wall is outside the clearance cavity**. Neck width, rounded undercut, wall, attachment and profile radii are validated. Supports route below and around opposite sides of the receiver instead of crossing it.

Receiver overhang and stop thickness are reserved after attachment clipping. Segments distribute evenly over the remaining span. One stop sits beyond the final segment. The existing continuous local translation envelope checks the whole male profiles and a conservative moving-owner prism against the receivers and mating panel. Folded output now reuses existing owner bodies and skips identity transformations; the envelope check is not disabled.

Dovetail defaults remain width 4 mm, depth 2 mm, flare 15°, wall 1 mm, clearance 0.2 mm, radius 0.3 mm, two 6 mm keys with 2 mm minimum gap. Continuous rails, an optional real entry chamfer and a terminal end stop remain available. Whole-tube folding/assembly and compliant deformation are not simulated.

## Independent modules

**Structure layout → Independent modules** removes inter-cell webs and retains one printable solid per cell. The default module connection is **Sliding keyed splice** for new selections; older saved Independent settings remain selectable.

The Module connection selector stays visible in Tiling Connections so shared controls can reference a previously declared parameter; it affects geometry only in Independent single-material modules. Its dimensions and layout fields remain conditional.

Supported methods are Independent, sliding keyed splice, continuous dovetail rail, tab-and-slot with a removable pin, pin-and-socket clevis, lacing and snap-fit. Tab/slot uses a rectangular central tongue and complementary outer fingers secured by the printed pin; pin/socket uses round knuckles. The same builders and fit controls serve end and module joints. One selected polygon edge is used per ring interface, keeping its couplers coaxial.

Keyed/dovetail controls retain module width, engagement length, depth, flare, receiver wall, clearance, polygon edge, optional entry chamfer, stop or keeper-cord hole. Other mechanical module types use the common dimensions and a module polygon-edge selector. Lacing retains its row controls. A keeper-hole dovetail example needs increased depth, such as 6 mm width, 4 mm depth and a 1.5 mm keeper hole.

Rigid or captured local joints can constrain the intended inter-cell transition. **Choose lacing where that boundary must flex freely.** A clevis provides rotation about its pin, not arbitrary flexibility or a proven anatomical load path.

Mechanical module **nets require Spaced layout**; transformed hardware can collide in the unspaced exact development. Folded mode retains assembled coordinates. Default reference-envelope spacing is 14 mm; larger accessories can require more. Mating geometry and local clearances are checked, but a full multi-module assembly sequence is not proven.

## Datums

Optional named references use real Onshape construction-plane and mate-connector operations. No sketch is claimed to be a native datum.

- `KRESLING_MASTER_ORIGIN__LONGITUDINAL_AXIS_Z`: actual coordinate connector at the folded origin; its +Z is the longitudinal axis.
- `PRINT_BED_XY`: actual construction plane at Z=0.
- `NET_SEAM_DATUM_01__A/B`: owner-attached seam midpoint coordinate references. +Z is axial, +X cross-seam and +Y lift/release. Reverse/swap controls update these frames.
- `MODULE_INTERFACE_01__A/B`: corresponding references at the selected module ring edge.
- `CELL_BASE_DATUM_01__FOLDED_REFERENCE`: optional assembled ring-center references, deliberately kept in the folded frame even in Net output.

They live inside this custom feature; they are not separate editable history features. The master connector supplies a legitimate Z-axis reference without inventing an unsupported native datum-axis operation. Hardware centers may differ from the seam-reference origin.

## Performance evidence and actual validation

[performance_results.json](performance_results.json) records five-sample median **Python reference-planner** timings, not Onshape wall-clock times. It also records unchanged row geometry to 1e-8 mm, broad-phase candidates for 144 panels, and the modeling-call inventory for six eyelets. [benchmark_regeneration.py](benchmark_regeneration.py) reproduces the planner comparison without requiring an old checkout.

[closure_validation_results.json](closure_validation_results.json) records nominal new-closure cases. [connection_validation_results.json](connection_validation_results.json) records eyelets, dovetails and module cases. Active checks include the original folded/net regression matrix, integral webs and full-length modifiers, all eight end types, all supported module families, multiple couplers, swapped/reversed joints, countersinks, separated coupons and a 12-sided six-cell net. Skipped broad-phase panel pairs are checked for zero mesh-volume overlap.

Actual Onshape compilation/Parasolid operations, optional chamfers and native reference creation remain unexecuted here. Rounded geometry and countersinks are independently meshed, not a substitute for executing those CAD operations. Bambu export/import and slicing have not been tested. Snap/strap/detent deformation, whole-assembly insertion, support removal, fatigue, retention, pressure distribution and clinical use all need physical validation.

## Compatibility

The exported feature identifier and core geometry parameter IDs remain. The display name is Kressling V5.1. Single and Modular layout tokens remain; TPU/modifiers use independent switches. Older removed material-mode enum values require migration/recreation. New instances default to Exterior; existing instances without the side parameter retain Interior until explicitly changed. Geometry changes can affect downstream edge/face references.
