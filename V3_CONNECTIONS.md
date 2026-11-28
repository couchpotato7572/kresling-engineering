# V3 connection revision

The complete source is [kreslingEngineering.fs](kreslingEngineering.fs). Replace the **entire** Feature Studio editor, including its starter header, with that file and Commit. It retains the supplied **Codex Kresling V3** name and the supplied role-color presets/custom RGB controls. Email headers and quoted older scripts in the upload are not part of the source.

Onshape compilation and Parasolid regeneration have **not** been performed for this revision. The checks below use independent numerical/mesh geometry. They do not establish physical assembly, strength, fatigue life or medical suitability.

## What caused the eyelet failures

The old workflow placed each horizontal row at a fixed inset, found an along-edge interval, then required both seam copies to share one net Y coordinate. For two 5 mm collars on the 60 mm reference tube, those two feasible Y intervals do not overlap. That caused rejection even though each panel can contain a valid multi-hole row. Legacy layout also reserved twice as many along-edge stations to stagger opposite sides, making counts unnecessarily restrictive.

The new solver clips a **row-center region against every actual panel half-plane**, accounting for both end collars, the trimmed-edge setbacks, collar radius and a printable wall margin. It can move the row inward beyond the specified minimum inset. It computes spacing before creating collars, uses the same centers for collars and cutters, unites collars to their owner, then cuts the holes through the complete owner. Hole axes remain normal to their panels in both representations.

A common net-height datum is used when feasible. Otherwise it pairs row midpoints by their stations on the real shared edge where possible, retaining a horizontal row on each panel. If neither pairing constraint is feasible, each row uses its own contained placement; cord can bridge the resulting offset. **Horizontal local rows do not imply that every hole across a tapered or compact seam is coaxial or at the same unfolded Y.** Choose the along-edge layout for station-based connections. This avoids rejecting a physically contained row just to impose an impossible extra alignment constraint.

Automatic spacing searches the actual feasible span for the requested count and distributes holes uniformly. Manual spacing uses the exact requested pitch. The minimum is

```
max(collar diameter, hole diameter + 2 × minimum printable wall) + extra clearance.
```

Reducing pitch therefore requires an appropriately smaller collar and hole; it does not bypass wall checks. Collar rows on the same panel are also checked against one another. Protruding tabs use clipped attachment intervals and individually connected necks, with the same spacing controls. Tabs remain Net-only. Ventilation, TPU-anchor keepouts, panel ownership and whole-model collision checks remain active.

### Eyelet controls

| Control | Default for new instances | Effect |
|---|---|---|
| Connection hole layout | Horizontal row | Row direction is the unrotated net +X, rigidly transported into folded panels. Along-crease layout remains available. |
| Eyelet spacing mode | Automatic | Spread over usable space, or use a manual center-to-center distance. |
| Eyelet spacing | 6 mm | Manual mode only; UI range 0.1–100 mm, with a geometric minimum/maximum reported for the actual pattern. |
| Prefer staggered opposite rows | On | Along-crease layout only. Shifts preferred midpoints where the feasible interval permits; it cannot push collars out of their panel. |
| Eyelets on each side | 1 | One through six. Impossible counts fail with a message identifying count, collar size and inset. |
| Collar diameter / tab width | 5 mm | Independent of hole diameter and pitch. Must retain a printable radial wall. |
| Minimum collar inset / tab extension | 5 mm | Inset rows may move farther inward to fit. Projecting tabs extend outward. |
| Lacing hole diameter | 2 mm | Normal through-hole, cut after union. |
| Eyelet collar height | 0.4 mm | Extra material on the inside face; zero gives a flush hole. |
| Protruding assembly tabs | Off | Connected projecting tabs for a spaced net assembly. |

Examples: a six-sided 60 mm diameter, 30 mm cell with two, three or four eyelets works in the independent reference with 5.2 mm manual spacing or Automatic. A compact three-hole row uses 3 mm collars, 1 mm holes and 3.2 mm manual spacing. A checked five-hole tapered example uses two 60 mm-high cells, 100 mm bottom diameter and 90 mm top diameter. Counts still depend on twist, side count, taper and other accessories.

## Coordinated dovetail geometry

One folded seam frame defines both mating halves. The rounded receiver cavity is a clearance offset of the rounded key. The neck is derived from width, depth and flare angle, and guards require a printable neck and a remaining rounded undercut. The receiver exterior now sits **outside the clearance cavity by the requested wall thickness**; the previous exterior allowed fit clearance to consume the wall.

