# Material components and slicer modifiers

[V51_CORRECTIONS.md](V51_CORRECTIONS.md) describes the current controls. TPU and slicer modifiers are independently enabled; structure layout selects continuous or modular construction. End hardware uses the primary material and can be placed inside or outside. Colors identify roles and do not assign filaments.

## Body roles

- `RIGID__...`: primary-material panels and integral web groups when TPU is enabled. Separate rigid pieces are intentional; captive TPU components connect them.
- `TPU__crease_N`: independent continuous TPU webs with flush round/rectangular captive anchors. Their exact volumes are removed from rigid panels.
- Single-material core/module names remain when TPU is off.
- `ASSEMBLY_PIN__...`: separate primary-material pins with heads, entry chamfers and transverse keeper holes. Install an external cord/cotter retainer.
- `MODIFIER_ONLY_NOT_PRINT__crease_N`: nonprinting slicer setting volumes.
- Native references and guide sketches: reference-only, not exported print material.

TPU geometry uses the existing hinge thickness controls. Anchor heads must leave at least 0.4 mm rigid material between opposite pockets, retain positive head capture and keep the selected edge/hole ligaments. Print and cycle a material-interface coupon; the CAD interlock is not a demonstrated bond, fatigue life or retention rating.

## Modifiers

Enable Generate slicer modifiers independently of TPU. Defaults remain full crease coverage, width 1.5 times the actual computed free gap, 0/0 mm end margins, 0.1 mm allowance and 0.4 mm penetration. Absolute width, transverse offset, crease filters and modifier-only output remain available. Ribbons are separate from every print material, trimmed against unrelated geometry and checked for continuity/endpoint coverage.

## Export / Bambu Studio

1. Generate Net with the desired build face. Use Spaced layout for mechanical module couplers. Inspect holes, clearances, body names, material partitions and the final print-bed pose in Onshape.
2. Export printable rigid/TPU components and any pins, preserving units and their common coordinates. Use a suitable multipart format or coordinate-preserving separate exports; do not independently center or arrange mating material parts.
3. In the installed slicer, group the matching rigid/TPU bodies as parts of one assembly/object and assign their intended filaments. Verify that the chosen printer/feed system supports the particular TPU; filament compatibility varies.
4. Import each modifier as a **modifier** attached to the corresponding object, using the same coordinates. Do not print it as a third material/object. Select local infill, walls or other settings supported by that slicer/version.
5. In modifier-only export mode, export those bodies separately from a matching full model. Native references and sketches are excluded. Check alignment after import.
6. Inspect layers for open bores, captive pocket filling, minimum walls, bridging, undercuts, trapped support and release access. Automatic net orientation puts exterior hardware upward; it does not guarantee support-free printing.

Actual Onshape export and Bambu import/slicing have not been performed here. Multipart import behavior is version-dependent; verify it in the installed application. External cord, cotters, bolts and nuts are not generated hardware.

For hand-space studies, select Exterior and evaluate a padded fixture prototype. Optional interior ribs/caps still occupy space. Geometry alone establishes neither contact comfort nor clinical safety.
