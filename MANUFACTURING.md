# Single-material printing and slicer modifiers

See [V3_CONNECTIONS.md](V3_CONNECTIONS.md) for closures, module joints, dimensions, datum conventions, compatibility and current validation limits. All CAD print parts now use **one material**. No alternate-material hinge parts, anchor pockets or filament-assignment controls are generated.

The output roles are:

- One connected tube/net, or `SINGLE_MATERIAL__module_N` bodies for independent cells.
- `ASSEMBLY_PIN__interface_...` when a removable printed pin is needed. One continuous pin spans coaxial couplers on an interface. Its head rests on the print bed in Net/coupon output; fit a cord/cotter through the keeper hole after assembly.
- `MODIFIER_ONLY_NOT_PRINT__crease_N`: nonprinting volumes used only to select local slicer settings.
- Optional native references and crease-guide sketches, which are not printable material.

Colors distinguish geometry roles only. They do not assign filaments. Lacing cord, cotters and screw/bolt hardware are external assembly items, not generated material components.

## Modifiers

Enable **Generate slicer modifiers** independently of structure layout. Ribbons follow both panel planes, use a continuous full-length spine, and overlap their intended panel edges. They are not joined into the printable structure. They are trimmed only against unrelated geometry, with continuity and endpoint checks retained.

| Control | Default |
|---|---:|
| Crease selection | All retained creases; fold/type and optional one-based ID filters available |
| Width input | 1.5 × actual computed free crease gap |
| Absolute width alternative | 8 mm |
| Coverage | Full crease; printed-hinge interval available |
| Start/end margins | 0 / 0 mm |
| Surface allowance / penetration | 0.1 / 0.4 mm |
| Transverse offset | 0 mm |
| Output only modifiers | Off |

Actual gap means the sum of the two computed edge setbacks, including thickness clearance. It excludes hinge overlap. Wings are clipped to real panel footprints. Conservative cached bounds reduce unrelated-body candidates before exact interference tests; clipping, one-component, intended-overlap, sampled centerline and endpoint checks remain.

## Bambu Studio workflow

1. Generate Printable net; use Spaced layout for mechanical module connections. Inspect solid names, holes, clearance and reference-only entities in Onshape.
2. Export only the printable core/modules and any assembly pins, preserving units and coordinates. Use a supported STEP or mesh import for the installed Bambu Studio version. Exclude guide sketches, native references and modifier bodies from ordinary printable-part export.
3. Use one filament for all printed bodies. Place loose pins and independent modules as separate objects when arranging the plate; keep each module's geometry intact. Never auto-arrange modifier volumes separately from their owning structure.
4. Export modifiers with identical feature parameters, layout, origin and units. Import through the target object's **Add modifier → Load** function where supported, and confirm their modifier status before changing settings.
5. Choose only slicer-supported local settings, such as infill density/pattern or wall settings. This script does not encode toolpath direction or promise a particular per-modifier option.
6. Inspect layers for walls, hinge continuity, bridges, pin holes, unsupported receiver undersides, purge-free single-filament paths and trapped supports. Raised closure supports can require support despite the panels lying on the bed.
7. Save a Bambu Studio project as 3MF to preserve the slicer setup. Generic CAD export does not create a native Bambu project or establish modifier semantics automatically.

No Onshape export, Bambu import or slicing was executed for this revision. Inspect and calibrate a connection/hinge coupon before a full print. Dimensions are starting values, not universal printer or strength specifications. Single-material hinges, snap beams, straps and rigid panels have competing stiffness/fatigue requirements; a filament name does not establish performance or suitability for contact with a person.