A near-coplanar module interface exposed another issue: a convex support between a panel and the rail could cross the receiver wall. Supports now use coordinated root, lower crossbar and side-spine profiles routed on opposite sides of the receiver. Root width is at least the printable wall minimum. Their height is derived to clear both panel slabs and keep each transported joint above the print bed, with a 0.05 mm geometric allowance at routed supports. The resulting raised hardware still needs slicer/support and internal-clearance review.

Receiver clearance and end-stop length are reserved **after** clipping the attachment interval. Segmented keys are evenly distributed over the resulting usable span. A single optional stop sits beyond the last receiver; it does not obstruct earlier keys. Continuous rails use the entire usable span.

The old three-position entry check is replaced by a **continuous translation envelope**. Every male component is a parallel prism; extending its complete cross-section over the withdrawal distance gives its full translation sweep. The moving owner panel is conservatively bounded and swept too, covering ribs, collars and flush anchors. These envelopes are checked against every receiver in that joint and the actual mating owner panel in the folded datum. The nominal unchamfered key is used as a conservative envelope if a chamfer is enabled. Bounding the panel can reject a design that relies on a hole or rounded corner for passage.

This checks the local sliding joint continuously, **not** the folding path or simultaneous motion of every cell and attachment. Print coupons and whole-assembly insertion trials remain necessary. Axial entry is from the negative end toward **+Z of the named joint mate connector**. Lead-in chamfers use the real `opChamfer` API with the explicit pinned `ChamferType` import; that actual operation remains untested in Onshape here. TPU-assisted males retain their existing flush captive anchors and exact PLA reservation.

### Loop closure controls

| Control | Default | Effect |
|---|---:|---|
| Dovetail style | Segmented | Separate keys, or one continuous rail. |
| Joint material | Rigid | Rigid halves, or captured TPU male in a PLA/TPU mode. |
| Joint width | 4 mm | Wide head dimension. |
| Engagement depth | 2 mm | Cross-sectional depth from narrow throat to head. |
| Flare angle | 15° | Neck = width − 2 × depth × tan(angle). |
| Receiver wall thickness | 1 mm | Material outside the cavity clearance envelope. |
| Fit clearance per side | 0.2 mm | Printer-calibrated sliding allowance, not a strength rating. |
| Corner radius | 0.3 mm | Analytic sketch arcs; excessive radius is rejected. |
| Segments / key length / minimum gap | 2 / 6 mm / 2 mm | Segmented mode only; receiver overhangs are included in packing. |
| Chamfer insertion end / size | Off / 0.2 mm | Chamfer must be smaller than corner radius and one-third of receiver wall. |
| One-way axial end stop | Off | Limits forward travel only. Reverse withdrawal is still possible. |

## Independent module connections

A visible gap between independent modules is intentional: their inter-cell webs are omitted so each cell prints as its own part. Selecting a connection adds assembly hardware rather than merging those modules into one CAD solid.

**Module connection** offers:

- **Independent:** no connector, preserving the previous default.
- **Rounded eyelets for section lacing:** the existing flexible cord connection, now using the revised multi-eyelet solver.
- **Sliding keyed splice:** one same-material male/receiver pair on a selected edge of each shared ring. It uses the same validated joint builder as the longitudinal closure. Both modules remain separate solids with intentional fit clearance.

A keyed splice fixes the local interface and can obstruct the flexible transition that an inter-cell hinge would otherwise provide. Choose **lacing** where that transition must flex. No articulated splice, generated removable pin, snap latch or load-rated lock is supplied. An optional aligned cross-hole accepts separate removable cord after assembly; it is not a printed pin or proof of retention force.

| Module control | Default | Effect |
|---|---:|---|
| Connector width | 4 mm | Wide head dimension. |
| Engagement length | 6 mm | Axial key length along the selected ring edge. |
| Connector depth | 2 mm | Cross-sectional engagement. |
| Fit clearance per side | 0.2 mm | Clearance offset used by both halves. |
| Minimum receiver wall | 1 mm | Actual exterior material beyond the cavity. |
| Connector flare angle | 15° | Derives neck and undercut. |
| Connector placement – polygon edge | 0 | Edge i to (i+1), zero based. One edge per interface keeps that local joint on one insertion axis. |
| Retention method | Open sliding joint | None, one terminal end stop, or aligned keeper holes for removable cord. |
| Keeper cord hole diameter | 1.5 mm | Cord option only. Requires diameter + two minimum walls within both depth and engagement length. |
| Module insertion chamfer / size | Off / 0.2 mm | Optional entry lead-in with checked limits. |

A keeper-hole example uses **6 mm width, 4 mm depth, 8 mm engagement length, 15° flare and 1.5 mm hole**. The standard 2 mm depth cannot contain that keeper hole and two 0.8 mm ligaments; enabling it without increasing depth is deliberately rejected. The keeper's axis follows the joint cross-section, unlike lacing eyelets whose axes remain normal to their panels.

Folded mode retains assembled coordinates. A keyed **Printable net requires Spaced net print layout**: transported rails project past the flat interface and collide with the neighboring cell in the unspaced exact development. The independent mesh checks confirm this interference. The error recommends the spaced layout instead of producing overlapping or fused bodies. Independent and inset-laced modules retain their existing assembled-net option. Default reference-envelope spacing is 14 mm; large accessories can require more. Multiple rigid joints may still constrain the whole assembly order, which has not been simulated.

## Real reference entities

Enable **Datums and References → Generate named reference entities**. These are native construction-plane and mate-connector operations, not sketches renamed to resemble datums.

| Name | Entity / convention |
|---|---|
| `KRESLING_MASTER_ORIGIN__AXIS_Z` | A real mate connector at the folded reference origin. Its +Z defines the longitudinal axis; X/Y match offset inputs. One connector avoids duplicating an origin and axis at the same location. |
| `PRINT_BED_XY` | An actual construction plane at Z=0, with +Z normal and +X direction. |
| `NET_SEAM_DATUM_01__A/B` | Owner-attached mate connectors for both copies of each longitudinal seam. +Z is low-to-high shared vertex ID, the joint insertion direction. They follow the current folded/net placement. |
| `MODULE_INTERFACE_01__A/B` | Corresponding owner-attached connectors on the selected ring edge for each module interface. |
| `CELL_BASE_DATUM_01__FOLDED_REFERENCE` | Optional real mate connectors at assembled ring centers. These deliberately stay in folded reference coordinates in Net mode. |

Each reference has a name and description. They are generated inside this custom feature, not separate editable history features. There is no invented native datum-axis operation: the master connector's actual Z axis supplies that reference. Export printable solids by role; the plane and mate connectors are not printable material.

## Compatibility and dependencies

All existing parameter IDs and enum members remain; new members are appended. No side-count, cell, taper, compression, exact-unfolding, cap, ventilation, reinforcement, tab, modifier, anchor or material-partition path is replaced. Existing role body-name prefixes remain. The V3 color presets and custom RGB inputs are retained. New feature instances default to Automatic eyelet spacing; the fallback map for older definitions uses Manual and preserves the stored `connectionHolePitch`. Regenerated eyelet locations and dovetail dimensions intentionally change to fix their previous constraints, so review downstream face references and printed fit.

Dependency order: reference rings/faces → full adjacency and cuts → exact development/layout → panel solids/eyelet rows → shared joint builder for closure and module interfaces → separate joint interference checks → hinges/anchors/modifiers → owner unions and PLA/TPU reservation or per-module unions → optional native references/guides. Insertion-check copies and envelopes are deleted before final role selection. Modifiers remain outside all structural unions and material subtractions.

## What was verified

See [connection_validation_results.json](connection_validation_results.json) for individual independent cases, including intended rejection of the unspaced keyed net. Every record marks actual Onshape regeneration and physical assembly as **not run/tested**. The matrix covers one, two, three, four and five eyelets, Auto/Manual, horizontal/along-edge layouts, compact pitch, projecting tabs, folded/net frames, side-count changes and taper; seam key counts, continuous rails, clearances, stops and conservative chamfer envelopes; and two/three modules with taper, custom dimensions, placement edges, retention choices and print layouts.

Source checks verify identifiers, helper references and import structure. Mesh tests check connected owners, open normal bores, collar spacing, disjoint mating solids, receiver-wall envelopes, continuous local insertion envelopes, internal hinge clearance and distinct module components. Native plane/mate-connector creation and `opChamfer` are API-reviewed, not executed by these tests. Physical fit, whole-assembly motion, removal force, creep, fatigue, padding pressure and orthopedic suitability remain unverified.
