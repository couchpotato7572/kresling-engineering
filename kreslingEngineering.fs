FeatureScript 2144;
import(path : "onshape/std/common.fs", version : "2144.0");
import(path : "onshape/std/chamfertype.gen.fs", version : "2144.0");

// Exact triangle cut nets and thick-panel design states. See ENGINEERING_GUIDE.md.
// All internal geometry uses unitless millimetres.

export enum KMode
{
    annotation { "Name" : "Folded solid" }
    FOLDED,
    annotation { "Name" : "Printable net" }
    NET
}

export enum KSize
{
    annotation { "Name" : "Circumdiameter" }
    DIAMETER,
    annotation { "Name" : "Polygon perimeter" }
    CIRCUMFERENCE
}

export enum KHeight
{
    annotation { "Name" : "Overall reference height" }
    TOTAL,
    annotation { "Name" : "Reference height per cell" }
    CELL
}

export enum KProfile
{
    annotation { "Name" : "Constant" }
    CONSTANT,
    annotation { "Name" : "Linear taper" }
    LINEAR,
    annotation { "Name" : "Progressive taper" }
    POWER,
    annotation { "Name" : "Custom cell schedule" }
    CUSTOM
}

export enum KCaps
{
    annotation { "Name" : "Open ends" }
    NONE,
    annotation { "Name" : "Bottom only" }
    BOTTOM,
    annotation { "Name" : "Top only" }
    TOP,
    annotation { "Name" : "Both ends" }
    BOTH
}

export enum KHinge
{
    annotation { "Name" : "Specify hinge thickness" }
    THICKNESS,
    annotation { "Name" : "Specify crease depth" }
    DEPTH
}

export enum KManufacturing
{
    annotation { "Name" : "Continuous structure" }
    SINGLE,
    annotation { "Name" : "Independent modules" }
    MODULAR
}

export enum KCreaseSelection
{
    annotation { "Name" : "All retained creases" }
    ALL,
    annotation { "Name" : "Mountain folds" }
    MOUNTAIN,
    annotation { "Name" : "Valley folds" }
    VALLEY,
    annotation { "Name" : "Diagonal panel creases" }
    DIAGONAL,
    annotation { "Name" : "Axial panel creases" }
    AXIAL,
    annotation { "Name" : "Section boundaries" }
    SECTION
}

export enum KConnectionSide
{
    annotation { "Name" : "Exterior - keep hardware out of the hand space" }
    EXTERIOR,
    annotation { "Name" : "Interior" }
    INTERIOR
}

export enum KNetBuildFace
{
    annotation { "Name" : "Automatic for the connection side" }
    AUTO,
    annotation { "Name" : "Panel inner surface facing up" }
    INNER_UP,
    annotation { "Name" : "Panel outer surface facing up" }
    OUTER_UP
}

export enum KAnchorProfile
{
    annotation { "Name" : "Round captive rivet" }
    RIVET,
    annotation { "Name" : "Rectangular captive key" }
    BEAM_KEY
}

export enum KSeamConnection
{
    annotation { "Name" : "Open seam" }
    OPEN,
    annotation { "Name" : "Rounded eyelets for post-print lacing" }
    LACING,
    annotation { "Name" : "Mating dovetail loop closure" }
    DOVETAIL,
    annotation { "Name" : "Snap-fit hooks with release pads" }
    SNAP,
    annotation { "Name" : "Interlocking finger joint with removable pin" }
    FINGER,
    annotation { "Name" : "Pin-and-hole clevis" }
    PIN,
    annotation { "Name" : "Hook-and-slot bayonet" }
    HOOK_SLOT,
    annotation { "Name" : "Adjustable strap-and-loop" }
    STRAP,
    annotation { "Name" : "Screw / bolt closure" }
    BOLT
}

export enum KSectionConnection
{
    annotation { "Name" : "Independent modules" }
    INDEPENDENT,
    annotation { "Name" : "Rounded eyelets for section lacing" }
    LACING,
    annotation { "Name" : "Sliding keyed splice (rigid interface)" }
    KEYED_SPLICE,
    annotation { "Name" : "Dovetail rail splice" }
    DOVETAIL,
    annotation { "Name" : "Tab-and-slot with removable pin" }
    TAB_SLOT,
    annotation { "Name" : "Pin-and-socket clevis" }
    PIN_SOCKET,
    annotation { "Name" : "Snap-fit with release pad" }
    SNAP
}

export enum KModuleLayout
{
    annotation { "Name" : "Keep assembled coordinates" }
    ASSEMBLED,
    annotation { "Name" : "Spaced net print layout" }
    SPACED
}

export enum KModifierWidth
{
    annotation { "Name" : "Multiplier of actual hinge gap" }
    RELATIVE,
    annotation { "Name" : "Absolute ribbon width" }
    ABSOLUTE
}

export enum KModifierCoverage
{
    annotation { "Name" : "Full crease length" }
    FULL,
    annotation { "Name" : "Printed hinge interval" }
    HINGE
}

export enum KConnectionLayout
{
    annotation { "Name" : "Horizontal row in printable net" }
    HORIZONTAL,
    annotation { "Name" : "Along crease with staggered pairs (legacy)" }
    LEGACY
}

export enum KDovetailLayout
{
    annotation { "Name" : "Segmented sliding keys" }
    SEGMENTED,
    annotation { "Name" : "Continuous sliding rail" }
    CONTINUOUS
}

export enum KEyeletSpacing
{
    annotation { "Name" : "Automatic - spread across usable space" }
    AUTO,
    annotation { "Name" : "Manual center-to-center spacing" }
    MANUAL
}

export enum KModuleRetention
{
    annotation { "Name" : "Open sliding joint" }
    NONE,
    annotation { "Name" : "One-way insertion end stop" }
    STOP,
    annotation { "Name" : "Aligned keeper holes for removable cord" }
    CORD
}

export enum KColorPreset
{
    annotation { "Name" : "Blue" }
    BLUE,
    annotation { "Name" : "Green" }
    GREEN,
    annotation { "Name" : "Orange" }
    ORANGE,
    annotation { "Name" : "Red" }
    RED,
    annotation { "Name" : "Yellow" }
    YELLOW,
    annotation { "Name" : "Purple" }
    PURPLE,
    annotation { "Name" : "White" }
    WHITE,
    annotation { "Name" : "Gray" }
    GRAY,
    annotation { "Name" : "Black" }
    BLACK,
    annotation { "Name" : "Custom RGB" }
    CUSTOM
}

// Defaults preserve older geometry choices; TPU and modifiers are independent switches.
const K_MANUFACTURING_DEFAULTS = {
    "tpuEnabled" : false,
    "tpuSelection" : KCreaseSelection.ALL,
    "anchorProfile" : KAnchorProfile.RIVET,
    "anchorShaftD" : 1.6 * millimeter,
    "anchorHeadD" : 2.6 * millimeter,
    "anchorHeadH" : 0.4 * millimeter,
    "anchorEngagement" : 2.2 * millimeter,
    "anchorBeamW" : 1.2 * millimeter,
    "anchorMinPitch" : 5 * millimeter,
    "anchorCount" : 2,
    "anchorLigament" : 0.6 * millimeter,
    "tpuColorPreset" : KColorPreset.GREEN,
    "tpuColorR" : 38,
    "tpuColorG" : 166,
    "tpuColorB" : 102,
    // Defaults here preserve old instances; new dialog defaults favor exterior.
    "connectionSide" : KConnectionSide.INTERIOR,
    "connectionStandOff" : 0 * millimeter,
    "netBuildFace" : KNetBuildFace.INNER_UP,
    "endCount" : 1,
    "endWidth" : 6 * millimeter,
    "endReach" : 6 * millimeter,
    "endThickness" : 0.8 * millimeter,
    "endClearance" : 0.2 * millimeter,
    "endWall" : 1.2 * millimeter,
    "endRootR" : 0.2 * millimeter,
    "endPosition" : 0.5,
    "endPinLead" : 0.2 * millimeter,
    "swapEndSides" : false,
    "endPinD" : 3 * millimeter,
    "endFingers" : 3,
    "endHookDepth" : 0.6 * millimeter,
    "endFastenerD" : 3 * millimeter,
    "endCountersink" : false,
    "endHeadD" : 6 * millimeter,
    "endHeadDepth" : 1 * millimeter,
    "strapPositions" : 4,
    "strapPitch" : 4 * millimeter,
    "strapPosition" : 2,
    "reverseJoint" : false,
    "couponOnly" : false,
    "jointKeeperD" : 0 * millimeter,
    "eyeletGap" : 0.2 * millimeter,
    "eyeletSpacingMode" : KEyeletSpacing.MANUAL,
    "eyeletStagger" : true,
    "showDatums" : false,
    "showCellDatums" : false,
    "moduleConnectorWidth" : 4 * millimeter,
    "moduleEngagementLength" : 6 * millimeter,
    "moduleConnectorDepth" : 2 * millimeter,
    "moduleFitClearance" : 0.2 * millimeter,
    "moduleReceiverWall" : 1 * millimeter,
    "moduleFlareAngle" : 15 * degree,
    "moduleConnectorEdge" : 0,
    "moduleMechanicalEdge" : 0,
    "moduleRetention" : KModuleRetention.NONE,
    "moduleKeeperD" : 1.5 * millimeter,
    "moduleLeadInEnabled" : false,
    "moduleLeadIn" : 0.2 * millimeter,
    "solidColorPreset" : KColorPreset.BLUE,
    "solidColorR" : 77,
    "solidColorG" : 140,
    "solidColorB" : 217,
    "modifierColorPreset" : KColorPreset.ORANGE,
    "modifierColorR" : 242,
    "modifierColorG" : 140,
    "modifierColorB" : 26,
    "modifierWidthMode" : KModifierWidth.RELATIVE,
    "modifierWidthMultiplier" : 1.5,
    "modifierCoverage" : KModifierCoverage.FULL,
    "modifierStartMargin" : 0 * millimeter,
    "modifierEndMargin" : 0 * millimeter,
    "connectionLayout" : KConnectionLayout.HORIZONTAL,
    "connectionHolePitch" : 6 * millimeter,
    "dovetailLayout" : KDovetailLayout.SEGMENTED,
    "dovetailWidth" : 4 * millimeter,
    "dovetailDepth" : 2 * millimeter,
    "dovetailAngle" : 15 * degree,
    "dovetailWall" : 1 * millimeter,
    "dovetailClearance" : 0.2 * millimeter,
    "dovetailRadius" : 0.3 * millimeter,
    "dovetailCount" : 2,
    "dovetailLength" : 6 * millimeter,
    "dovetailSpacing" : 2 * millimeter,
    "dovetailLeadInEnabled" : false,
    "dovetailLeadIn" : 0.2 * millimeter,
    "dovetailStop" : false,
    "manufacturingMode" : KManufacturing.SINGLE,
    "modifierEnabled" : false,
    "modifierOnly" : false,
    "modifierSelection" : KCreaseSelection.ALL,
    "modifierWidth" : 8 * millimeter,
    "modifierHeight" : 0.1 * millimeter,
    "modifierDepth" : 0.4 * millimeter,
    "modifierOffset" : 0 * millimeter,
    "seamConnection" : KSeamConnection.OPEN,
    "seamEyeletW" : 5 * millimeter,
    "seamEyeletDepth" : 5 * millimeter,
    "seamEyeletHoleD" : 2 * millimeter,
    "seamEyeletCount" : 1,
    "projectEyeletTabs" : false,
    "eyeletCollarHeight" : 0.4 * millimeter,
    "sectionConnection" : KSectionConnection.INDEPENDENT,
    "moduleLayout" : KModuleLayout.SPACED,
    "moduleSpacing" : 14 * millimeter,
    "limitCreases" : false,
    "creaseIndices" : [],
    "colorManufacturingRoles" : true
};

annotation { "Feature Type Name" : "Kressling V5.1",
    "Feature Type Description" : "Faceted design states and exact cut nets; not a rigid-folding simulation" }
export const kreslingEngineering = defineFeature(function(context is Context, id is Id, definition is map)
precondition
{
    annotation { "Group Name" : "Generation Mode", "Collapsed By Default" : false }
    {
        annotation { "Name" : "Generate", "Default" : KMode.FOLDED }
        definition.mode is KMode;
        if (definition.mode == KMode.NET)
        {
            annotation { "Name" : "Net build face", "Default" : KNetBuildFace.AUTO,
                "Description" : "Automatic turns exterior hardware upward. The complete net, TPU parts and modifiers are transformed together and lifted onto the print bed. Overhangs may still need support." }
            definition.netBuildFace is KNetBuildFace;
        }
        annotation { "Name" : "Structure layout", "Default" : KManufacturing.SINGLE }
        definition.manufacturingMode is KManufacturing;
        annotation { "Name" : "Generate separate TPU hinge components", "Default" : false,
            "Description" : "Independent of slicer modifiers. Selected webs use flush captive TPU anchors, with their exact volumes removed from the rigid panels." }
        definition.tpuEnabled is boolean;
        annotation { "Name" : "Generate slicer modifiers", "Default" : false }
        definition.modifierEnabled is boolean;
        annotation { "Name" : "Crease guide sketches in net", "Default" : true }
        definition.guides is boolean;
    }
    annotation { "Group Name" : "Basic Kresling Geometry", "Collapsed By Default" : false }
    {
        annotation { "Name" : "Polygon sides" }
        isInteger(definition.sides, { (unitless) : [3, 6, 16] } as IntegerBoundSpec);
        annotation { "Name" : "Cross-section measurement", "Default" : KSize.DIAMETER }
        definition.sizeMode is KSize;
        if (definition.sizeMode == KSize.DIAMETER)
        {
        annotation { "Name" : "Bottom circumdiameter" }
        isLength(definition.diameter, { (millimeter) : [12, 60, 600] } as LengthBoundSpec);
        }
        else
        {
        annotation { "Name" : "Bottom polygon perimeter" }
        isLength(definition.perimeter, { (millimeter) : [30, 180, 2000] } as LengthBoundSpec);
        }
        annotation { "Name" : "Reference height input", "Default" : KHeight.CELL }
        definition.heightMode is KHeight;
        if (definition.heightMode == KHeight.TOTAL)
        {
        annotation { "Name" : "Overall reference height" }
        isLength(definition.totalHeight, { (millimeter) : [5, 90, 1500] } as LengthBoundSpec);
        }
        else
        {
        annotation { "Name" : "Reference cell height" }
        isLength(definition.cellHeight, { (millimeter) : [5, 30, 300] } as LengthBoundSpec);
        }
    }
    annotation { "Group Name" : "Twist and End Plates", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Cell twist / folding angle" }
        isAngle(definition.twist, { (degree) : [1, 75, 179] } as AngleBoundSpec);
        annotation { "Name" : "Clockwise viewed from +Z", "Default" : false }
        definition.clockwise is boolean;
        annotation { "Name" : "End plates", "Default" : KCaps.NONE }
        definition.caps is KCaps;
        if (definition.caps != KCaps.NONE)
        {
        annotation { "Name" : "End plate thickness" }
        isLength(definition.plateT, { (millimeter) : [0.4, 2, 10] } as LengthBoundSpec);
        annotation { "Name" : "End plate center hole diameter" }
        isLength(definition.holeD, { (millimeter) : [0, 0, 300] } as LengthBoundSpec);
        }
    }
    annotation { "Group Name" : "Folding and Compression", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Design compression (0 to 0.65)", "Description" : "Redesigns triangle dimensions; does not simulate folding a fixed printed net." }
        isReal(definition.compression, { (unitless) : [0, 0, 0.65] } as RealBoundSpec);
        annotation { "Name" : "Allowed minimum compression" }
        isReal(definition.minCompression, { (unitless) : [0, 0, 0.65] } as RealBoundSpec);
        annotation { "Name" : "Allowed maximum compression" }
        isReal(definition.maxCompression, { (unitless) : [0, 0.5, 0.65] } as RealBoundSpec);
    }
    annotation { "Group Name" : "Tiling and Repetition", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Number of cells" }
        isInteger(definition.cells, { (unitless) : [1, 1, 8] } as IntegerBoundSpec);
        annotation { "Name" : "Alternate twist direction", "Default" : false }
        definition.alternate is boolean;
        annotation { "Name" : "Seam vertex (zero based)" }
        isInteger(definition.seam, { (unitless) : [0, 0, 15] } as IntegerBoundSpec);
    }
    annotation { "Group Name" : "Tapering and Transitions", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Cross-section profile", "Default" : KProfile.CONSTANT }
        definition.profile is KProfile;
        if (definition.profile == KProfile.LINEAR || definition.profile == KProfile.POWER)
        {
        annotation { "Name" : "Top circumdiameter" }
        isLength(definition.topD, { (millimeter) : [12, 45, 600] } as LengthBoundSpec);
        }
        if (definition.profile == KProfile.POWER)
        {
        annotation { "Name" : "Taper exponent" }
        isReal(definition.exponent, { (unitless) : [0.25, 2, 4] } as RealBoundSpec);
        }
        if (definition.profile != KProfile.CUSTOM)
        {
        annotation { "Name" : "Top center X offset" }
        isLength(definition.offsetX, { (millimeter) : [-200, 0, 200] } as LengthBoundSpec);
        annotation { "Name" : "Top center Y offset" }
        isLength(definition.offsetY, { (millimeter) : [-200, 0, 200] } as LengthBoundSpec);
        }
        else
        {
            annotation { "Name" : "Cells from bottom to top", "Item name" : "Cell", "UIHint" : UIHint.COLLAPSE_ARRAY_ITEMS }
            definition.schedule is array;
            for (var cell in definition.schedule)
            {
                annotation { "Name" : "Reference cell height" }
                isLength(cell.h, { (millimeter) : [5, 30, 300] } as LengthBoundSpec);
                annotation { "Name" : "Top circumdiameter" }
                isLength(cell.d, { (millimeter) : [12, 60, 600] } as LengthBoundSpec);
                annotation { "Name" : "Twist magnitude" }
                isAngle(cell.cellTwist, { (degree) : [1, 75, 179] } as AngleBoundSpec);
                annotation { "Name" : "Top center X (absolute)" }
                isLength(cell.x, { (millimeter) : [-200, 0, 200] } as LengthBoundSpec);
                annotation { "Name" : "Top center Y (absolute)" }
                isLength(cell.y, { (millimeter) : [-200, 0, 200] } as LengthBoundSpec);
            }
        }
    }
    annotation { "Group Name" : "Material and Hinge Settings", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Panel thickness" }
        isLength(definition.panelT, { (millimeter) : [0.4, 1.2, 8] } as LengthBoundSpec);
        annotation { "Name" : "Hinge thickness input", "Default" : KHinge.THICKNESS }
        definition.hingeControl is KHinge;
        if (definition.hingeControl == KHinge.THICKNESS)
        {
        annotation { "Name" : "Hinge web thickness" }
        isLength(definition.hingeT, { (millimeter) : [0.15, 0.4, 2] } as LengthBoundSpec);
        }
        else
        {
        annotation { "Name" : "Crease depth from panel thickness" }
        isLength(definition.creaseDepth, { (millimeter) : [0.1, 0.8, 7] } as LengthBoundSpec);
        }
        annotation { "Name" : "Minimum flexible span across crease" }
        isLength(definition.hingeWidth, { (millimeter) : [0.6, 1.6, 12] } as LengthBoundSpec);
        annotation { "Name" : "Hinge-to-panel overlap" }
        isLength(definition.overlap, { (millimeter) : [0.3, 0.8, 4] } as LengthBoundSpec);
        annotation { "Name" : "Invert web sides", "Default" : false }
        definition.invertHinges is boolean;
    }
    annotation { "Group Name" : "Printing and Manufacturing", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Minimum total crease clearance" }
        isLength(definition.gap, { (millimeter) : [0.2, 0.6, 8] } as LengthBoundSpec);
        annotation { "Name" : "Extra thickness clearance" }
        isLength(definition.clearance, { (millimeter) : [0.05, 0.2, 2] } as LengthBoundSpec);
        annotation { "Name" : "Minimum printable wall" }
        isLength(definition.minWall, { (millimeter) : [0.3, 0.8, 3] } as LengthBoundSpec);
        annotation { "Name" : "Minimum printable web" }
        isLength(definition.minHinge, { (millimeter) : [0.1, 0.3, 1] } as LengthBoundSpec);
        annotation { "Name" : "Minimum hinge end relief" }
        isLength(definition.relief, { (millimeter) : [0.4, 1, 6] } as LengthBoundSpec);
        annotation { "Name" : "Round panel outline corners", "Default" : false }
        definition.roundPanels is boolean;
        if (definition.roundPanels)
        {
        annotation { "Name" : "Panel corner radius" }
        isLength(definition.cornerR, { (millimeter) : [0.1, 0.3, 2] } as LengthBoundSpec);
        }
        annotation { "Name" : "Net rotation on print bed" }
        isAngle(definition.netAngle, { (degree) : [-180, 0, 180] } as AngleBoundSpec);
    }
    annotation { "Group Name" : "Splint Integration Features", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Panel ventilation hole diameter (0 = none)" }
        isLength(definition.ventD, { (millimeter) : [0, 0, 20] } as LengthBoundSpec);
        annotation { "Name" : "Minimum hole / slot ligament" }
        isLength(definition.ligament, { (millimeter) : [0.5, 2, 8] } as LengthBoundSpec);
        annotation { "Name" : "Interior panel reinforcement islands", "Default" : false }
        definition.ribs is boolean;
        if (definition.ribs)
        {
        annotation { "Name" : "Reinforcement height" }
        isLength(definition.ribH, { (millimeter) : [0.3, 0.8, 4] } as LengthBoundSpec);
        annotation { "Name" : "Reinforcement setback from panel edges" }
        isLength(definition.ribInset, { (millimeter) : [1, 3, 12] } as LengthBoundSpec);
        }
        if (definition.caps == KCaps.NONE)
        {
        annotation { "Name" : "One slotted attachment tab at each end", "Default" : false }
        definition.tabs is boolean;
            if (definition.tabs)
            {
        annotation { "Name" : "Tab width along end edge" }
        isLength(definition.tabW, { (millimeter) : [6, 16, 40] } as LengthBoundSpec);
        annotation { "Name" : "Tab extension" }
        isLength(definition.tabL, { (millimeter) : [5, 10, 30] } as LengthBoundSpec);
        annotation { "Name" : "Strap slot opening" }
        isLength(definition.slotOpening, { (millimeter) : [1, 2, 6] } as LengthBoundSpec);
            }
        }
    }
    annotation { "Group Name" : "Manufacturing and Connections", "Collapsed By Default" : true }
    {
    annotation { "Group Name" : "Infill Modifier Settings", "Collapsed By Default" : true }
    {
        if (definition.modifierEnabled)
        {
        annotation { "Name" : "Modifier crease types", "Default" : KCreaseSelection.ALL }
        definition.modifierSelection is KCreaseSelection;
        annotation { "Name" : "Ribbon width input", "Default" : KModifierWidth.RELATIVE }
        definition.modifierWidthMode is KModifierWidth;
        if (definition.modifierWidthMode == KModifierWidth.RELATIVE)
        {
            annotation { "Name" : "Width multiplier", "Description" : "Multiplies the actual sum of both computed crease setbacks, including thickness clearance." }
            isReal(definition.modifierWidthMultiplier, { (unitless) : [1.05, 1.5, 5] } as RealBoundSpec);
        }
        else
        {
        annotation { "Name" : "Modifier width across crease" }
        isLength(definition.modifierWidth, { (millimeter) : [1, 8, 30] } as LengthBoundSpec);
        }
        annotation { "Name" : "Seam coverage", "Default" : KModifierCoverage.FULL }
        definition.modifierCoverage is KModifierCoverage;
        annotation { "Name" : "Start margin (inward)", "Description" : "Zero reaches the reference crease endpoint." }
        isLength(definition.modifierStartMargin, { (millimeter) : [0, 0, 20] } as LengthBoundSpec);
        annotation { "Name" : "End margin (inward)" }
        isLength(definition.modifierEndMargin, { (millimeter) : [0, 0, 20] } as LengthBoundSpec);
        annotation { "Name" : "Modifier surface allowance" }
        isLength(definition.modifierHeight, { (millimeter) : [0, 0.1, 3] } as LengthBoundSpec);
        annotation { "Name" : "Modifier penetration from hinge side" }
        isLength(definition.modifierDepth, { (millimeter) : [0.1, 0.4, 8] } as LengthBoundSpec);
        annotation { "Name" : "Modifier offset from centerline" }
        isLength(definition.modifierOffset, { (millimeter) : [-10, 0, 10] } as LengthBoundSpec);
        }
    }
    if (definition.tpuEnabled)
    {
    annotation { "Group Name" : "TPU Components", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Creases receiving TPU", "Default" : KCreaseSelection.ALL }
        definition.tpuSelection is KCreaseSelection;
        annotation { "Name" : "Captive anchor shape", "Default" : KAnchorProfile.RIVET }
        definition.anchorProfile is KAnchorProfile;
        annotation { "Name" : "Anchors on each side of a crease" }
        isInteger(definition.anchorCount, { (unitless) : [1, 2, 6] } as IntegerBoundSpec);
        annotation { "Name" : "Anchor shaft diameter / key width" }
        isLength(definition.anchorShaftD, { (millimeter) : [1, 1.6, 5] } as LengthBoundSpec);
        annotation { "Name" : "Anchor head diameter / key width" }
        isLength(definition.anchorHeadD, { (millimeter) : [1.8, 2.6, 8] } as LengthBoundSpec);
        annotation { "Name" : "Flush captive head thickness" }
        isLength(definition.anchorHeadH, { (millimeter) : [0.3, 0.4, 1.5] } as LengthBoundSpec);
        annotation { "Name" : "Anchor engagement into panel" }
        isLength(definition.anchorEngagement, { (millimeter) : [1.5, 2.2, 10] } as LengthBoundSpec);
        annotation { "Name" : "Anchor beam width" }
        isLength(definition.anchorBeamW, { (millimeter) : [0.8, 1.2, 5] } as LengthBoundSpec);
        annotation { "Name" : "Minimum anchor pitch" }
        isLength(definition.anchorMinPitch, { (millimeter) : [3, 5, 20] } as LengthBoundSpec);
        annotation { "Name" : "Anchor edge ligament" }
        isLength(definition.anchorLigament, { (millimeter) : [0.4, 0.6, 3] } as LengthBoundSpec);
        annotation { "Name" : "TPU component color", "Default" : KColorPreset.GREEN }
        definition.tpuColorPreset is KColorPreset;
        if (definition.tpuColorPreset == KColorPreset.CUSTOM)
        {
            annotation { "Name" : "TPU red" }
            isInteger(definition.tpuColorR, { (unitless) : [0, 38, 255] } as IntegerBoundSpec);
            annotation { "Name" : "TPU green" }
            isInteger(definition.tpuColorG, { (unitless) : [0, 166, 255] } as IntegerBoundSpec);
            annotation { "Name" : "TPU blue" }
            isInteger(definition.tpuColorB, { (unitless) : [0, 102, 255] } as IntegerBoundSpec);
        }
    }
    }
    annotation { "Group Name" : "End Connection", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Connection Type", "Default" : KSeamConnection.OPEN, "Description" : "Choose the post-print closure. Snap/strap options require a calibrated hinge-capable single material; external cord/bolts are not generated." }
        definition.seamConnection is KSeamConnection;
        annotation { "Name" : "Connection placement", "Default" : KConnectionSide.EXTERIOR,
            "Description" : "Applies to every end/module connection, including eyelet collars. Exterior routes hardware outside the reference wall; attachment roots remain embedded in their panels." }
        definition.connectionSide is KConnectionSide;
        annotation { "Name" : "Extra hardware standoff", "Description" : "Additional normal-bisector space for mechanical hardware. Larger values increase snag/support requirements." }
        isLength(definition.connectionStandOff, { (millimeter) : [0, 0, 10] } as LengthBoundSpec);
        if (definition.seamConnection != KSeamConnection.OPEN && definition.seamConnection != KSeamConnection.LACING || definition.manufacturingMode == KManufacturing.MODULAR)
        {
            annotation { "Name" : "Swap male and receiver sides", "Default" : false }
            definition.swapEndSides is boolean;
        }
        if (definition.seamConnection != KSeamConnection.OPEN && definition.seamConnection != KSeamConnection.LACING || definition.manufacturingMode == KManufacturing.MODULAR)
        {
            annotation { "Name" : "Reverse mechanical axial insertion", "Default" : false }
            definition.reverseJoint is boolean;
        }
        if (definition.seamConnection != KSeamConnection.OPEN)
        {
            annotation { "Name" : "Connection coupon only", "Default" : false, "Description" : "Generate two small separated panel coupons and only the selected end connection for fast fit trials." }
            definition.couponOnly is boolean;
        }
    }
    annotation { "Group Name" : "Tiling Connections", "Collapsed By Default" : true }
    {
        // Shared controls below compare this selector, so it must be declared
        // here unconditionally, before any of those visibility conditions.
        annotation { "Name" : "Module connection", "Default" : KSectionConnection.KEYED_SPLICE, "Description" : "Used only for independent modules. Lacing allows a flexible transition; keyed splices require sliding assembly." }
        definition.sectionConnection is KSectionConnection;
        if (definition.manufacturingMode == KManufacturing.MODULAR)
        {
        if (definition.sectionConnection == KSectionConnection.KEYED_SPLICE || definition.sectionConnection == KSectionConnection.DOVETAIL)
        {
            annotation { "Name" : "Connector width", "Description" : "Wide head dimension; a rigid local splice fixes the selected interface. Choose lacing where the boundary must flex." }
            isLength(definition.moduleConnectorWidth, { (millimeter) : [2.5, 4, 10] } as LengthBoundSpec);
            annotation { "Name" : "Engagement length", "Description" : "Key length along the selected polygon edge and insertion axis." }
            isLength(definition.moduleEngagementLength, { (millimeter) : [3, 6, 30] } as LengthBoundSpec);
            annotation { "Name" : "Connector depth" }
            isLength(definition.moduleConnectorDepth, { (millimeter) : [1, 2, 5] } as LengthBoundSpec);
            annotation { "Name" : "Fit clearance per side" }
            isLength(definition.moduleFitClearance, { (millimeter) : [0.1, 0.2, 0.6] } as LengthBoundSpec);
            annotation { "Name" : "Minimum receiver wall" }
            isLength(definition.moduleReceiverWall, { (millimeter) : [0.6, 1, 3] } as LengthBoundSpec);
            annotation { "Name" : "Connector flare angle" }
            isAngle(definition.moduleFlareAngle, { (degree) : [5, 15, 30] } as AngleBoundSpec);
            annotation { "Name" : "Connector placement - polygon edge", "Description" : "Zero-based edge i to (i+1) on each shared ring. One splice per interface keeps all keys on one insertion axis." }
            isInteger(definition.moduleConnectorEdge, { (unitless) : [0, 0, 15] } as IntegerBoundSpec);
            annotation { "Name" : "Retention method", "Default" : KModuleRetention.NONE }
            definition.moduleRetention is KModuleRetention;
            if (definition.moduleRetention == KModuleRetention.CORD)
            {
                annotation { "Name" : "Keeper cord hole diameter", "Description" : "Aligned holes through key and receiver; insert separate removable cord after sliding the joint together." }
                isLength(definition.moduleKeeperD, { (millimeter) : [0.8, 1.5, 3] } as LengthBoundSpec);
            }
            annotation { "Name" : "Module insertion chamfer", "Default" : false }
            definition.moduleLeadInEnabled is boolean;
            if (definition.moduleLeadInEnabled)
            {
                annotation { "Name" : "Module chamfer size" }
                isLength(definition.moduleLeadIn, { (millimeter) : [0.05, 0.2, 0.6] } as LengthBoundSpec);
            }
        }
        if (definition.sectionConnection != KSectionConnection.INDEPENDENT && definition.sectionConnection != KSectionConnection.LACING && definition.sectionConnection != KSectionConnection.KEYED_SPLICE && definition.sectionConnection != KSectionConnection.DOVETAIL)
        {
            annotation { "Name" : "Module connector polygon edge" }
            isInteger(definition.moduleMechanicalEdge, { (unitless) : [0, 0, 15] } as IntegerBoundSpec);
        }
        annotation { "Name" : "Module layout", "Default" : KModuleLayout.SPACED }
        definition.moduleLayout is KModuleLayout;
        if (definition.moduleLayout == KModuleLayout.SPACED)
        {
        annotation { "Name" : "Space between module reference envelopes" }
        isLength(definition.moduleSpacing, { (millimeter) : [2, 14, 100] } as LengthBoundSpec);
        }
        }
    }
    if (definition.seamConnection != KSeamConnection.OPEN && definition.seamConnection != KSeamConnection.LACING && definition.seamConnection != KSeamConnection.DOVETAIL ||
        definition.manufacturingMode == KManufacturing.MODULAR && definition.sectionConnection != KSectionConnection.INDEPENDENT && definition.sectionConnection != KSectionConnection.LACING && definition.sectionConnection != KSectionConnection.KEYED_SPLICE && definition.sectionConnection != KSectionConnection.DOVETAIL)
    {
    annotation { "Group Name" : "Mechanical Connection Dimensions", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Connection count" }
        isInteger(definition.endCount, { (unitless) : [1, 1, 6] } as IntegerBoundSpec);
        annotation { "Name" : "Connection width along seam" }
        isLength(definition.endWidth, { (millimeter) : [6, 6, 30] } as LengthBoundSpec);
        annotation { "Name" : "Reach across seam / free spring length" }
        isLength(definition.endReach, { (millimeter) : [5, 6, 25] } as LengthBoundSpec);
        annotation { "Name" : "Flexible member thickness", "Description" : "Snap beam or strap thickness. Calibrate flexure and release with the chosen single material." }
        isLength(definition.endThickness, { (millimeter) : [0.6, 0.8, 3] } as LengthBoundSpec);
        annotation { "Name" : "Connection fit clearance per side" }
        isLength(definition.endClearance, { (millimeter) : [0.1, 0.2, 0.6] } as LengthBoundSpec);
        annotation { "Name" : "Reinforcement / receiver wall" }
        isLength(definition.endWall, { (millimeter) : [0.6, 1.2, 4] } as LengthBoundSpec);
        annotation { "Name" : "Root corner radius" }
        isLength(definition.endRootR, { (millimeter) : [0.1, 0.2, 0.5] } as LengthBoundSpec);
        annotation { "Name" : "Connection position along usable edge" }
        isReal(definition.endPosition, { (unitless) : [0, 0.5, 1] } as RealBoundSpec);
        if (definition.seamConnection == KSeamConnection.SNAP || definition.manufacturingMode == KManufacturing.MODULAR && definition.sectionConnection == KSectionConnection.SNAP)
        {
            annotation { "Name" : "Hook engagement / required snap deflection" }
            isLength(definition.endHookDepth, { (millimeter) : [0.3, 0.6, 2] } as LengthBoundSpec);
        }
        if (definition.seamConnection == KSeamConnection.FINGER || definition.seamConnection == KSeamConnection.PIN || definition.seamConnection == KSeamConnection.HOOK_SLOT ||
            definition.manufacturingMode == KManufacturing.MODULAR && (definition.sectionConnection == KSectionConnection.PIN_SOCKET || definition.sectionConnection == KSectionConnection.TAB_SLOT))
        {
            annotation { "Name" : "Printed pin / stud diameter" }
            isLength(definition.endPinD, { (millimeter) : [2.4, 3, 8] } as LengthBoundSpec);
        }
        if (definition.seamConnection == KSeamConnection.FINGER || definition.seamConnection == KSeamConnection.PIN ||
            definition.manufacturingMode == KManufacturing.MODULAR && (definition.sectionConnection == KSectionConnection.PIN_SOCKET || definition.sectionConnection == KSectionConnection.TAB_SLOT))
        {
            annotation { "Name" : "Pin entry chamfer (0 = none)" }
            isLength(definition.endPinLead, { (millimeter) : [0, 0.2, 0.6] } as LengthBoundSpec);
        }
        if (definition.seamConnection == KSeamConnection.FINGER)
        {
            annotation { "Name" : "Interlocking fingers (odd count)" }
            isInteger(definition.endFingers, { (unitless) : [3, 3, 9] } as IntegerBoundSpec);
        }
        if (definition.seamConnection == KSeamConnection.STRAP)
        {
            annotation { "Name" : "Strap adjustment positions" }
            isInteger(definition.strapPositions, { (unitless) : [2, 4, 8] } as IntegerBoundSpec);
            annotation { "Name" : "Strap adjustment pitch" }
            isLength(definition.strapPitch, { (millimeter) : [3, 4, 8] } as LengthBoundSpec);
            annotation { "Name" : "Selected strap position (one based)" }
            isInteger(definition.strapPosition, { (unitless) : [1, 2, 8] } as IntegerBoundSpec);
        }
        if (definition.seamConnection == KSeamConnection.BOLT)
        {
            annotation { "Name" : "Fastener shank diameter", "Description" : "External bolt/screw is not generated. Bore diameter includes the per-side fit clearance." }
            isLength(definition.endFastenerD, { (millimeter) : [2, 3, 6] } as LengthBoundSpec);
            annotation { "Name" : "Countersink at entry", "Default" : false }
            definition.endCountersink is boolean;
            if (definition.endCountersink)
            {
                annotation { "Name" : "Countersink head diameter" }
                isLength(definition.endHeadD, { (millimeter) : [4, 6, 12] } as LengthBoundSpec);
                annotation { "Name" : "Countersink depth" }
                isLength(definition.endHeadDepth, { (millimeter) : [0.5, 1, 3] } as LengthBoundSpec);
            }
        }
    }
    }
    if (definition.seamConnection == KSeamConnection.DOVETAIL)
    {
    annotation { "Group Name" : "Loop Closure and Dovetail", "Collapsed By Default" : false }
    {
        annotation { "Name" : "Dovetail style", "Default" : KDovetailLayout.SEGMENTED }
        definition.dovetailLayout is KDovetailLayout;
        annotation { "Name" : "Joint width", "Description" : "Maximum male head width; the neck is derived from depth and flare angle." }
        isLength(definition.dovetailWidth, { (millimeter) : [2.5, 4, 10] } as LengthBoundSpec);
        annotation { "Name" : "Engagement depth" }
        isLength(definition.dovetailDepth, { (millimeter) : [1, 2, 5] } as LengthBoundSpec);
        annotation { "Name" : "Flare angle", "Description" : "Head widening per side over the engagement depth. Excess angle can leave an undersized neck." }
        isAngle(definition.dovetailAngle, { (degree) : [5, 15, 30] } as AngleBoundSpec);
        annotation { "Name" : "Receiver wall thickness" }
        isLength(definition.dovetailWall, { (millimeter) : [0.6, 1, 3] } as LengthBoundSpec);
        annotation { "Name" : "Fit clearance per side", "Description" : "Offset from the rounded male profile; receiver wall thickness is preserved outside this clearance." }
        isLength(definition.dovetailClearance, { (millimeter) : [0.1, 0.2, 0.6] } as LengthBoundSpec);
        annotation { "Name" : "Corner radius" }
        isLength(definition.dovetailRadius, { (millimeter) : [0.05, 0.3, 0.8] } as LengthBoundSpec);
        if (definition.dovetailLayout == KDovetailLayout.SEGMENTED)
        {
        annotation { "Name" : "Segments per cell seam" }
        isInteger(definition.dovetailCount, { (unitless) : [1, 2, 6] } as IntegerBoundSpec);
        annotation { "Name" : "Key length along seam" }
        isLength(definition.dovetailLength, { (millimeter) : [3, 6, 30] } as LengthBoundSpec);
        annotation { "Name" : "Minimum gap between keys" }
        isLength(definition.dovetailSpacing, { (millimeter) : [0.5, 2, 12] } as LengthBoundSpec);
        }
        annotation { "Name" : "Chamfer the insertion end", "Default" : false }
        definition.dovetailLeadInEnabled is boolean;
        if (definition.dovetailLeadInEnabled)
        {
        annotation { "Name" : "Lead-in chamfer" }
        isLength(definition.dovetailLeadIn, { (millimeter) : [0.05, 0.2, 0.6] } as LengthBoundSpec);
        }
        annotation { "Name" : "One-way axial end stop", "Default" : false, "Description" : "Stops further insertion in one direction; does not lock both axial directions or establish retention strength." }
        definition.dovetailStop is boolean;
    }
    }
    if (definition.seamConnection == KSeamConnection.LACING || (definition.manufacturingMode == KManufacturing.MODULAR && definition.sectionConnection == KSectionConnection.LACING))
    {
    annotation { "Group Name" : "Connection Settings", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Connection hole layout", "Default" : KConnectionLayout.HORIZONTAL,
            "Description" : "Hole centers follow net +X; every bore remains normal to its owning panel. The pattern is transported into the folded model." }
        definition.connectionLayout is KConnectionLayout;
        annotation { "Name" : "Minimum gap between eyelet collars", "Description" : "Minimum permitted center spacing is derived from collar/hole/wall dimensions plus this gap." }
        isLength(definition.eyeletGap, { (millimeter) : [0.05, 0.2, 2] } as LengthBoundSpec);
        annotation { "Name" : "Eyelet spacing mode", "Default" : KEyeletSpacing.AUTO,
            "Description" : "Automatic spreads the count over feasible panel space; Manual uses the exact center spacing." }
        definition.eyeletSpacingMode is KEyeletSpacing;
        if (definition.eyeletSpacingMode == KEyeletSpacing.MANUAL)
        {
            annotation { "Name" : "Eyelet Center-to-Center Spacing", "Description" : "Center-to-center distance, separate from hole/collar size and panel-edge inset. Minimum is derived from the actual collar and wall dimensions." }
            isLength(definition.connectionHolePitch, { (millimeter) : [0.1, 6, 100] } as LengthBoundSpec);
        }
        if (definition.connectionLayout == KConnectionLayout.LEGACY)
        {
            annotation { "Name" : "Prefer staggered opposite rows", "Default" : true }
            definition.eyeletStagger is boolean;
        }
        annotation { "Name" : "Protruding assembly tabs (net only)", "Default" : false }
        definition.projectEyeletTabs is boolean;
        if (!definition.projectEyeletTabs)
        {
            annotation { "Name" : "Eyelet collar height above panel" }
            isLength(definition.eyeletCollarHeight, { (millimeter) : [0, 0.4, 2] } as LengthBoundSpec);
        }
        annotation { "Name" : "Collar diameter / tab width" }
        isLength(definition.seamEyeletW, { (millimeter) : [3, 5, 16] } as LengthBoundSpec);
        annotation { "Name" : "Eyelet edge distance / tab extension", "Description" : "Minimum distance from the trimmed edge; the row can move inward to fit every collar. Tabs extend outward by this amount." }
        isLength(definition.seamEyeletDepth, { (millimeter) : [0.2, 5, 16] } as LengthBoundSpec);
        annotation { "Name" : "Lacing hole diameter" }
        isLength(definition.seamEyeletHoleD, { (millimeter) : [1, 2, 8] } as LengthBoundSpec);
        annotation { "Name" : "Eyelets on each side of a connection" }
        isInteger(definition.seamEyeletCount, { (unitless) : [1, 1, 12] } as IntegerBoundSpec);
    }
    }
    annotation { "Group Name" : "Datums and References", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Generate named reference entities", "Default" : false,
            "Description" : "Real construction plane and mate connectors; not printable geometry. Connector +Z marks the insertion direction." }
        definition.showDatums is boolean;
        if (definition.showDatums)
        {
            annotation { "Name" : "Cell base reference connectors", "Default" : false }
            definition.showCellDatums is boolean;
        }
    }
    annotation { "Group Name" : "Export and Manufacturing", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Color solid and modifier bodies", "Default" : true,
            "Description" : "Colors each role so the parts are easy to tell apart. Turn off to keep the default part appearance." }
        definition.colorManufacturingRoles is boolean;
        if (definition.colorManufacturingRoles)
        {
            annotation { "Name" : "Solid color", "Default" : KColorPreset.BLUE }
            definition.solidColorPreset is KColorPreset;
            if (definition.solidColorPreset == KColorPreset.CUSTOM)
            {
                annotation { "Name" : "Solid red (0 to 255)" }
                isInteger(definition.solidColorR, { (unitless) : [0, 77, 255] } as IntegerBoundSpec);
                annotation { "Name" : "Solid green (0 to 255)" }
                isInteger(definition.solidColorG, { (unitless) : [0, 140, 255] } as IntegerBoundSpec);
                annotation { "Name" : "Solid blue (0 to 255)" }
                isInteger(definition.solidColorB, { (unitless) : [0, 217, 255] } as IntegerBoundSpec);
            }
            if (definition.modifierEnabled)
            {
                annotation { "Name" : "Infill modifier color", "Default" : KColorPreset.ORANGE }
                definition.modifierColorPreset is KColorPreset;
                if (definition.modifierColorPreset == KColorPreset.CUSTOM)
                {
                    annotation { "Name" : "Modifier red (0 to 255)" }
                    isInteger(definition.modifierColorR, { (unitless) : [0, 242, 255] } as IntegerBoundSpec);
                    annotation { "Name" : "Modifier green (0 to 255)" }
                    isInteger(definition.modifierColorG, { (unitless) : [0, 140, 255] } as IntegerBoundSpec);
                    annotation { "Name" : "Modifier blue (0 to 255)" }
                    isInteger(definition.modifierColorB, { (unitless) : [0, 26, 255] } as IntegerBoundSpec);
                }
            }
        }
        if (definition.modifierEnabled)
        {
        annotation { "Name" : "Output only modifiers for separate export", "Default" : false }
        definition.modifierOnly is boolean;
        }
        annotation { "Name" : "Restrict TPU and modifiers to listed crease IDs", "Default" : false }
        definition.limitCreases is boolean;
        if (definition.limitCreases)
        {
            annotation { "Name" : "One-based crease IDs", "Item name" : "Crease" }
            definition.creaseIndices is array;
            for (var selected in definition.creaseIndices)
            {
                annotation { "Name" : "Crease ID" }
                isInteger(selected.manufacturingCreaseIndex, { (unitless) : [1, 1, 1024] } as IntegerBoundSpec);
            }
        }
    }
    }
}
{
    definition = mergeMaps(K_MANUFACTURING_DEFAULTS, definition);
    const modular = definition.manufacturingMode == KManufacturing.MODULAR;
    const makeModifiers = definition.modifierEnabled;
    if (definition.couponOnly && definition.seamConnection != KSeamConnection.OPEN)
    {
        const couponDefinition = mergeMaps(definition, { "manufacturingMode" : KManufacturing.SINGLE, "mode" : KMode.NET, "tpuEnabled" : false, "modifierEnabled" : false });
        kManufacturingValidation(couponDefinition);
        kEndValidation(couponDefinition);
        kConnectionCoupon(context, id, couponDefinition);
        return;
    }
    kManufacturingValidation(definition);
    kEndValidation(definition);
    const mm = millimeter;
    const n = definition.sides;
    const count = definition.cells;
    const alpha = 2 * PI / n;
    if (definition.seam >= n)
        throw regenError("Seam vertex must be smaller than the polygon side count.", ["seam"]);
    if (definition.minCompression > definition.maxCompression ||
        definition.compression < definition.minCompression || definition.compression > definition.maxCompression)
        throw regenError("Compression must lie between the selected minimum and maximum.",
                         ["compression", "minCompression", "maxCompression"]);
    if (definition.profile == KProfile.CUSTOM && size(definition.schedule) != count)
        throw regenError("The custom schedule must contain exactly one entry per cell.", ["schedule", "cells"]);

    const panelT = definition.panelT / mm;
    const plateT = definition.caps == KCaps.NONE ? panelT : definition.plateT / mm;
    const hingeT = definition.hingeControl == KHinge.THICKNESS ?
                   definition.hingeT / mm : panelT - definition.creaseDepth / mm;
    const overlap = definition.overlap / mm;
    const clearance = definition.clearance / mm;
    const halfGap = max(definition.gap / mm, definition.hingeWidth / mm) / 2;
    const ligament = definition.ligament / mm;
    const ventR = definition.ventD / mm / 2;
    const holeR = definition.caps == KCaps.NONE ? 0 : definition.holeD / mm / 2;
    const cornerR = definition.roundPanels ? definition.cornerR / mm : 0;
    if (panelT < definition.minWall / mm || plateT < definition.minWall / mm)
        throw regenError("Panel and end plate thickness must meet the printable wall minimum.", ["panelT", "plateT", "minWall"]);
    if (hingeT < definition.minHinge / mm || hingeT > 0.8 * min(panelT, plateT))
        throw regenError("Web thickness must meet the printable minimum and be at most 80% of each adjoining wall.",
                         ["hingeT", "creaseDepth", "minHinge"]);
    if (cornerR > overlap / 2)
        throw regenError("Use a panel corner radius no greater than half the hinge overlap.", ["cornerR", "overlap"]);

    const baseR = definition.sizeMode == KSize.DIAMETER ? definition.diameter / mm / 2 :
                  definition.perimeter / mm / (2 * n * sin(alpha / 2 * radian));
    const referenceH = definition.heightMode == KHeight.TOTAL ? definition.totalHeight / mm / count : definition.cellHeight / mm;
    const hand = definition.clockwise ? -1 : 1;
    var vertices = [];
    var centers = [vector(0, 0, 0)];
    var radii = [baseR];
    var signs = [];
    var angle = 0;
    var z = 0;
    for (var ring = 0; ring <= count; ring += 1)
    {
        if (ring > 0)
        {
            const k = ring - 1;
            const sg = hand * ((definition.alternate && k % 2 == 1) ? -1 : 1);
            signs = append(signs, sg);
            var r = baseR;
            var cx = 0;
            var cy = 0;
            var h = referenceH;
            var phi = definition.twist / radian;
            if (definition.profile == KProfile.CUSTOM)
            {
                const row = definition.schedule[k];
                r = row.d / mm / 2;
                h = row.h / mm;
                phi = row.cellTwist / radian;
                cx = row.x / mm;
                cy = row.y / mm;
            }
            else
            {
                const fraction = ring / count;
                if (definition.profile != KProfile.CONSTANT)
                {
                    const exponent = definition.profile == KProfile.POWER ? definition.exponent : 1;
                    r = baseR + (definition.topD / mm / 2 - baseR) * fraction ^ exponent;
                }
                cx = definition.offsetX / mm * fraction;
                cy = definition.offsetY / mm * fraction;
            }
            if (phi <= 0 || phi >= PI - 1e-5)
                throw regenError("Each cell twist must be positive and smaller than 180 degrees.", ["twist", "schedule"]);
            h *= 1 - definition.compression;
            if (h < 4 * max(panelT, plateT))
                throw regenError("Compressed cell height must exceed four wall thicknesses.", ["compression", "cellHeight", "schedule"]);
            const previous = centers[k];
            if (norm(vector(cx - previous[0], cy - previous[1], 0)) > 0.5 * min(r, radii[k]))
                throw regenError("Center offset per cell exceeds half the smaller ring radius. Add cells or reduce the offset.", ["offsetX", "offsetY", "schedule"]);
            z += h;
            angle += sg * phi;
            centers = append(centers, vector(cx, cy, z));
            radii = append(radii, r);
        }
        for (var j = 0; j < n; j += 1)
        {
            const a = angle + alpha * j;
            vertices = append(vertices, centers[ring] + radii[ring] * vector(cos(a * radian), sin(a * radian), 0));
        }
    }

    // Preserve the original two-triangle construction. Mirror the diagonal as
    // well as the twist for a handed cell; shared ring vertices remain identical.
    var faces = [];
    for (var k = 0; k < count; k += 1)
    {
        const inside = (centers[k] + centers[k + 1]) / 2;
        for (var i = 0; i < n; i += 1)
        {
            const a = (definition.seam + signs[k] * i + 2 * n) % n;
            const b = (definition.seam + signs[k] * (i + 1) + 2 * n) % n;
            const idsL = [k * n + a, k * n + b, (k + 1) * n + a];
            const idsU = [(k + 1) * n + a, (k + 1) * n + b, k * n + b];
            faces = append(faces, kFace(idsL, vertices, panelT, inside, k, 2 * i, false));
            faces = append(faces, kFace(idsU, vertices, panelT, inside, k, 2 * i + 1, false));
        }
    }
    if (definition.caps == KCaps.BOTTOM || definition.caps == KCaps.BOTH)
        faces = append(faces, kCap(vertices, n, 0, plateT, centers[0] + vector(0, 0, 1)));
    if (definition.caps == KCaps.TOP || definition.caps == KCaps.BOTH)
        faces = append(faces, kCap(vertices, n, count, plateT, centers[count] - vector(0, 0, 1)));

    // Build adjacency once using vertex identities, rather than comparing every
    // face pair. A dual spanning tree seeds BOTH output modes; compatible
    // inter-cell cycle edges are restored after exact development.
    var edgeTable = {};
    var creases = [];
    var gaps = [];
    for (var f = 0; f < size(faces); f += 1)
    {
        const face = faces[f];
        gaps = append(gaps, makeArray(size(face.pts), 0));
        for (var e = 0; e < size(face.ids); e += 1)
        {
            const v0 = face.ids[e];
            const v1 = face.ids[(e + 1) % size(face.ids)];
            const key = "v" ~ min(v0, v1) ~ "_" ~ max(v0, v1);
            if (edgeTable[key] == undefined)
                edgeTable[key] = { "a" : f, "ia" : e };
            else
            {
                var cr = edgeTable[key];
                cr.b = f;
                cr.ib = e;
                const other = faces[cr.a];
                var keep = false;
                if (face.cap || other.cap)
                    keep = face.cap ? e == 0 : cr.ia == 0;
                else if (face.cell == other.cell)
                    keep = abs(face.order - other.order) == 1;
                else
                {
                    // One bridge between cells, on the physical edge following
                    // the seam vertex counterclockwise, regardless of handedness.
                    const q0 = v0 % n;
                    const q1 = v1 % n;
                    const s0 = definition.seam;
                    const s1 = (s0 + 1) % n;
                    keep = (q0 == s0 && q1 == s1) || (q0 == s1 && q1 == s0);
                }
                cr.keep = keep;
                const uA = kEdgeInward(other.pts, cr.ia, other.c);
                const uB = kEdgeInward(face.pts, e, face.c);
                const ridge = dot(other.n, uB) + dot(face.n, uA) > 1e-8;
                var gA = halfGap;
                var gB = halfGap;
                // At convex creases the inward-thickened panels converge.
                // Reserve their plane-intersection setback plus clearance.
                if (ridge)
                {
                    const shift = kOffset(other.n, face.n, other.t, face.t);
                    gA = max(gA, dot(shift, uA) + clearance / 2);
                    gB = max(gB, dot(shift, uB) + clearance / 2);
                }
                gaps[cr.a][cr.ia] = gA;
                gaps[f][e] = gB;
                cr.outer = ridge != definition.invertHinges;
                creases = append(creases, cr);
            }
        }
    }
    // Edge-only offsets miss contacts between a thick end plate and a side
    // triangle meeting it at just one vertex. Clear the complete plate slab.
    if (definition.caps != KCaps.NONE)
    {
        for (var i = 0; i < size(faces); i += 1)
        {
            if (faces[i].cap)
                continue;
            if (faces[i].cell == 0 && (definition.caps == KCaps.BOTTOM || definition.caps == KCaps.BOTH))
                gaps[i] = kClearPlate(faces[i], gaps[i], plateT + clearance / 2, true);
            if (faces[i].cell == count - 1 && (definition.caps == KCaps.TOP || definition.caps == KCaps.BOTH))
                gaps[i] = kClearPlate(faces[i], gaps[i], z - plateT - clearance / 2, false);
        }
    }
    var links = [];
    for (var cr in creases)
        if (cr.keep)
            links = append(links, cr);
    if (size(links) != size(faces) - 1)
        throw regenError("Internal cut graph is not a spanning tree.");

    // Restore additional inter-cell hinges only when the exact development
    // closes those edges. Constant untapered rows normally close every ring
    // edge; tapered or asymmetric rows may retain fewer bridges.
    const flatFaces = kUnfold(faces, links);
    for (var cr in creases)
    {
        if (cr.keep || faces[cr.a].cap || faces[cr.b].cap || faces[cr.a].cell == faces[cr.b].cell)
            continue;
        if (kFlatEdgeCloses(flatFaces[cr.a], cr.ia, flatFaces[cr.b]))
            links = append(links, cr);
    }
    for (var k = 0; k < size(links); k += 1)
        links[k].manufacturingId = k + 1;
    if ((definition.tpuEnabled || makeModifiers) && definition.limitCreases)
        for (var selected in definition.creaseIndices)
            if (selected.manufacturingCreaseIndex > size(links))
                throw regenError("A selected crease ID exceeds the retained crease count.", ["creaseIndices"]);
    if (modular)
    {
        var retained = [];
        for (var cr in links)
            if (kModuleOf(faces[cr.a], definition) == kModuleOf(faces[cr.b], definition))
                retained = append(retained, cr);
        links = retained;
    }
    var printFrames = flatFaces;
    if (modular && definition.moduleLayout == KModuleLayout.SPACED)
        printFrames = kSpaceModules(printFrames, definition);
    const rowFrames = printFrames;
    printFrames = kPlaceNet(printFrames, definition.netAngle / radian);
    for (var i = 0; i < size(faces); i += 1)
    {
        faces[i].netPts = rowFrames[i].pts;
        printFrames[i].netPts = rowFrames[i].pts;
    }
    if (definition.mode == KMode.NET)
    {
        faces = printFrames;
        for (var a = 0; a < size(faces); a += 1)
            for (var b = a + 1; b < size(faces); b += 1)
                if (kOverlap2d(faces[a].pts, faces[b].pts))
                    throw regenError("The exact cut net overlaps between faces " ~ (a + 1) ~ " and " ~ (b + 1) ~
                                     ". Change seam, twist or profile; alternatively export cells separately.", ["seam", "twist", "profile"]);
    }

    // Validate the complete inset polygon against EVERY original half-plane.
    // This detects inverted/empty insets, which the original script did not.
    var eyeletPlans = makeArray(size(faces), []);
    for (var cut in creases)
        if (kNeedsEyelets(cut, faces, definition))
        {
            const peerA = { "face" : faces[cut.b], "edge" : cut.ib, "gaps" : gaps[cut.b] };
            const rowA = kEyeletPair(faces[cut.a], cut.ia, gaps[cut.a], peerA, true, definition);
            const rowB = kEyeletPair(faces[cut.b], cut.ib, gaps[cut.b],
                { "face" : faces[cut.a], "edge" : cut.ia, "gaps" : gaps[cut.a] }, false,
                mergeMaps(definition, { "eyeletSpacingMode" : KEyeletSpacing.MANUAL, "connectionHolePitch" : rowA.pitch * mm }));
            eyeletPlans[cut.a] = append(eyeletPlans[cut.a], { "edge" : cut.ia, "layout" : rowA });
            eyeletPlans[cut.b] = append(eyeletPlans[cut.b], { "edge" : cut.ib, "layout" : rowB });
        }
    var panelBounds = [];
    var panelQueries = [];
    var panelHoleKeepouts = [];
    for (var i = 0; i < size(faces); i += 1)
    {
        faces[i].holeBelow = definition.connectionSide == KConnectionSide.EXTERIOR && size(eyeletPlans[i]) > 0 && !definition.projectEyeletTabs ? definition.eyeletCollarHeight / mm : 0;
        const f = faces[i];
        const shape = kInset(f.pts, gaps[i], f.c);
        const panelId = id + ("panel" ~ i);
        var bounds = kBounds(f.pts, (f.t + max(definition.ribs ? definition.ribH / mm : 0, size(eyeletPlans[i]) > 0 ? definition.eyeletCollarHeight / mm : 0)) * f.n);
        bounds = kMergeBounds(bounds, kBounds(f.pts, -f.holeBelow * f.n));
        kExtrudePoly(context, panelId + "base", shape, f.n, f.t);
        if (definition.roundPanels)
        {
            var edges = [];
            for (var edge in evaluateQuery(context, qCreatedBy(panelId + "base" + "ext", EntityType.EDGE)))
            {
                const tangent = evEdgeTangentLine(context, { "edge" : edge, "parameter" : 0.5 });
                if (abs(dot(tangent.direction, f.n)) > 0.999999)
                    edges = append(edges, edge);
            }
            opFillet(context, panelId + "corners", { "entities" : qUnion(edges), "radius" : cornerR * mm });
        }
        var pieces = [qCreatedBy(panelId + "base" + "ext", EntityType.BODY)];
        if (definition.ribs && !f.cap)
        {
            const ribShape = kInset(shape, makeArray(size(shape), definition.ribInset / mm), kCentroid(shape));
            var ribPts = [];
            for (var p in ribShape)
                ribPts = append(ribPts, p + (f.t - 0.1) * f.n);
            kExtrudePoly(context, panelId + "rib", ribPts, f.n, definition.ribH / mm + 0.1);
            pieces = append(pieces, qCreatedBy(panelId + "rib" + "ext", EntityType.BODY));
        }
        // Optional tabs attach only to open end edges, one tab per end.
        if (definition.caps == KCaps.NONE && definition.tabs)
        {
            for (var e = 0; e < size(f.ids); e += 1)
            {
                const v0 = f.ids[e];
                const v1 = f.ids[(e + 1) % size(f.ids)];
                const bottomEdge = v0 < n && v1 < n;
                const topEdge = v0 >= count * n && v1 >= count * n;
                const q0 = v0 % n;
                const q1 = v1 % n;
                if ((bottomEdge || topEdge) &&
                    ((q0 == definition.seam && q1 == (definition.seam + 1) % n) ||
                     (q1 == definition.seam && q0 == (definition.seam + 1) % n)))
                {
                    bounds = kMergeBounds(bounds, kTab(context, panelId + "tab", f, e, definition, ligament, overlap));
                    pieces = append(pieces, qCreatedBy(panelId + "tab" + "ext", EntityType.BODY));
                }
            }
        }
        var eyeletIndex = 0;
        var eyeletHoles = [];
        for (var plan in eyeletPlans[i])
        {
            const eyeletId = panelId + ("eyelets" ~ eyeletIndex);
            const holes = kEyelets(context, eyeletId, f, plan.edge, gaps[i], plan.layout, definition);
            eyeletHoles = concatenateArrays([eyeletHoles, holes]);
            pieces = append(pieces, qBodyType(qCreatedBy(eyeletId, EntityType.BODY), BodyType.SOLID));
            for (var h in holes)
                bounds = kMergeBounds(bounds, kBounds([h.center - vector(1, 1, 1) * definition.seamEyeletW / mm,
                    h.center + vector(1, 1, 1) * definition.seamEyeletW / mm], (f.t + definition.eyeletCollarHeight / mm) * f.n));
            eyeletIndex += 1;
        }
        for (var h = 0; h < size(eyeletHoles); h += 1)
            for (var j = h + 1; j < size(eyeletHoles); j += 1)
                if (norm(eyeletHoles[h].center - eyeletHoles[j].center) < definition.seamEyeletW / mm + definition.eyeletGap / mm - 1e-6)
                    throw regenError("Eyelet rows on this panel collide. Reduce count/collar size, change inset, or use a different connection placement.", ["seamEyeletCount", "seamEyeletW", "seamEyeletDepth"]);
        if (size(pieces) > 1)
            opBoolean(context, panelId + "merge", { "tools" : qUnion(pieces), "operationType" : BooleanOperationType.UNION });
        const panel = qBodyType(qUnion(pieces), BodyType.SOLID);
        var cuts = [];
        for (var hole in eyeletHoles)
            cuts = append(cuts, { "center" : hole.center, "radius" : definition.seamEyeletHoleD / mm / 2 });
        const r = f.cap ? holeR : ventR;
        if (r > 0)
        {
            const center = kCentroid(shape);
            for (var e = 0; e < size(shape); e += 1)
                if (dot(center - shape[e], kEdgeInward(shape, e, center)) < r + ligament + cornerR)
                    throw regenError("Hole leaves insufficient edge ligament on face " ~ (i + 1) ~ ". Reduce its diameter.", ["ventD", "holeD", "ligament"]);
            cuts = append(cuts, { "center" : center, "radius" : r });
        }
        kBatchCut(context, panelId + "holes", panel, f, cuts, f.t + max(definition.eyeletCollarHeight / mm, definition.ribs ? definition.ribH / mm : 0));
        panelBounds = append(panelBounds, bounds);
        if (size(evaluateQuery(context, panel)) != 1)
            throw regenError("Panel reinforcement or attachment did not form one solid. Reduce accessory dimensions.");
        var keepouts = [];
        for (var hole in eyeletHoles)
            keepouts = append(keepouts, { "center" : hole.keepoutCenter, "radius" : hole.keepoutRadius });
        if (r > 0)
            keepouts = append(keepouts, { "center" : kCentroid(shape), "radius" : r });
        panelHoleKeepouts = append(panelHoleKeepouts, keepouts);
        panelQueries = append(panelQueries, panel);
    }
    var closureParts = [];
    var closureBodies = [];
    var closureBounds = [];
    if (definition.seamConnection == KSeamConnection.DOVETAIL)
    {
        for (var cut in creases)
            if (!faces[cut.a].cap && !faces[cut.b].cap && faces[cut.a].cell == faces[cut.b].cell &&
                abs(faces[cut.a].order - faces[cut.b].order) == 2 * n - 1)
                closureParts = concatenateArrays([closureParts,
                    kDovetailPair(context, id + ("closure" ~ faces[cut.a].cell), cut, faces, gaps, panelQueries, panelHoleKeepouts, definition)]);
    }
    if (modular && (definition.sectionConnection == KSectionConnection.KEYED_SPLICE || definition.sectionConnection == KSectionConnection.DOVETAIL))
    {
        const jointDefinition = kModuleJointDefinition(definition);
        for (var cut in creases)
            if (kIsModuleSplice(cut, faces, definition))
                closureParts = concatenateArrays([closureParts,
                    kDovetailPair(context, id + ("moduleSplice" ~ min(faces[cut.a].cell, faces[cut.b].cell)), cut, faces, gaps, panelQueries, panelHoleKeepouts, jointDefinition)]);
    }
    var assemblyPins = [];
    for (var cut in creases)
    {
        if (faces[cut.a].cap || faces[cut.b].cap)
            continue;
        const isSeam = faces[cut.a].cell == faces[cut.b].cell && abs(faces[cut.a].order - faces[cut.b].order) == 2 * n - 1;
        const isModule = modular && kIsModuleSplice(cut, faces, definition);
        var kind = definition.seamConnection;
        if (isModule)
            kind = definition.sectionConnection == KSectionConnection.SNAP ? KSeamConnection.SNAP :
                (definition.sectionConnection == KSectionConnection.PIN_SOCKET ? KSeamConnection.PIN : KSeamConnection.FINGER);
        if (isSeam && kind != KSeamConnection.OPEN && kind != KSeamConnection.LACING && kind != KSeamConnection.DOVETAIL ||
            isModule && (definition.sectionConnection == KSectionConnection.TAB_SLOT || definition.sectionConnection == KSectionConnection.PIN_SOCKET || definition.sectionConnection == KSectionConnection.SNAP))
        {
            const settings = isModule ? mergeMaps(definition, { "endFingers" : 3 }) : definition;
            const pair = kMechanicalPair(context, id + ("connection" ~ cut.a ~ "_" ~ cut.b), cut, faces, gaps, panelQueries, kind, settings);
            closureParts = concatenateArrays([closureParts, pair.parts]);
            assemblyPins = concatenateArrays([assemblyPins, pair.pins]);
        }
    }
    for (var i = 0; i < size(closureParts); i += 1)
    {
        const part = closureParts[i];
        const bounds = kBodyBounds(context, part.body);
        closureBounds = append(closureBounds, bounds);
        for (var j = 0; j < size(panelQueries); j += 1)
            if (j != part.owner && kBoundsOverlap(bounds, panelBounds[j]) && kHasVolumeContact(context, part.body, panelQueries[j]))
                throw regenError("A joint support hits another panel. Reduce joint size, change placement or increase tube dimensions.");
        for (var j = 0; j < i; j += 1)
            if (kBoundsOverlap(bounds, closureBounds[j]) && kHasVolumeContact(context, part.body, closureParts[j].body))
                throw regenError("Dovetail segments or support arms interfere.");
    }
    for (var i = 0; i < size(closureParts); i += 1)
    {
        const part = closureParts[i];
        closureBodies = append(closureBodies, part.body);
    }
    // Exact solid contact checks at this DESIGN STATE, not a motion sweep.
    const panels = qUnion(panelQueries);
    for (var i = 0; i < size(panelQueries) - 1; i += 1)
    {
        var later = [];
        for (var j = i + 1; j < size(panelQueries); j += 1)
            if (kBoundsOverlap(panelBounds[i], panelBounds[j]))
                later = append(later, panelQueries[j]);
        if (size(later) > 0 && size(evCollision(context, { "tools" : panelQueries[i], "targets" : qUnion(later) })) > 0)
            throw regenError("Panels or accessories contact outside a hinge. Increase clearance, reduce compression or simplify the profile.",
                             ["gap", "compression", "profile"]);
    }

    var hingeQueries = [];
    var tpuQueries = [];
    var hingeFlexible = [];
    var hingeBounds = [];
    var hingeOwners = [];
    var hingeCreaseIds = [];
    var modifierSpecs = [];
    var guideData = [];
    for (var k = 0; k < size(links); k += 1)
    {
        const cr = links[k];
        const fA = faces[cr.a];
        const fB = faces[cr.b];
        const P0 = fA.pts[cr.ia];
        const P1 = fA.pts[(cr.ia + 1) % size(fA.pts)];
        const ev = normalize(P1 - P0);
        const uA = kEdgeInward(fA.pts, cr.ia, fA.c);
        const uB = kEdgeInward(fB.pts, cr.ib, fB.c);
        const gA = gaps[cr.a][cr.ia];
        const gB = gaps[cr.b][cr.ib];
        const mountain = cr.outer != definition.invertHinges;
        const flexible = definition.tpuEnabled && kSelectCrease(cr, faces, mountain, definition.tpuSelection, definition);
        const webThickness = hingeT;
        if (webThickness < definition.minHinge / mm || webThickness > 0.8 * min(fA.t, fB.t))
            throw regenError("Selected web thickness violates printable minimum or adjoining wall thickness.", ["hingeT"]);
        var interval = [definition.relief / mm + cornerR, norm(P1 - P0) - definition.relief / mm - cornerR];
        interval = kClipAttachment(interval, fA, cr.ia, gaps[cr.a], P0, ev, uA, gA, overlap, cornerR);
        interval = kClipAttachment(interval, fB, cr.ib, gaps[cr.b], P0, ev, uB, gB, overlap, cornerR);
        if (interval[1] - interval[0] < max(1, 3 * webThickness))
            throw regenError("A crease has insufficient hinge attachment length. Increase cell size or reduce gaps, overlap or end relief.", ["hingeWidth", "overlap", "relief"]);
        var stations = [];
        if (flexible)
        {
            const headRadius = definition.anchorHeadD / mm / 2 * (definition.anchorProfile == KAnchorProfile.BEAM_KEY ? sqrt(2) : 1);
            const room = headRadius + definition.anchorLigament / mm + cornerR;
            var anchorInterval = interval;
            anchorInterval = kClipAnchor(anchorInterval, fA, gaps[cr.a], P0, ev, (gA + definition.anchorEngagement / mm) * uA, room);
            anchorInterval = kClipAnchor(anchorInterval, fB, gaps[cr.b], P0, ev, (gB + definition.anchorEngagement / mm) * uB, room);
            const available = anchorInterval[1] - anchorInterval[0];
            if (available <= 0 || (definition.anchorCount > 1 && available / definition.anchorCount < definition.anchorMinPitch / mm))
                throw regenError("Captive anchors do not fit this crease with the requested spacing and ligament. Reduce anchor count or increase cell size.", ["anchorCount", "anchorMinPitch", "anchorHeadD"]);
            for (var a = 0; a < definition.anchorCount; a += 1)
                stations = append(stations, anchorInterval[0] + available * (a + 0.5) / definition.anchorCount);
        }
        {
            const Pw = P0 + interval[0] * ev;
            var poly = [];
            if (cr.outer)
            {
                const pA = Pw + (gA + overlap) * uA;
                const pB = Pw + (gB + overlap) * uB;
                const middle = Pw + kOffset(fA.n, fB.n, webThickness, webThickness);
                poly = [pA, Pw, pB, pB + webThickness * fB.n, middle, pA + webThickness * fA.n];
            }
            else if (definition.mode == KMode.NET)
            {
                // A sloped inner web joins unequal plate/panel thicknesses in a net.
                const pA = Pw + (gA + overlap) * uA + fA.t * fA.n;
                const pB = Pw + (gB + overlap) * uB + fB.t * fB.n;
                const middle = Pw + (fA.t + fB.t) / 2 * fA.n;
                poly = [pA, middle, pB, pB - webThickness * fB.n, middle - webThickness * fA.n, pA - webThickness * fA.n];
            }
            else
            {
                const Pi = Pw + kOffset(fA.n, fB.n, fA.t, fB.t);
                const wA = gA + overlap - dot(Pi - Pw, uA);
                const wB = gB + overlap - dot(Pi - Pw, uB);
                const pA = Pi + wA * uA;
                const pB = Pi + wB * uB;
                const middle = Pw + kOffset(fA.n, fB.n, fA.t - webThickness, fB.t - webThickness);
                poly = [pA, Pi, pB, pB - webThickness * fB.n, middle, pA - webThickness * fA.n];
            }
            const hingeId = id + ("hinge" ~ k);
            kExtrudePoly(context, hingeId + "web", poly, ev, interval[1] - interval[0]);
            var webPieces = [qCreatedBy(hingeId + "web" + "ext", EntityType.BODY)];
            if (flexible)
                for (var a = 0; a < size(stations); a += 1)
                {
                    const base = P0 + stations[a] * ev;
                    const anchorId = hingeId + ("anchors" ~ a);
                    kAnchor(context, anchorId + "A", fA, panelHoleKeepouts[cr.a], base, ev, uA, gA, cr.outer, webThickness, panelQueries[cr.a], definition);
                    kAnchor(context, anchorId + "B", fB, panelHoleKeepouts[cr.b], base, ev, uB, gB, cr.outer, webThickness, panelQueries[cr.b], definition);
                    webPieces = append(webPieces, qBodyType(qCreatedBy(anchorId, EntityType.BODY), BodyType.SOLID));
                }
            const web = kJoinBodies(context, hingeId + "anchorUnion", webPieces);
            const bounds = flexible ? kBodyBounds(context, web) : kBounds(poly, (interval[1] - interval[0]) * ev);
            if (size(evaluateQuery(context, web)) != 1)
                throw regenError("A hinge web is disconnected.");
            var forbidden = [];
            for (var j = 0; j < size(panelQueries); j += 1)
                if (j != cr.a && j != cr.b && kBoundsOverlap(bounds, panelBounds[j]))
                    forbidden = append(forbidden, panelQueries[j]);
            for (var h = 0; h < size(hingeQueries); h += 1)
                if (kBoundsOverlap(bounds, hingeBounds[h]))
                    forbidden = append(forbidden, hingeQueries[h]);
            for (var h = 0; h < size(closureBodies); h += 1)
                if (kBoundsOverlap(bounds, closureBounds[h]))
                    forbidden = append(forbidden, closureBodies[h]);
            if (size(forbidden) > 0 && size(evCollision(context, { "tools" : web, "targets" : qUnion(forbidden) })) > 0)
                throw regenError("A hinge contacts another panel, hinge or joint. Increase relief or change connector placement.", ["relief", "compression"]);
            if (!kHasVolumeContact(context, web, panelQueries[cr.a]) || !kHasVolumeContact(context, web, panelQueries[cr.b]))
                throw regenError("A hinge does not overlap both intended panels.", ["overlap"]);
            hingeQueries = append(hingeQueries, web);
            hingeFlexible = append(hingeFlexible, flexible);
            if (flexible)
            {
                tpuQueries = append(tpuQueries, web);
                kNameBodies(context, web, "TPU__crease_" ~ cr.manufacturingId, kRoleColor(definition, "tpu"), definition);
            }
            hingeBounds = append(hingeBounds, bounds);
            hingeOwners = append(hingeOwners, kModuleOf(fA, definition));
            hingeCreaseIds = append(hingeCreaseIds, cr.manufacturingId);
        }
        if (makeModifiers && kSelectCrease(cr, faces, mountain, definition.modifierSelection, definition))
        {
            const from = (definition.modifierCoverage == KModifierCoverage.FULL ? 0 : interval[0]) + definition.modifierStartMargin / mm;
            const to = (definition.modifierCoverage == KModifierCoverage.FULL ? norm(P1 - P0) : interval[1]) - definition.modifierEndMargin / mm;
            if (to - from < 0.5)
                throw regenError("Modifier margins leave less than 0.5 mm of coverage.", ["modifierStartMargin", "modifierEndMargin"]);
            const spec = { "crease" : cr, "start" : P0 + from * ev, "ev" : ev, "length" : to - from,
                "faceA" : fA, "faceB" : fB, "gapsA" : gaps[cr.a], "gapsB" : gaps[cr.b],
                "uA" : uA, "uB" : uB, "gA" : gA, "gB" : gB, "outer" : cr.outer };
            modifierSpecs = append(modifierSpecs, spec);
        }
        guideData = append(guideData, { "a" : P0, "b" : P1, "mountain" : mountain });
    }
    for (var i = 0; i < size(modifierSpecs); i += 1)
    {
        const spec = modifierSpecs[i];
        var unrelated = [];
        for (var h = 0; h < size(panelQueries); h += 1)
            if (h != spec.crease.a && h != spec.crease.b)
                unrelated = append(unrelated, { "body" : panelQueries[h], "bounds" : panelBounds[h] });
        for (var h = 0; h < size(hingeQueries); h += 1)
            if (hingeCreaseIds[h] != spec.crease.manufacturingId)
                unrelated = append(unrelated, { "body" : hingeQueries[h], "bounds" : hingeBounds[h] });
        for (var h = 0; h < size(closureBodies); h += 1)
            unrelated = append(unrelated, { "body" : closureBodies[h], "bounds" : closureBounds[h] });
        kModifier(context, id + ("modifier" ~ i), spec, panelQueries[spec.crease.a], panelQueries[spec.crease.b], unrelated, definition);
    }
    // Keep the joint bodies distinct during all crease-interference checks;
    // otherwise fusing a receiver into an owner could hide a blocked hinge.
    var changedOwners = makeArray(size(faces), false);
    for (var i = 0; i < size(closureParts); i += 1)
        {
            const part = closureParts[i];
            changedOwners[part.owner] = true;
            panelQueries[part.owner] = kJoinBodies(context, id + ("closureOwner" ~ i), [panelQueries[part.owner], part.body]);
            if (size(evaluateQuery(context, panelQueries[part.owner])) != 1)
                throw regenError("A loop-closure half is disconnected from its owning panel.");
        }
    for (var i = 0; i < size(faces); i += 1)
        if (changedOwners[i] && size(panelHoleKeepouts[i]) > 0)
        {
            kBatchCut(context, id + ("preservePanelHoles" ~ i), panelQueries[i], faces[i], panelHoleKeepouts[i],
                faces[i].t + max(definition.ribs ? definition.ribH / mm : 0, definition.eyeletCollarHeight / mm));
            if (size(evaluateQuery(context, panelQueries[i])) != 1)
                throw regenError("A connection conflicts with a panel hole. Change connection position or reduce hole size.", ["endPosition", "ventD", "holeD"]);
        }
    if (definition.tpuEnabled)
    {
        if (size(tpuQueries) == 0)
            throw regenError("No retained creases match the TPU selection.", ["tpuSelection", "creaseIndices"]);
        kSubtract(context, id + "reserveTPU", qUnion(panelQueries), qUnion(tpuQueries), true);
        for (var panel in panelQueries)
            if (size(evaluateQuery(context, panel)) != 1)
                throw regenError("A captive pocket splits or erases its rigid panel. Reduce anchor size or increase panel/ligament dimensions.", ["anchorHeadD", "anchorLigament"]);
        for (var i = 0; i < size(tpuQueries); i += 1)
            if (kHasVolumeContact(context, tpuQueries[i], qUnion(panelQueries)))
                throw regenError("Rigid and TPU volumes overlap after reservation.");
    }
    var rigidHinges = [];
    for (var i = 0; i < size(hingeQueries); i += 1)
        if (!hingeFlexible[i])
            rigidHinges = append(rigidHinges, hingeQueries[i]);
    var printed = [];
    for (var body in tpuQueries)
        printed = append(printed, body);
    for (var pin in assemblyPins)
        printed = append(printed, pin.body);
    if (modular)
    {
        for (var cell = 0; cell < count; cell += 1)
        {
            var parts = [];
            for (var i = 0; i < size(faces); i += 1)
                if (kModuleOf(faces[i], definition) == cell)
                    parts = append(parts, panelQueries[i]);
            for (var i = 0; i < size(hingeQueries); i += 1)
                if (hingeOwners[i] == cell && !hingeFlexible[i])
                    parts = append(parts, hingeQueries[i]);
            const module = kJoinBodies(context, id + ("module" ~ cell), parts);
            if (!definition.tpuEnabled && size(evaluateQuery(context, module)) != 1)
                throw regenError("An independent module is not one connected solid.");
            if (definition.tpuEnabled)
            {
                var localTPU = [];
                for (var h = 0; h < size(hingeQueries); h += 1)
                    if (hingeFlexible[h] && hingeOwners[h] == cell)
                        localTPU = append(localTPU, hingeQueries[h]);
                kValidateMaterialAssembly(context, module, qUnion(localTPU));
            }
            kNameBodies(context, module, (definition.tpuEnabled ? "RIGID__module_" : "SINGLE_MATERIAL__module_") ~ (cell + 1), kRoleColor(definition, "solid"), definition);
            printed = append(printed, module);
        }
    }
    else
    {
        const result = kJoinBodies(context, id + "union", [panels, qUnion(rigidHinges)]);
        if (!definition.tpuEnabled && size(evaluateQuery(context, result)) != 1)
            throw regenError("The result is disconnected. No printable part was accepted.");
        if (definition.tpuEnabled)
            kValidateMaterialAssembly(context, result, qUnion(tpuQueries));
        kNameBodies(context, result, definition.tpuEnabled ? "RIGID__panels_and_integral_webs" : (definition.mode == KMode.NET ? "Kresling printable cut net" : "Kresling folded design state"), kRoleColor(definition, "solid"), definition);
        printed = append(printed, result);
    }
    var guideLevel = max(panelT, plateT) + (definition.ribs ? definition.ribH / mm : 0) + 0.5;
    if (definition.mode == KMode.NET)
    {
        var pinBodies = [];
        for (var pin in assemblyPins)
            pinBodies = append(pinBodies, pin.body);
        const solids = qSubtraction(qBodyType(qCreatedBy(id, EntityType.BODY), BodyType.SOLID), qUnion(pinBodies));
        const bedBodies = qSubtraction(qUnion(printed), qUnion(pinBodies));
        const pose = kPrintPose(context, id + "netPrintPose", solids, bedBodies, definition);
        guideLevel = pose.top + 0.5;
        for (var i = 0; i < size(faces); i += 1)
        {
            const origin = faces[i].pts[0];
            const normalPoint = pose.transform * ((origin + faces[i].n) * mm) / mm;
            faces[i].pts = kTransformPoints(faces[i].pts, pose.transform);
            faces[i].n = normalize(normalPoint - faces[i].pts[0]);
            faces[i].c = kCentroid(faces[i].pts);
        }
        for (var i = 0; i < size(guideData); i += 1)
        {
            guideData[i].a = pose.transform * (guideData[i].a * mm) / mm;
            guideData[i].b = pose.transform * (guideData[i].b * mm) / mm;
        }
        if (size(assemblyPins) > 0)
            kPlacePins(context, id + "printPins", assemblyPins, solids, definition);
    }
    for (var pin in assemblyPins)
        if (kHasVolumeContact(context, pin.body, qUnion([qUnion(panelQueries), qUnion(hingeQueries), qUnion(closureBodies)])))
            throw regenError("An assembly pin hits the structure. Increase clearance or reduce pin size/change placement.", ["endPinD", "endClearance"]);
    if (makeModifiers)
    {
        if (size(modifierSpecs) == 0)
            throw regenError("No retained creases match the modifier selection.", ["modifierSelection", "creaseIndices"]);
        if (definition.modifierOnly)
            opDeleteBodies(context, id + "modifierExportOnly", { "entities" : qUnion(printed) });
    }
    if (definition.showDatums)
        kDatums(context, id + "references", faces, creases, centers, panelQueries, definition);
    if (definition.mode == KMode.NET && definition.guides)
        kGuides(context, id + "guides", guideData, guideLevel);
    if (definition.compression > 0)
        reportFeatureWarning(context, id, "Compression changes panel dimensions. Regenerate the matching net; this is not a rigid-folding simulation.");
}
);

// ---------------------------------------------------------------------------
// Role colors: user-selectable presets or custom RGB (0 to 255).
// ---------------------------------------------------------------------------
function kPresetColor(preset is KColorPreset, r is number, g is number, b is number) returns Color
{
    if (preset == KColorPreset.BLUE)
    {
        return color(0.3, 0.55, 0.85);
    }
    if (preset == KColorPreset.GREEN)
    {
        return color(0.15, 0.65, 0.4);
    }
    if (preset == KColorPreset.ORANGE)
    {
        return color(0.95, 0.55, 0.1);
    }
    if (preset == KColorPreset.RED)
    {
        return color(0.85, 0.15, 0.15);
    }
    if (preset == KColorPreset.YELLOW)
    {
        return color(0.95, 0.85, 0.2);
    }
    if (preset == KColorPreset.PURPLE)
    {
        return color(0.55, 0.3, 0.75);
    }
    if (preset == KColorPreset.WHITE)
    {
        return color(0.95, 0.95, 0.95);
    }
    if (preset == KColorPreset.GRAY)
    {
        return color(0.5, 0.5, 0.5);
    }
    if (preset == KColorPreset.BLACK)
    {
        return color(0.1, 0.1, 0.1);
    }
    return color(r / 255, g / 255, b / 255);
}

function kRoleColor(d is map, role is string) returns Color
{
    if (role == "tpu")
        return kPresetColor(d.tpuColorPreset, d.tpuColorR, d.tpuColorG, d.tpuColorB);
    if (role == "modifier")
    {
        return kPresetColor(d.modifierColorPreset, d.modifierColorR, d.modifierColorG, d.modifierColorB);
    }
    return kPresetColor(d.solidColorPreset, d.solidColorR, d.solidColorG, d.solidColorB);
}

// ---------------------------------------------------------------------------
// Geometry helpers. These retain and validate the original inset/extrude model.
// ---------------------------------------------------------------------------
function kCentroid(pts is array) returns Vector
{
    var s = vector(0, 0, 0);
    for (var p in pts)
        s += p;
    return s / size(pts);
}

function kEdgeInward(pts is array, e is number, c is Vector) returns Vector
{
    const p = pts[e];
    const v = pts[(e + 1) % size(pts)] - p;
    if (norm(v) < 1e-6)
        throw regenError("A polygon edge is too short.");
    const unit = normalize(v);
    const w = c - p;
    const u = w - dot(w, unit) * unit;
    if (norm(u) < 1e-6)
        throw regenError("A face is degenerate. Increase height or change twist.");
    return normalize(u);
}

function kFace(ids is array, vertices is array, t is number, interior is Vector,
               cell is number, order is number, cap is boolean) returns map
{
    var pts = [];
    for (var v in ids)
        pts = append(pts, vertices[v]);
    const c = kCentroid(pts);
    const crossV = cross(pts[1] - pts[0], pts[2] - pts[0]);
    if (norm(crossV) < 1e-5)
        throw regenError("A reference face has zero area.");
    var n = normalize(crossV);
    if (dot(n, interior - c) < 0)
        n = -n;
    return { "pts" : pts, "ids" : ids, "n" : n, "c" : c, "t" : t,
             "referencePts" : pts, "referenceN" : n, "referenceC" : c,
             "cell" : cell, "order" : order, "cap" : cap };
}

function kCap(vertices is array, n is number, ring is number, t is number, interior is Vector) returns map
{
    var ids = [];
    for (var i = 0; i < n; i += 1)
        ids = append(ids, ring * n + i);
    return kFace(ids, vertices, t, interior, -1, -1, true);
}

function kOffset(nA is Vector, nB is Vector, dA is number, dB is number) returns Vector
{
    const c = dot(nA, nB);
    const den = 1 - c * c;
    if (den < 1e-8)
    {
        if (c < 0 || abs(dA - dB) > 1e-6)
            throw regenError("Adjacent planes have an ill-conditioned thickness offset. Change twist, height or thickness.");
        return dA * nA;
    }
    return ((dA - c * dB) / den) * nA + ((dB - c * dA) / den) * nB;
}

function kInset(pts is array, gaps is array, c is Vector) returns array
{
    var out = [];
    const m = size(pts);
    for (var i = 0; i < m; i += 1)
    {
        const e0 = (i + m - 1) % m;
        const u0 = kEdgeInward(pts, e0, c);
        const u1 = kEdgeInward(pts, i, c);
        const cs = dot(u0, u1);
        const den = 1 - cs * cs;
        if (den < 1e-9)
            throw regenError("Nearly collinear polygon corners cannot be inset reliably.");
        const p = pts[i] + ((gaps[e0] - cs * gaps[i]) / den) * u0 +
                          ((gaps[i] - cs * gaps[e0]) / den) * u1;
        out = append(out, p);
    }
    for (var p in out)
        for (var e = 0; e < m; e += 1)
            if (dot(p - pts[e], kEdgeInward(pts, e, c)) < gaps[e] - 1e-6)
                throw regenError("Panel inset collapses. Increase cell dimensions or reduce wall thickness and hinge span.");
    for (var i = 0; i < m; i += 1)
        if (norm(out[(i + 1) % m] - out[i]) < 0.2)
            throw regenError("An inset leaves an edge shorter than 0.2 mm. Reduce the inset.");
    if (norm(cross(out[1] - out[0], out[2] - out[0])) < 0.05)
        throw regenError("An inset leaves insufficient panel area.");
    return out;
}

// Uniform extra insets are affine in their setback distance. Solve the
// clearance of every prism vertex, including the panel thickness in Z.
function kClearPlate(face is map, gaps is array, limit is number, bottom is boolean) returns array
{
    const shape = kInset(face.pts, gaps, face.c);
    // Use the linear corner formula without validating the temporary +1 inset.
    var shifted = [];
    const m = size(face.pts);
    for (var i = 0; i < m; i += 1)
    {
        const u0 = kEdgeInward(face.pts, (i + m - 1) % m, face.c);
        const u1 = kEdgeInward(face.pts, i, face.c);
        shifted = append(shifted, (u0 + u1) / (1 + dot(u0, u1)));
    }
    var extra = 0;
    const direction = bottom ? 1 : -1;
    const normalShift = bottom ? min(0, face.t * face.n[2]) : max(0, face.t * face.n[2]);
    for (var i = 0; i < m; i += 1)
    {
        const need = direction * (limit - shape[i][2] - normalShift);
        if (need > 1e-7)
        {
            const slope = direction * shifted[i][2];
            if (slope <= 1e-8)
                throw regenError("End plate clearance cannot be obtained by an inset. Reduce plate thickness or change the cell geometry.");
            extra = max(extra, need / slope);
        }
    }
    for (var i = 0; i < m; i += 1)
        gaps[i] += extra;
    kInset(face.pts, gaps, face.c);
    return gaps;
}

function kFlatEdgeCloses(a is map, edge is number, b is map) returns boolean
{
    for (var ia in [edge, (edge + 1) % size(a.ids)])
    {
        var found = false;
        for (var ib = 0; ib < size(b.ids); ib += 1)
            if (a.ids[ia] == b.ids[ib])
            {
                found = norm(a.pts[ia] - b.pts[ib]) < 1e-6;
                break;
            }
        if (!found)
            return false;
    }
    return true;
}

function kUnfold(faces is array, links is array) returns array
{
    var flat = faces;
    const root = faces[0];
    const origin = root.pts[0];
    const x = normalize(root.pts[1] - origin);
    const y = cross(root.n, x);
    var pts = [];
    for (var p in root.pts)
        pts = append(pts, vector(dot(p - origin, x), dot(p - origin, y), 0));
    flat[0].pts = pts;
    flat[0].c = kCentroid(pts);
    flat[0].n = vector(0, 0, 1);
    var visited = makeArray(size(faces), false);
    visited[0] = true;
    var queue = [0];
    for (var head = 0; head < size(queue); head += 1)
    {
        const a = queue[head];
        for (var link in links)
        {
            if (link.a != a && link.b != a)
                continue;
            const b = link.a == a ? link.b : link.a;
            if (visited[b])
                continue;
            const ea = link.a == a ? link.ia : link.ib;
            const eb = link.a == a ? link.ib : link.ia;
            const original = faces[a];
            const p0 = original.pts[ea];
            const p1 = original.pts[(ea + 1) % size(original.pts)];
            const ew = normalize(p1 - p0);
            const uw = kEdgeInward(faces[b].pts, eb, faces[b].c);
            const q0 = flat[a].pts[ea];
            const q1 = flat[a].pts[(ea + 1) % size(original.pts)];
            const ef = normalize(q1 - q0);
            const uf = -kEdgeInward(flat[a].pts, ea, flat[a].c);
            var next = [];
            for (var p in faces[b].pts)
                next = append(next, q0 + dot(p - p0, ew) * ef + dot(p - p0, uw) * uf);
            flat[b].pts = next;
            flat[b].c = kCentroid(next);
            flat[b].n = vector(0, 0, 1);
            visited[b] = true;
            queue = append(queue, b);
        }
    }
    if (size(queue) != size(faces))
        throw regenError("The unfolding graph is disconnected.");
    return flat;
}

// Strict interior overlap test for convex polygons. Shared boundaries are OK.
function kOverlap2d(a is array, b is array) returns boolean
{
    // Cheap bounding-box rejection before the separating-axis test.
    for (var coordinate in [0, 1])
    {
        var amin = a[0][coordinate];
        var amax = amin;
        var bmin = b[0][coordinate];
        var bmax = bmin;
        for (var p in a)
        {
            amin = min(amin, p[coordinate]);
            amax = max(amax, p[coordinate]);
        }
        for (var p in b)
        {
            bmin = min(bmin, p[coordinate]);
            bmax = max(bmax, p[coordinate]);
        }
        if (min(amax, bmax) - max(amin, bmin) <= 1e-6)
            return false;
    }
    for (var poly in [a, b])
    {
        for (var i = 0; i < size(poly); i += 1)
        {
            const d = poly[(i + 1) % size(poly)] - poly[i];
            const axis = normalize(vector(-d[1], d[0], 0));
            var loA = dot(a[0], axis);
            var hiA = loA;
            var loB = dot(b[0], axis);
            var hiB = loB;
            for (var p in a)
            {
                loA = min(loA, dot(p, axis));
                hiA = max(hiA, dot(p, axis));
            }
            for (var p in b)
            {
                loB = min(loB, dot(p, axis));
                hiB = max(hiB, dot(p, axis));
            }
            if (min(hiA, hiB) - max(loA, loB) <= 1e-6)
                return false;
        }
    }
    return true;
}

function kPlaceNet(faces is array, angle is number) returns array
{
    const c = cos(angle * radian);
    const s = sin(angle * radian);
    var xmin = 1e10;
    var ymin = 1e10;
    for (var i = 0; i < size(faces); i += 1)
    {
        var pts = [];
        for (var p in faces[i].pts)
        {
            const q = vector(c * p[0] - s * p[1], s * p[0] + c * p[1], 0);
            xmin = min(xmin, q[0]);
            ymin = min(ymin, q[1]);
            pts = append(pts, q);
        }
        faces[i].pts = pts;
    }
    for (var i = 0; i < size(faces); i += 1)
    {
        var pts = [];
        for (var p in faces[i].pts)
            pts = append(pts, p - vector(xmin, ymin, 0));
        faces[i].pts = pts;
        faces[i].c = kCentroid(pts);
    }
    return faces;
}

// Keep the full attachment strip clear of neighbouring edge setbacks.
function kClipAttachment(interval is array, face is map, crease is number, gaps is array,
                         P0 is Vector, ev is Vector, u is Vector, gap is number,
                         overlap is number, cornerR is number) returns array
{
    for (var e = 0; e < size(face.pts); e += 1)
    {
        if (e == crease)
            continue;
        const inward = kEdgeInward(face.pts, e, face.c);
        const slope = dot(ev, inward);
        for (var width in [gap, gap + overlap])
        {
            const required = gaps[e] + cornerR + overlap + 0.2 - dot(P0 + width * u - face.pts[e], inward);
            if (abs(slope) < 1e-9)
            {
                if (required > 1e-6)
                    throw regenError("A hinge attachment strip does not fit inside a panel.");
            }
            else if (slope > 0)
                interval[0] = max(interval[0], required / slope);
            else
                interval[1] = min(interval[1], required / slope);
        }
    }
    return interval;
}

function kHasVolumeContact(context is Context, a is Query, b is Query) returns boolean
{
    for (var hit in evCollision(context, { "tools" : a, "targets" : b }))
        if (hit["type"] == ClashType.INTERFERE || hit["type"] == ClashType.TARGET_IN_TOOL || hit["type"] == ClashType.TOOL_IN_TARGET)
            return true;
    return false;
}

function kExtrudePoly(context is Context, id is Id, pts is array, dir is Vector, depth is number)
{
    // Remove collinear vertices (flat webs have these) and check planarity.
    var clean = [];
    for (var i = 0; i < size(pts); i += 1)
    {
        const a = pts[i] - pts[(i + size(pts) - 1) % size(pts)];
        const b = pts[(i + 1) % size(pts)] - pts[i];
        if (norm(a) < 1e-6 || norm(b) < 1e-6)
            throw regenError("A hinge profile contains a zero-length edge. Change hinge settings.");
        if (norm(cross(a, b)) > 1e-8 * norm(a) * norm(b) || dot(a, b) < 0)
            clean = append(clean, pts[i]);
    }
    if (size(clean) < 3 || depth <= 0)
        throw regenError("An extrusion profile is degenerate.");
    const o = clean[0];
    const xd = normalize(clean[1] - o);
    const nrm = normalize(dir);
    const yd = cross(nrm, xd);
    if (abs(dot(nrm, xd)) > 1e-7)
        throw regenError("Extrusion profile is not perpendicular to its direction.");
    const sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(o * millimeter, nrm, xd) });
    for (var i = 0; i < size(clean); i += 1)
    {
        const p = clean[i] - o;
        const q = clean[(i + 1) % size(clean)] - o;
        if (abs(dot(p, nrm)) > 1e-5)
            throw regenError("An extrusion profile is not planar.");
        skLineSegment(sk, "s" ~ i, {
            "start" : vector(dot(p, xd), dot(p, yd)) * millimeter,
            "end" : vector(dot(q, xd), dot(q, yd)) * millimeter
        });
    }
    skSolve(sk);
    const regions = qSketchRegion(id + "sk");
    if (size(evaluateQuery(context, regions)) != 1)
        throw regenError("A profile self-intersects or does not enclose one region. Change thickness, gap or twist.");
    opExtrude(context, id + "ext", {
        "entities" : regions, "direction" : nrm,
        "endBound" : BoundingType.BLIND, "endDepth" : depth * millimeter
    });
    opDeleteBodies(context, id + "del", { "entities" : qCreatedBy(id + "sk", EntityType.BODY) });
}

function kCircleCut(context is Context, id is Id, target is Query, center is Vector, normal is Vector, radius is number, depth is number)
{
    const targets = kSolidSnapshot(context, target);
    const sk = newSketchOnPlane(context, id + "sk", {
        "sketchPlane" : plane((center - 0.1 * normal) * millimeter, normal)
    });
    skCircle(sk, "c", { "center" : vector(0, 0) * millimeter, "radius" : radius * millimeter });
    skSolve(sk);
    opExtrude(context, id + "ext", { "entities" : qSketchRegion(id + "sk"), "direction" : normal,
        "endBound" : BoundingType.BLIND, "endDepth" : (depth + 0.2) * millimeter });
    opDeleteBodies(context, id + "del", { "entities" : qCreatedBy(id + "sk", EntityType.BODY) });
    kSubtract(context, id + "cut", targets, qCreatedBy(id + "ext", EntityType.BODY), false);
}

function kTab(context is Context, id is Id, face is map, e is number, definition is map, ligament is number, overlap is number) returns map
{
    const a = face.pts[e];
    const b = face.pts[(e + 1) % size(face.pts)];
    const mid = (a + b) / 2;
    const x = normalize(b - a);
    const y = -kEdgeInward(face.pts, e, face.c);
    const width = definition.tabW / millimeter;
    const length = definition.tabL / millimeter;
    const opening = definition.slotOpening / millimeter;
    if (width + 2 * ligament > norm(b - a) || width <= 2 * ligament || length < opening + 2 * ligament)
        throw regenError("Tab or strap slot does not fit. Allow the selected ligament on every side.", ["tabW", "tabL", "slotOpening", "ligament"]);
    var pts = [];
    for (var xy in [vector(-width / 2, -overlap), vector(width / 2, -overlap), vector(width / 2, length), vector(-width / 2, length)])
        pts = append(pts, mid + xy[0] * x + xy[1] * y);
    kExtrudePoly(context, id, pts, face.n, face.t);
    var slot = [];
    for (var xy in [vector(-width / 2 + ligament, (length - opening) / 2), vector(width / 2 - ligament, (length - opening) / 2),
                   vector(width / 2 - ligament, (length + opening) / 2), vector(-width / 2 + ligament, (length + opening) / 2)])
        slot = append(slot, mid + xy[0] * x + xy[1] * y - 0.1 * face.n);
    kExtrudePoly(context, id + "slot", slot, face.n, face.t + 0.2);
    kSubtract(context, id + "cut", qCreatedBy(id + "ext", EntityType.BODY), qCreatedBy(id + "slot" + "ext", EntityType.BODY), false);
    return kBounds(pts, face.t * face.n);
}

function kGuides(context is Context, id is Id, data is array, z is number)
{
    for (var mountain in [true, false])
    {
        var hasCrease = false;
        for (var crease in data)
            if (crease.mountain == mountain)
                hasCrease = true;
        if (!hasCrease)
            continue;
        const groupId = id + (mountain ? "mountain" : "valley");
        const sk = newSketchOnPlane(context, groupId, { "sketchPlane" : plane(vector(0, 0, z) * millimeter, vector(0, 0, 1), vector(1, 0, 0)) });
        var index = 0;
        for (var crease in data)
            if (crease.mountain == mountain)
            {
                skLineSegment(sk, "crease" ~ index, { "start" : vector(crease.a[0], crease.a[1]) * millimeter,
                    "end" : vector(crease.b[0], crease.b[1]) * millimeter, "construction" : true });
                index += 1;
            }
        skSolve(sk);
        setProperty(context, { "entities" : qCreatedBy(groupId, EntityType.BODY), "propertyType" : PropertyType.NAME,
                               "value" : mountain ? "MOUNTAIN - outer convex in folded state" : "VALLEY - outer concave in folded state" });
        setProperty(context, { "entities" : qCreatedBy(groupId, EntityType.BODY), "propertyType" : PropertyType.APPEARANCE,
                               "value" : mountain ? color(0.9, 0.15, 0.1) : color(0.1, 0.3, 0.9) });
    }
}

// ---------------------------------------------------------------------------
// Rigid bodies, optional captive TPU components and nonprinting modifiers.
// ---------------------------------------------------------------------------
function kManufacturingValidation(d is map)
{
    const mm = millimeter;
    if (d.tpuEnabled)
    {
        const envelope = d.anchorHeadD / 2 * (d.anchorProfile == KAnchorProfile.BEAM_KEY ? sqrt(2) : 1);
        if (d.anchorHeadD < d.anchorShaftD + 0.6 * mm)
            throw regenError("Anchor heads must be at least 0.6 mm wider than their shafts for positive capture.", ["anchorHeadD", "anchorShaftD"]);
        if (d.anchorEngagement < envelope + d.anchorLigament)
            throw regenError("Anchor engagement must fit the head envelope plus a rigid edge ligament.", ["anchorEngagement", "anchorLigament"]);
        if (d.anchorHeadH < d.minHinge || d.panelT / mm < 2 * d.anchorHeadH / mm + 0.4 - 1e-6 ||
            (d.caps != KCaps.NONE && d.plateT / mm < 2 * d.anchorHeadH / mm + 0.4 - 1e-6))
            throw regenError("Captive heads need printable TPU thickness and at least a 0.4 mm rigid layer between the two head pockets.", ["anchorHeadH", "panelT", "plateT"]);
        if (d.anchorBeamW < d.minWall || d.anchorMinPitch < 2 * envelope + d.clearance)
            throw regenError("Anchor beams or spacing are smaller than printable wall and head-clearance limits.", ["anchorBeamW", "anchorMinPitch"]);
        if (d.anchorEngagement <= d.overlap)
            throw regenError("Anchors must extend past the web overlap.", ["anchorEngagement", "overlap"]);
    }
    if ((d.tpuEnabled || d.modifierEnabled) && d.limitCreases && size(d.creaseIndices) == 0)
        throw regenError("Enter at least one crease ID, or disable the restriction.", ["creaseIndices"]);
    if (d.seamConnection == KSeamConnection.DOVETAIL)
        kJointValidation(d);
    if (d.manufacturingMode == KManufacturing.MODULAR && d.sectionConnection != KSectionConnection.INDEPENDENT && d.sectionConnection != KSectionConnection.LACING)
    {
        if (d.cells < 2)
            throw regenError("A module splice needs at least two cells.", ["cells", "sectionConnection"]);
        if (d.mode == KMode.NET && d.moduleLayout != KModuleLayout.SPACED)
            throw regenError("Keyed module splices project past the flat interface. Use Spaced net print layout; assembled coordinates remain available in Folded mode.", ["moduleLayout"]);
        const edge = d.sectionConnection == KSectionConnection.KEYED_SPLICE || d.sectionConnection == KSectionConnection.DOVETAIL ? d.moduleConnectorEdge : d.moduleMechanicalEdge;
        if (edge >= d.sides)
            throw regenError("Module connector edge must be smaller than the polygon side count.", ["moduleConnectorEdge"]);
        if (d.sectionConnection == KSectionConnection.KEYED_SPLICE || d.sectionConnection == KSectionConnection.DOVETAIL)
            kJointValidation(kModuleJointDefinition(d));
        if ((d.sectionConnection == KSectionConnection.KEYED_SPLICE || d.sectionConnection == KSectionConnection.DOVETAIL) && d.moduleRetention == KModuleRetention.CORD && (d.moduleKeeperD + 2 * d.minWall > d.moduleConnectorDepth || d.moduleKeeperD + 2 * d.minWall > d.moduleEngagementLength))
            throw regenError("Keeper holes need a ligament on both sides within connector depth and engagement length. Increase depth/length or reduce the hole.", ["moduleKeeperD", "moduleConnectorDepth", "moduleEngagementLength"]);
    }
    const laced = d.seamConnection == KSeamConnection.LACING ||
        (d.manufacturingMode == KManufacturing.MODULAR && d.sectionConnection == KSectionConnection.LACING);
    if (laced && (d.seamEyeletW < d.seamEyeletHoleD + 2 * d.minWall ||
        (d.projectEyeletTabs && d.seamEyeletDepth < d.seamEyeletW)))
        throw regenError("Eyelets require a printable hole ligament and enough inset or extension for the selected arrangement.", ["seamEyeletW", "seamEyeletDepth", "seamEyeletHoleD"]);
    if (laced && d.projectEyeletTabs && d.mode != KMode.NET)
        throw regenError("Protruding eyelet tabs are a flat assembly option. Use inset eyelets for a folded-compatible lacing seam.", ["projectEyeletTabs"]);
    if (d.manufacturingMode == KManufacturing.MODULAR && d.mode == KMode.NET)
    {
        if (d.sectionConnection == KSectionConnection.LACING && d.projectEyeletTabs && d.moduleLayout != KModuleLayout.SPACED)
            throw regenError("Section eyelets need the spaced net layout to avoid entering the neighboring module.", ["moduleLayout"]);
        if (d.moduleLayout == KModuleLayout.SPACED && laced && d.projectEyeletTabs && d.moduleSpacing < 2 * d.seamEyeletDepth + d.clearance)
            throw regenError("Module spacing must exceed two eyelet extensions plus clearance.", ["moduleSpacing"]);
    }
}

function kModuleOf(face is map, d is map) returns number
{
    if (!face.cap)
        return face.cell;
    return face.ids[0] < d.sides ? 0 : d.cells - 1;
}

function kSelectCrease(cr is map, faces is array, mountain is boolean, choice is KCreaseSelection, d is map) returns boolean
{
    if (d.limitCreases)
    {
        var listed = false;
        for (var entry in d.creaseIndices)
            if (entry.manufacturingCreaseIndex == cr.manufacturingId)
                listed = true;
        if (!listed)
            return false;
    }
    if (choice == KCreaseSelection.ALL)
        return true;
    if (choice == KCreaseSelection.MOUNTAIN)
        return mountain;
    if (choice == KCreaseSelection.VALLEY)
        return !mountain;
    const a = faces[cr.a];
    const b = faces[cr.b];
    const section = !a.cap && !b.cap && a.cell != b.cell;
    if (choice == KCreaseSelection.SECTION)
        return section;
    if (a.cap || b.cap || section)
        return false;
    const diagonal = floor(a.order / 2) == floor(b.order / 2);
    return choice == KCreaseSelection.DIAGONAL ? diagonal : !diagonal;
}

function kSpaceModules(faces is array, d is map) returns array
{
    var cursor = 0;
    for (var cell = 0; cell < d.cells; cell += 1)
    {
        var xmin = 1e10;
        var xmax = -1e10;
        var ymin = 1e10;
        for (var f in faces)
            if (kModuleOf(f, d) == cell)
                for (var p in f.pts)
                {
                    xmin = min(xmin, p[0]);
                    xmax = max(xmax, p[0]);
                    ymin = min(ymin, p[1]);
                }
        const shift = vector(cursor - xmin, -ymin, 0);
        for (var i = 0; i < size(faces); i += 1)
            if (kModuleOf(faces[i], d) == cell)
            {
                var pts = [];
                for (var p in faces[i].pts)
                    pts = append(pts, p + shift);
                faces[i].pts = pts;
                faces[i].c = kCentroid(pts);
            }
        cursor += xmax - xmin + d.moduleSpacing / millimeter;
    }
    return faces;
}

function kJoinBodies(context is Context, id is Id, bodies is array) returns Query
{
    const q = qBodyType(qUnion(bodies), BodyType.SOLID);
    if (size(evaluateQuery(context, q)) > 1)
        opBoolean(context, id, { "tools" : q, "operationType" : BooleanOperationType.UNION });
    return q;
}

function kNameBodies(context is Context, bodies is Query, prefix is string, appearance is Color, d is map)
{
    var index = 1;
    for (var body in evaluateQuery(context, bodies))
    {
        setProperty(context, { "entities" : body, "propertyType" : PropertyType.NAME, "value" : prefix ~ "__part_" ~ index });
        if (d.colorManufacturingRoles)
            setProperty(context, { "entities" : body, "propertyType" : PropertyType.APPEARANCE, "value" : appearance });
        index += 1;
    }
}

function kCylinder(context is Context, id is Id, center is Vector, normal is Vector, radius is number, depth is number)
{
    const sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(center * millimeter, normal) });
    skCircle(sk, "circle", { "center" : vector(0, 0) * millimeter, "radius" : radius * millimeter });
    skSolve(sk);
    opExtrude(context, id + "ext", { "entities" : qSketchRegion(id + "sk"), "direction" : normal,
        "endBound" : BoundingType.BLIND, "endDepth" : depth * millimeter });
    opDeleteBodies(context, id + "del", { "entities" : qCreatedBy(id + "sk", EntityType.BODY) });
}

function kRectangle(origin is Vector, x is Vector, y is Vector, xmin is number, xmax is number, ymin is number, ymax is number) returns array
{
    return [origin + xmin * x + ymin * y, origin + xmax * x + ymin * y,
            origin + xmax * x + ymax * y, origin + xmin * x + ymax * y];
}

function kNeedsEyelets(cr is map, faces is array, d is map) returns boolean
{
    const a = faces[cr.a];
    const b = faces[cr.b];
    if (a.cap || b.cap)
        return false;
    if (a.cell != b.cell)
        return d.manufacturingMode == KManufacturing.MODULAR && d.sectionConnection == KSectionConnection.LACING;
    return d.seamConnection == KSeamConnection.LACING && abs(a.order - b.order) == 2 * d.sides - 1;
}

function kEyelets(context is Context, id is Id, face is map, edge is number, gaps is array, layout is map, d is map) returns array
{
    const radius = d.seamEyeletW / millimeter / 2;
    const p0 = face.pts[edge];
    const ev = normalize(face.pts[(edge + 1) % size(face.pts)] - p0);
    const u = kEdgeInward(face.pts, edge, face.c);
    const ventilationR = d.ventD / millimeter / 2;
    const ventCenter = ventilationR > 0 ? kCentroid(kInset(face.pts, gaps, face.c)) : face.c;
    var holes = [];
    var collars = [];
    for (var i = 0; i < size(layout.centers); i += 1)
    {
        const center = layout.centers[i];
        const partId = id + ("eyelet" ~ i);
        if (d.projectEyeletTabs)
        {
            const base = p0 + dot(center - p0, ev) * ev;
            const neckDepth = dot(center - base, u);
            const neck = kRectangle(base, ev, u, -radius, radius, min(neckDepth, gaps[edge] + d.overlap / millimeter),
                max(neckDepth, gaps[edge] + d.overlap / millimeter));
            kExtrudePoly(context, partId + "neck", neck, face.n, face.t);
        }
        const collar = d.projectEyeletTabs ? 0 : d.eyeletCollarHeight / millimeter;
        collars = append(collars, { "center" : center, "radius" : radius });
        if (ventilationR > 0 && norm(center - ventCenter) < ventilationR + d.seamEyeletHoleD / millimeter / 2 + d.ligament / millimeter)
            throw regenError("An eyelet hole reaches a ventilation-hole ligament. Reduce holes or change spacing/inset.", ["ventD", "seamEyeletDepth", "connectionHolePitch"]);
        for (var old in holes)
            if (norm(center - old.center) < d.seamEyeletW / millimeter + d.eyeletGap / millimeter - 1e-6)
                throw regenError("Eyelet collars overlap. Increase Eyelet spacing or reduce collar diameter.", ["connectionHolePitch", "seamEyeletW"]);
        holes = append(holes, { "center" : center, "keepoutCenter" : center, "keepoutRadius" : d.seamEyeletHoleD / millimeter / 2,
            "start" : center, "axis" : face.n, "depth" : face.t + max(collar, d.ribs ? d.ribH / millimeter : 0),
            "sharedLevel" : layout.sharedLevel });
    }
    const outside = d.connectionSide == KConnectionSide.EXTERIOR && !d.projectEyeletTabs ? d.eyeletCollarHeight / millimeter : 0;
    // Circle centers are projected into this shifted sketch plane; holes retain
    // the exact same in-plane centers and remain normal to the owning panel.
    kCircleBatch(context, id + "collars", face.pts[0] - outside * face.n, face.n, collars,
        face.t + (d.projectEyeletTabs ? 0 : d.eyeletCollarHeight / millimeter));
    return holes;
}

// Feasibility is solved with polygon half-planes, before creating any CAD body.
// Both end collars contain the full row because the trimmed panel is convex.
function kEyeletRegion(face is map, edge is number, gaps is array, pitch is number, d is map) returns array
{
    const p0 = face.pts[edge];
    const ascending = face.ids[edge] < face.ids[(edge + 1) % size(face.ids)];
    const localEdge = normalize(face.pts[(edge + 1) % size(face.pts)] - p0);
    const row = d.connectionLayout == KConnectionLayout.HORIZONTAL ? kConnectionRowDirection(face) : (ascending ? localEdge : -localEdge);
    const half = (d.seamEyeletCount - 1) * pitch / 2;
    const radius = d.seamEyeletW / millimeter / 2;
    const u = kEdgeInward(face.pts, edge, face.c);
    if (d.projectEyeletTabs)
    {
        var interval = [radius + d.clearance / millimeter, norm(face.pts[(edge + 1) % size(face.pts)] - p0) - radius - d.clearance / millimeter];
        for (var e = 0; e < size(face.pts); e += 1)
        {
            if (e == edge)
                continue;
            const inward = kEdgeInward(face.pts, e, face.c);
            const slope = dot(localEdge, inward);
            for (var w in [gaps[edge], gaps[edge] + d.overlap / millimeter])
            {
                const need = gaps[e] + d.clearance / millimeter + radius * abs(dot(localEdge, inward)) +
                    half * abs(dot(row, localEdge) * dot(localEdge, inward)) - dot(p0 + w * u - face.pts[e], inward);
                if (abs(slope) < 1e-9)
                {
                    if (need > 1e-7)
                        return [];
                }
                else if (slope > 0)
                    interval[0] = max(interval[0], need / slope);
                else
                    interval[1] = min(interval[1], need / slope);
            }
        }
        if (interval[1] < interval[0] + 1e-5)
            return [];
        const target = -d.seamEyeletDepth / millimeter + radius;
        return [p0 + interval[0] * localEdge + target * u, p0 + interval[1] * localEdge + target * u];
    }
    var region = face.pts;
    const margin = radius + max(d.minWall / millimeter, d.roundPanels ? d.cornerR / millimeter : 0);
    for (var e = 0; e < size(face.pts); e += 1)
    {
        const inward = kEdgeInward(face.pts, e, face.c);
        const setback = gaps[e] + margin + half * abs(dot(row, inward));
        region = kClipFootprint(region, face.pts[e] + setback * inward, inward);
        if (size(region) < 3)
            return [];
    }
    region = kClipFootprint(region, p0 + (gaps[edge] + d.seamEyeletDepth / millimeter) * u, u);
    if (size(region) < 3 || norm(cross(region[1] - region[0], region[2] - region[0])) < 1e-7)
        return [];
    return region;
}

function kClosestOnRegion(region is array, desired is Vector) returns Vector
{
    if (size(region) > 2)
    {
        var inside = true;
        const center = kCentroid(region);
        for (var e = 0; e < size(region); e += 1)
            if (dot(desired - region[e], kEdgeInward(region, e, center)) < -1e-7)
                inside = false;
        if (inside)
            return desired;
    }
    var best = region[0];
    for (var e = 0; e < size(region); e += 1)
    {
        const delta = region[(e + 1) % size(region)] - region[e];
        if (dot(delta, delta) < 1e-12)
            continue;
        const point = region[e] + max(0, min(1, dot(desired - region[e], delta) / dot(delta, delta))) * delta;
        if (norm(point - desired) < norm(best - desired))
            best = point;
    }
    return best;
}

function kRegionLevel(region is array, origin is Vector, direction is Vector) returns array
{
    var lo = 1e10;
    var hi = -1e10;
    for (var point in region)
    {
        const value = dot(point - origin, direction);
        lo = min(lo, value);
        hi = max(hi, value);
    }
    return [lo, hi];
}

function kAtLevel(region is array, origin is Vector, direction is Vector, level is number, desired is Vector) returns Vector
{
    var points = [];
    for (var i = 0; i < size(region); i += 1)
    {
        const a = region[i];
        const b = region[(i + 1) % size(region)];
        const da = dot(a - origin, direction) - level;
        const db = dot(b - origin, direction) - level;
        if (abs(da) < 1e-7)
            points = append(points, a);
        if (da * db < 0)
            points = append(points, a + da / (da - db) * (b - a));
    }
    if (size(points) == 0)
        throw regenError("A connection-row datum is outside its feasible region.");
    var best = points[0];
    for (var a in points)
        for (var b in points)
        {
            const delta = b - a;
            if (dot(delta, delta) > 1e-12)
            {
                const point = a + max(0, min(1, dot(desired - a, delta) / dot(delta, delta))) * delta;
                if (norm(point - desired) < norm(best - desired))
                    best = point;
            }
        }
    return best;
}

function kEyeletPair(face is map, edge is number, gaps is array, peer is map, firstSide is boolean, d is map) returns map
{
    const minimum = max(d.seamEyeletW, d.seamEyeletHoleD + 2 * d.minWall) / millimeter + d.eyeletGap / millimeter;
    var pitch = d.connectionHolePitch / millimeter;
    var low = minimum;
    var high = max(norm(face.pts[(edge + 1) % size(face.pts)] - face.pts[edge]),
        norm(peer.face.pts[(peer.edge + 1) % size(peer.face.pts)] - peer.face.pts[peer.edge]));
    if (size(kEyeletRegion(face, edge, gaps, minimum, d)) == 0 || size(kEyeletRegion(peer.face, peer.edge, peer.gaps, minimum, d)) == 0)
        throw regenError("The requested eyelet count cannot fit either panel even at minimum collar spacing. Reduce count/collar size/inset or enlarge the cell.", ["seamEyeletCount", "seamEyeletW", "seamEyeletDepth"]);
    if (d.seamEyeletCount > 1 && (d.eyeletSpacingMode == KEyeletSpacing.AUTO || pitch < minimum - 1e-6 ||
        size(kEyeletRegion(face, edge, gaps, pitch, d)) == 0 || size(kEyeletRegion(peer.face, peer.edge, peer.gaps, pitch, d)) == 0))
    {
        for (var step = 0; step < 24; step += 1)
        {
            const trial = (low + high) / 2;
            if (size(kEyeletRegion(face, edge, gaps, trial, d)) > 0 && size(kEyeletRegion(peer.face, peer.edge, peer.gaps, trial, d)) > 0)
                low = trial;
            else
                high = trial;
        }
        if (d.eyeletSpacingMode == KEyeletSpacing.AUTO)
            pitch = max(minimum, low - 0.001);
        if (pitch < minimum - 1e-6 || pitch > low + 1e-6)
            throw regenError("Eyelet spacing must be between " ~ minimum ~ " and " ~ low ~ " mm for this count and these panels.", ["connectionHolePitch", "seamEyeletCount", "seamEyeletW"]);
    }
    const ownRegion = kEyeletRegion(face, edge, gaps, pitch, d);
    const otherRegion = kEyeletRegion(peer.face, peer.edge, peer.gaps, pitch, d);
    const p0 = face.pts[edge];
    const p1 = face.pts[(edge + 1) % size(face.pts)];
    const ownEv = normalize(p1 - p0);
    const ownU = kEdgeInward(face.pts, edge, face.c);
    const other0 = peer.face.pts[peer.edge];
    const other1 = peer.face.pts[(peer.edge + 1) % size(peer.face.pts)];
    const otherU = kEdgeInward(peer.face.pts, peer.edge, peer.face.c);
    const desired = (p0 + p1) / 2 + (d.projectEyeletTabs ? -d.seamEyeletDepth / millimeter + d.seamEyeletW / millimeter / 2 : gaps[edge] + d.seamEyeletDepth / millimeter) * ownU;
    var center = kClosestOnRegion(ownRegion, desired);
    const row = d.connectionLayout == KConnectionLayout.HORIZONTAL ? kConnectionRowDirection(face) :
        (face.ids[edge] < face.ids[(edge + 1) % size(face.ids)] ? ownEv : -ownEv);
    const ownY = cross(face.n, kConnectionRowDirection(face));
    const otherY = cross(peer.face.n, kConnectionRowDirection(peer.face));
    const ownBand = kRegionLevel(ownRegion, face.pts[0], ownY);
    const otherBand = kRegionLevel(otherRegion, peer.face.pts[0], otherY);
    const yOffset = face.netPts[0][1] - peer.face.netPts[0][1];
    const lo = max(ownBand[0], otherBand[0] - yOffset);
    const hi = min(ownBand[1], otherBand[1] - yOffset);
    var sharedLevel = false;
    if (d.connectionLayout == KConnectionLayout.HORIZONTAL && face.cell == peer.face.cell && hi >= lo + 1e-6)
    {
        center = kAtLevel(ownRegion, face.pts[0], ownY, (lo + hi) / 2, desired);
        sharedLevel = true;
    }
    else
    {
        // Pair physical stations on the real shared edge, independent of net orientation.
        const ascending = face.ids[edge] < face.ids[(edge + 1) % size(face.ids)];
        const ownOrigin = ascending ? p0 : p1;
        const ownDir = ascending ? ownEv : -ownEv;
        const peerAscending = peer.face.ids[peer.edge] < peer.face.ids[(peer.edge + 1) % size(peer.face.ids)];
        const otherOrigin = peerAscending ? other0 : other1;
        const otherDir = normalize((peerAscending ? other1 : other0) - otherOrigin);
        const ownRange = kRegionLevel(ownRegion, ownOrigin, ownDir);
        const otherRange = kRegionLevel(otherRegion, otherOrigin, otherDir);
        const start = max(ownRange[0], otherRange[0]);
        const end = min(ownRange[1], otherRange[1]);
        if (end >= start + 1e-6)
        {
            var station = (start + end) / 2;
            if (d.connectionLayout == KConnectionLayout.LEGACY && d.eyeletStagger)
                station = max(start, min(end, station + (firstSide ? -0.25 : 0.25) * pitch));
            center = kAtLevel(ownRegion, ownOrigin, ownDir, station, desired);
        }
    }
    var centers = [];
    for (var i = 0; i < d.seamEyeletCount; i += 1)
        centers = append(centers, center + (i - (d.seamEyeletCount - 1) / 2) * pitch * row);
    return { "centers" : centers, "pitch" : pitch, "sharedLevel" : sharedLevel };
}

// Intersect a convex panel footprint with a half-plane, without new CAD bodies.
function kClipFootprint(pts is array, origin is Vector, inward is Vector) returns array
{
    if (size(pts) == 0)
        return [];
    var out = [];
    for (var i = 0; i < size(pts); i += 1)
    {
        const a = pts[i];
        const b = pts[(i + 1) % size(pts)];
        const da = dot(a - origin, inward);
        const db = dot(b - origin, inward);
        if (da >= -1e-8)
            out = append(out, a);
        if ((da > 1e-8 && db < -1e-8) || (da < -1e-8 && db > 1e-8))
            out = append(out, a + da / (da - db) * (b - a));
    }
    var clean = [];
    for (var p in out)
        if (size(clean) == 0 || norm(p - clean[size(clean) - 1]) > 1e-6)
            clean = append(clean, p);
    if (size(clean) > 1 && norm(clean[0] - clean[size(clean) - 1]) < 1e-6)
        clean = subArray(clean, 0, size(clean) - 1);
    return clean;
}

function kRibbonOffset(nA is Vector, nB is Vector, a is number, b is number) returns Vector
{
    if (dot(nA, nB) > 0.999999)
        return (a + b) / 2 * nA;
    return kOffset(nA, nB, a, b);
}

function kModifier(context is Context, id is Id, spec is map, panelA is Query, panelB is Query, otherCandidates is array, d is map) returns Query
{
    const mm = millimeter;
    const a = spec.faceA;
    const b = spec.faceB;
    const gapWidth = spec.gA + spec.gB;
    const width = d.modifierWidthMode == KModifierWidth.RELATIVE ? gapWidth * d.modifierWidthMultiplier : d.modifierWidth / mm;
    const extraA = (width - gapWidth) / 2 + d.modifierOffset / mm;
    const extraB = (width - gapWidth) / 2 - d.modifierOffset / mm;
    if (min(extraA, extraB) < 0.02)
        throw regenError("The ribbon must overlap both panel edges. Increase width multiplier or reduce offset.", ["modifierWidthMultiplier", "modifierWidth", "modifierOffset"]);
    const allowance = d.modifierHeight / mm;
    const lowA = spec.outer ? -allowance : max(0, a.t - d.modifierDepth / mm);
    const lowB = spec.outer ? -allowance : max(0, b.t - d.modifierDepth / mm);
    const highA = spec.outer ? min(a.t, d.modifierDepth / mm) : a.t + allowance;
    const highB = spec.outer ? min(b.t, d.modifierDepth / mm) : b.t + allowance;
    const wa = spec.gA + min(extraA, 0.03);
    const wb = spec.gB + min(extraB, 0.03);
    const p = spec.start;
    const lowMiddle = p + kRibbonOffset(a.n, b.n, lowA, lowB);
    const highMiddle = p + kRibbonOffset(a.n, b.n, highA, highB);
    const section = [p + wa * spec.uA + lowA * a.n, lowMiddle, p + wb * spec.uB + lowB * b.n,
        p + wb * spec.uB + highB * b.n, highMiddle, p + wa * spec.uA + highA * a.n];
    kExtrudePoly(context, id + "spine", section, spec.ev, spec.length);
    var pieces = [qCreatedBy(id + "spine" + "ext", EntityType.BODY)];
    var bounds = kBounds(section, spec.length * spec.ev);
    const sides = [{ "face" : a, "gaps" : spec.gapsA, "u" : spec.uA, "extent" : spec.gA + extraA, "low" : lowA, "high" : highA },
                   { "face" : b, "gaps" : spec.gapsB, "u" : spec.uB, "extent" : spec.gB + extraB, "low" : lowB, "high" : highB }];
    for (var i = 0; i < 2; i += 1)
    {
        const side = sides[i];
        var footprint = kInset(side.face.pts, side.gaps, side.face.c);
        footprint = kClipFootprint(footprint, p, spec.ev);
        footprint = kClipFootprint(footprint, p + spec.length * spec.ev, -spec.ev);
        footprint = kClipFootprint(footprint, p + side.extent * side.u, -side.u);
        if (size(footprint) < 3 || norm(cross(footprint[1] - footprint[0], footprint[2] - footprint[0])) < 1e-8)
            continue;
        var shifted = [];
        for (var point in footprint)
            shifted = append(shifted, point + side.low * side.face.n);
        const wingId = id + ("wing" ~ i);
        bounds = kMergeBounds(bounds, kBounds(shifted, (side.high - side.low) * side.face.n));
        kExtrudePoly(context, wingId, shifted, side.face.n, side.high - side.low);
        pieces = append(pieces, qCreatedBy(wingId + "ext", EntityType.BODY));
    }
    const ribbon = kJoinBodies(context, id + "union", pieces);
    // Only the modifier is trimmed. Structural panels are never modified by a
    // slicer volume, and a full-length spine replaces the old end shortening.
    var nearby = [];
    for (var candidate in otherCandidates)
        if (kBoundsOverlap(bounds, candidate.bounds))
            nearby = append(nearby, candidate.body);
    const otherPanels = qUnion(nearby);
    if (size(nearby) > 0 && kHasVolumeContact(context, ribbon, otherPanels))
        kSubtract(context, id + "excludeUnrelated", ribbon, otherPanels, true);
    if (size(evaluateQuery(context, ribbon)) != 1)
        throw regenError("Clipping this ribbon would interrupt continuous seam coverage. Reduce ribbon width/depth or change the design.");
    if (!kHasVolumeContact(context, ribbon, panelA) || !kHasVolumeContact(context, ribbon, panelB))
        throw regenError("The ribbon does not cover both intended panels. Increase its width or penetration.", ["modifierWidthMultiplier", "modifierDepth"]);
    const middle = (lowMiddle + highMiddle) / 2;
    for (var fraction in [0.001, 0.25, 0.5, 0.75, 0.999])
        if (size(evaluateQuery(context, qContainsPoint(ribbon, (middle + fraction * spec.length * spec.ev) * mm))) == 0)
            throw regenError("An unrelated panel cuts across the ribbon centerline. Adjust the design or use printed-hinge coverage.", ["modifierCoverage", "modifierDepth"]);
    const ribbonBounds = evBox3d(context, { "topology" : ribbon,
        "cSys" : coordSystem(p * mm, spec.ev, a.n), "tight" : true });
    if (abs(ribbonBounds.minCorner[0] / mm) > 1e-5 || abs(ribbonBounds.maxCorner[0] / mm - spec.length) > 1e-5)
        throw regenError("Modifier clipping lost an endpoint. Increase the explicit end margin or reduce depth.", ["modifierStartMargin", "modifierEndMargin"]);
    kNameBodies(context, ribbon, "MODIFIER_ONLY_NOT_PRINT__crease_" ~ spec.crease.manufacturingId, kRoleColor(d, "modifier"), d);
    return ribbon;
}

function kReferencePoint(face is map, point is Vector) returns Vector
{
    const o = face.referencePts[0];
    const x = normalize(face.referencePts[1] - o);
    const y = cross(face.referenceN, x);
    const nx = normalize(face.pts[1] - face.pts[0]);
    const ny = cross(face.n, nx);
    const relative = point - o;
    return face.pts[0] + dot(relative, x) * nx + dot(relative, y) * ny + dot(relative, face.referenceN) * face.n;
}

function kConnectionRowDirection(face is map) returns Vector
{
    const netX = normalize(face.netPts[1] - face.netPts[0]);
    const netY = cross(vector(0, 0, 1), netX);
    const currentX = normalize(face.pts[1] - face.pts[0]);
    const currentY = cross(face.n, currentX);
    return normalize(dot(vector(1, 0, 0), netX) * currentX + dot(vector(1, 0, 0), netY) * currentY);
}

function kReferenceFace(face is map) returns map
{
    return mergeMaps(face, { "pts" : face.referencePts, "n" : face.referenceN, "c" : face.referenceC });
}

function kMoveFromReference(context is Context, id is Id, bodies is Query, face is map)
{
    if (kIdentityFace(face))
        return;
    const referenceSystem = coordSystem(face.referencePts[0] * millimeter, normalize(face.referencePts[1] - face.referencePts[0]), face.referenceN);
    const currentSystem = coordSystem(face.pts[0] * millimeter, normalize(face.pts[1] - face.pts[0]), face.n);
    opTransform(context, id, { "bodies" : bodies, "transform" : toWorld(currentSystem) * fromWorld(referenceSystem) });
}

function kHull(points is array, normal is Vector) returns array
{
    var pts = [];
    for (var p in points)
    {
        var duplicate = false;
        for (var q in pts)
            if (norm(p - q) < 1e-7)
                duplicate = true;
        if (!duplicate)
            pts = append(pts, p);
    }
    var first = 0;
    const x = normalize(pts[1] - pts[0]);
    const y = cross(normal, x);
    for (var i = 1; i < size(pts); i += 1)
        if (dot(pts[i], x) < dot(pts[first], x) - 1e-8 ||
            (abs(dot(pts[i] - pts[first], x)) < 1e-8 && dot(pts[i], y) < dot(pts[first], y)))
            first = i;
    var out = [];
    var current = first;
    for (var step = 0; step <= size(pts); step += 1)
    {
        out = append(out, pts[current]);
        var next = (current + 1) % size(pts);
        for (var i = 0; i < size(pts); i += 1)
        {
            if (i == current)
                continue;
            const turn = dot(normal, cross(pts[next] - pts[current], pts[i] - pts[current]));
            if (turn < -1e-8 || (abs(turn) < 1e-8 && norm(pts[i] - pts[current]) > norm(pts[next] - pts[current])))
                next = i;
        }
        current = next;
        if (current == first)
            return out;
    }
    throw regenError("A joint support profile could not be constructed.");
}

function kOutsetConvex(pts is array, distance is number) returns array
{
    const c = kCentroid(pts);
    var out = [];
    for (var i = 0; i < size(pts); i += 1)
    {
        const u = kEdgeInward(pts, (i + size(pts) - 1) % size(pts), c);
        const v = kEdgeInward(pts, i, c);
        out = append(out, pts[i] - distance * (u + v) / (1 + dot(u, v)));
    }
    return out;
}

function kSketchPoint(point is Vector, origin is Vector, x is Vector, y is Vector) returns Vector
{
    return vector(dot(point - origin, x), dot(point - origin, y)) * millimeter;
}

// Analytic circular sketch arcs, not a faceted imitation of a corner fillet.
function kExtrudeRounded(context is Context, id is Id, pts is array, dir is Vector, depth is number, radius is number)
{
    const count = size(pts);
    const normal = normalize(cross(pts[1] - pts[0], pts[2] - pts[0]));
    var corners = [];
    for (var i = 0; i < count; i += 1)
    {
        const a = normalize(pts[(i + count - 1) % count] - pts[i]);
        const b = normalize(pts[(i + 1) % count] - pts[i]);
        const half = acos(max(-1, min(1, dot(a, b)))) / 2;
        const tangent = radius / tan(half);
        const center = pts[i] + radius / sin(half) * normalize(a + b);
        const start = pts[i] + tangent * a;
        const end = pts[i] + tangent * b;
        const r0 = normalize(start - center);
        const r1 = normalize(end - center);
        const sweep = atan2(dot(normal, cross(r0, r1)), dot(r0, r1));
        const mid = center + radius * (cos(sweep / 2) * r0 + sin(sweep / 2) * cross(normal, r0));
        corners = append(corners, { "start" : start, "mid" : mid, "end" : end, "tangent" : tangent });
    }
    const x = normalize(pts[1] - pts[0]);
    const y = cross(normalize(dir), x);
    const origin = pts[0];
    const sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(origin * millimeter, dir, x) });
    for (var i = 0; i < count; i += 1)
    {
        const next = (i + 1) % count;
        if (corners[i].tangent + corners[next].tangent >= norm(pts[next] - pts[i]) - 1e-5)
            throw regenError("Dovetail corner radius consumes a profile edge. Reduce the radius.", ["dovetailRadius"]);
        skArc(sk, "arc" ~ i, { "start" : kSketchPoint(corners[i].start, origin, x, y),
            "mid" : kSketchPoint(corners[i].mid, origin, x, y), "end" : kSketchPoint(corners[i].end, origin, x, y) });
        skLineSegment(sk, "edge" ~ i, { "start" : kSketchPoint(corners[i].end, origin, x, y),
            "end" : kSketchPoint(corners[next].start, origin, x, y) });
    }
    skSolve(sk);
    if (size(evaluateQuery(context, qSketchRegion(id + "sk"))) != 1)
        throw regenError("The rounded joint profile does not enclose one region.");
    opExtrude(context, id + "ext", { "entities" : qSketchRegion(id + "sk"), "direction" : dir,
        "endBound" : BoundingType.BLIND, "endDepth" : depth * millimeter });
    opDeleteBodies(context, id + "del", { "entities" : qCreatedBy(id + "sk", EntityType.BODY) });
}

function kDovetailPair(context is Context, id is Id, cr is map, faces is array, gaps is array,
                       panels is array, keepouts is array, d is map) returns array
{
    const mm = millimeter;
    cr = kOrientConnection(cr, d);
    const a = faces[cr.a];
    const b = faces[cr.b];
    const ra = kReferenceFace(a);
    const rb = kReferenceFace(b);
    const ia = cr.ia;
    const ib = cr.ib;
    var ascending = ra.ids[ia] < ra.ids[(ia + 1) % size(ra.ids)];
    if (d.reverseJoint != (d.connectionSide == KConnectionSide.EXTERIOR))
        ascending = !ascending;
    const p0 = ra.pts[ascending ? ia : (ia + 1) % size(ra.pts)];
    const p1 = ra.pts[ascending ? (ia + 1) % size(ra.pts) : ia];
    const ev = normalize(p1 - p0);
    if (norm(ra.n + rb.n) < 1e-5)
        throw regenError("Dovetail seam normals are ill-conditioned. Change twist or use a lacing seam.");
    const inside = (d.connectionSide == KConnectionSide.EXTERIOR ? -1 : 1) * normalize(ra.n + rb.n);
    var across = normalize(cross(ev, inside));
    const ua = kEdgeInward(ra.pts, ia, ra.c);
    const ub = kEdgeInward(rb.pts, ib, rb.c);
    if (dot(across, ub) < 0)
        across = -across;
    const normal = normalize(cross(across, inside));
    const ga = gaps[cr.a][ia];
    const gb = gaps[cr.b][ib];
    const rootWidth = max(d.overlap / mm, d.minWall / mm);
    const width = d.dovetailWidth / mm;
    const depth = d.dovetailDepth / mm;
    const wall = d.dovetailWall / mm;
    const clearance = d.dovetailClearance / mm;
    const radius = d.dovetailRadius / mm;
    const neck = width - 2 * depth * tan(d.dovetailAngle);
    const cavityY = width / 2 + clearance / tan((90 * degree - d.dovetailAngle) / 2);
    const halfHeight = cavityY + wall;
    const maxX = depth + 2 * wall + 2 * clearance;
    const maleLeft = -2 * wall - 2 * clearance;
    const maleRight = -wall - 2 * clearance;
    const femaleLeft = depth + clearance;
    const femaleRight = depth + clearance + wall;
    const exterior = d.connectionSide == KConnectionSide.EXTERIOR;
    const normalA = exterior ? -ra.n : ra.n;
    const normalB = exterior ? -rb.n : rb.n;
    const bedA = (max(-maleLeft * dot(across, normalA), -maleRight * dot(across, normalA)) + 0.05) / dot(inside, normalA);
    const bedB = (max(-femaleLeft * dot(across, normalB), -femaleRight * dot(across, normalB)) + 0.05) / dot(inside, normalB);
    const receiverBottom = max(max(((exterior ? 0 : a.t) + clearance + maxX * abs(dot(across, ra.n))) / dot(inside, normalA),
                                   ((exterior ? 0 : b.t) + clearance + maxX * abs(dot(across, rb.n))) / dot(inside, normalB)),
                               max(bedA, bedB) + wall + clearance + 0.05) + d.connectionStandOff / mm;
    const height = halfHeight + receiverBottom;
    var interval = [d.relief / mm, norm(p1 - p0) - d.relief / mm];
    interval = kClipAttachment(interval, ra, ia, gaps[cr.a], p0, ev, ua, ga, rootWidth, radius);
    interval = kClipAttachment(interval, rb, ib, gaps[cr.b], p0, ev, ub, gb, rootWidth, radius);
    interval[0] += clearance;
    interval[1] -= clearance + (d.dovetailStop ? wall : 0);
    const available = interval[1] - interval[0];
    const count = d.dovetailLayout == KDovetailLayout.CONTINUOUS ? 1 : d.dovetailCount;
    const length = d.dovetailLayout == KDovetailLayout.CONTINUOUS ? available : d.dovetailLength / mm;
    const keyPitch = count > 1 ? (available - length) / (count - 1) : 0;
    if (length < 3 || available < length || (count > 1 && keyPitch < length + 2 * clearance + d.dovetailSpacing / mm))
        throw regenError(a.cell != b.cell ? "The module splice does not fit this ring edge. Reduce engagement length or choose a larger diameter/different connector edge." :
            "Dovetail keys do not fit with receiver clearance. Reduce count/length or enlarge the seam edge.",
            a.cell != b.cell ? ["moduleEngagementLength", "moduleConnectorEdge", "diameter"] : ["dovetailCount", "dovetailLength", "dovetailSpacing"]);
    var records = [];
    for (var i = 0; i < count; i += 1)
    {
        const middle = count == 1 ? (interval[0] + interval[1]) / 2 : interval[0] + length / 2 + i * keyPitch;
        const from = middle - length / 2;
        const origin = p0 + from * ev;
        const joint = origin + height * inside;
        const item = id + ("segment" ~ i);
        const maleId = item + "male";
        const femaleId = item + "female";
        const trapezoid = [joint - neck / 2 * inside, joint + depth * across - width / 2 * inside,
                           joint + depth * across + width / 2 * inside, joint + neck / 2 * inside];
        const rootA = kRectangle(origin, ua, ra.n, ga, ga + rootWidth, a.t - min(a.t, d.minWall / mm), a.t);
        const profile = { "key" : trapezoid, "ev" : ev, "radius" : radius,
            "neck" : kRectangle(joint, across, inside, maleLeft, 0.2, -neck / 2, neck / 2),
            "supports" : kJointSupportProfiles(rootA, origin, across, inside, normalA, maleLeft, maleRight, height, neck / 2, receiverBottom, wall, clearance, normal) };
        const male = kMalePrisms(context, maleId, profile, length, vector(0, 0, 0), d.dovetailLeadInEnabled, d);
        const receiverStart = origin - clearance * ev;
        const receiverJoint = joint - clearance * ev;
        const receiverOuter = kRectangle(receiverJoint, across, inside, -wall - clearance, depth + clearance + wall, -halfHeight, halfHeight);
        kExtrudeRounded(context, femaleId + "sleeve", receiverOuter, ev, length + 2 * clearance, min(radius, wall / 3));
        const rootB = kRectangle(receiverStart, ub, rb.n, gb, gb + rootWidth, b.t - min(b.t, d.minWall / mm), b.t);
        const supportsB = kJointSupportProfiles(rootB, receiverStart, across, inside, normalB, femaleLeft, femaleRight, height, width / 2, receiverBottom, wall, clearance, normal);
        for (var support = 0; support < size(supportsB); support += 1)
            kExtrudePoly(context, femaleId + ("support" ~ support), supportsB[support], ev, length + 2 * clearance);
        const female = kJoinBodies(context, femaleId + "union", [qBodyType(qCreatedBy(femaleId, EntityType.BODY), BodyType.SOLID)]);
        var toolProfile = [];
        for (var p in kOutsetConvex(trapezoid, clearance))
            toolProfile = append(toolProfile, p - (clearance + 0.1) * ev);
        kExtrudeRounded(context, item + "cavity", toolProfile, ev, length + 2 * clearance + 0.2, radius + clearance);
        kExtrudePoly(context, item + "mouth", kRectangle(joint - (clearance + 0.1) * ev, across, inside,
            -wall - clearance - 0.1, 0.25, -neck / 2 - clearance, neck / 2 + clearance), ev, length + 2 * clearance + 0.2);
        kSubtract(context, item + "socketCut", female, qUnion([qCreatedBy(item + "cavity" + "ext", EntityType.BODY),
            qCreatedBy(item + "mouth" + "ext", EntityType.BODY)]), false);
        if (d.dovetailStop && i == count - 1)
        {
            var stop = [];
            for (var p in receiverOuter)
                stop = append(stop, p + (length + 2 * clearance - 0.01) * ev);
            kExtrudeRounded(context, femaleId + "stop", stop, ev, wall + 0.01, min(radius, wall / 3));
            kJoinBodies(context, femaleId + "stopUnion", [female, qCreatedBy(femaleId + "stop" + "ext", EntityType.BODY)]);
        }
        if (size(evaluateQuery(context, male)) != 1 || size(evaluateQuery(context, female)) != 1 || kHasVolumeContact(context, male, female))
            throw regenError("The dovetail halves interfere or a support is disconnected. Adjust angle, clearance or dimensions.");
        if (d.jointKeeperD > 0 * mm)
        {
            const center = joint + depth / 2 * across + length / 2 * ev;
            const keeperId = item + "keeper";
            kCylinder(context, keeperId, center - (halfHeight + 0.1) * inside, inside, d.jointKeeperD / mm / 2, 2 * halfHeight + 0.2);
            kSubtract(context, item + "keeperCut", qUnion([male, female]), qCreatedBy(keeperId + "ext", EntityType.BODY), false);
            if (size(evaluateQuery(context, male)) != 1 || size(evaluateQuery(context, female)) != 1)
                throw regenError("A keeper hole disconnects the joint. Reduce hole diameter or increase connector dimensions.");
        }
        records = append(records, { "male" : male, "female" : female, "middle" : p0 + middle * ev, "length" : length, "profile" : profile });
    }
    kInsertionEnvelope(context, id + "insertionCheck", records, a, b, panels[cr.a], panels[cr.b], p0, ev, length + 2 * clearance, d);
    var out = [];
    for (var i = 0; i < size(records); i += 1)
    {
        var record = records[i];
        const transformId = id + ("mapped" ~ i);
        kMoveFromReference(context, transformId + "male", record.male, a);
        kMoveFromReference(context, transformId + "female", record.female, b);
        if (!kHasVolumeContact(context, record.male, panels[cr.a]) || !kHasVolumeContact(context, record.female, panels[cr.b]))
            throw regenError("A dovetail support does not overlap its owning panel.");
        if (size(evaluateQuery(context, record.male)) != 1 || size(evaluateQuery(context, record.female)) != 1)
            throw regenError("A dovetail half is disconnected after mapping.");
        out = append(out, { "body" : record.male, "owner" : cr.a, "mate" : cr.b });
        out = append(out, { "body" : record.female, "owner" : cr.b, "mate" : cr.a });
    }
    return out;
}

function kModuleJointDefinition(d is map) returns map
{
    return mergeMaps(d, { "dovetailLayout" : d.sectionConnection == KSectionConnection.DOVETAIL ? KDovetailLayout.CONTINUOUS : KDovetailLayout.SEGMENTED,
        "dovetailWidth" : d.moduleConnectorWidth, "dovetailLength" : d.moduleEngagementLength,
        "dovetailDepth" : d.moduleConnectorDepth, "dovetailClearance" : d.moduleFitClearance,
        "dovetailWall" : d.moduleReceiverWall, "dovetailAngle" : d.moduleFlareAngle,
        "dovetailRadius" : min(0.3 * millimeter, d.moduleReceiverWall / 3), "dovetailCount" : 1,
        "dovetailLeadInEnabled" : d.moduleLeadInEnabled, "dovetailLeadIn" : d.moduleLeadIn,
        "dovetailStop" : d.moduleRetention == KModuleRetention.STOP,
        "jointKeeperD" : d.moduleRetention == KModuleRetention.CORD ? d.moduleKeeperD : 0 * millimeter });
}

function kJointValidation(d is map)
{
    const neck = d.dovetailWidth - 2 * d.dovetailDepth * tan(d.dovetailAngle);
    const cornerLoss = d.dovetailRadius * (1 / tan((90 * degree - d.dovetailAngle) / 2) - 1);
    const capture = (d.dovetailWidth - neck) / 2 - cornerLoss - d.dovetailClearance;
    if (neck < 2 * d.minWall || capture < 0.2 * millimeter || d.dovetailWall < d.minWall)
        throw regenError("Joint neck, receiver wall or rounded undercut is too small. Increase width/wall or adjust depth, flare angle and fit clearance.");
    if (d.dovetailLeadInEnabled && d.dovetailLeadIn >= min(d.dovetailRadius, d.dovetailWall / 3))
        throw regenError("Insertion chamfer must be smaller than the corner radius and one-third of receiver wall thickness.");
}

function kIsModuleSplice(cr is map, faces is array, d is map) returns boolean
{
    const a = faces[cr.a];
    const b = faces[cr.b];
    if (a.cap || b.cap || a.cell == b.cell)
        return false;
    const i = a.ids[cr.ia] % d.sides;
    const j = a.ids[(cr.ia + 1) % size(a.ids)] % d.sides;
    const first = d.sectionConnection == KSectionConnection.KEYED_SPLICE || d.sectionConnection == KSectionConnection.DOVETAIL || d.sectionConnection == KSectionConnection.INDEPENDENT || d.sectionConnection == KSectionConnection.LACING ? d.moduleConnectorEdge : d.moduleMechanicalEdge;
    const second = (first + 1) % d.sides;
    return (i == first && j == second) || (j == first && i == second);
}

function kShiftPoints(points is array, delta is Vector) returns array
{
    var shifted = [];
    for (var point in points)
        shifted = append(shifted, point + delta);
    return shifted;
}

// All male components are parallel prisms. Extending these exact profiles by
// the withdrawal distance gives their full translational sweep, not samples.
// The unchamfered key is a conservative envelope when a lead-in is enabled.
function kMalePrisms(context is Context, id is Id, profile is map, length is number, shift is Vector, leadIn is boolean, d is map) returns Query
{
    kExtrudeRounded(context, id + "key", kShiftPoints(profile.key, shift), profile.ev, length, profile.radius);
    if (leadIn)
        opChamfer(context, id + "leadIn", { "entities" : qCapEntity(id + "key" + "ext", CapType.START, EntityType.EDGE),
            "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : d.dovetailLeadIn, "tangentPropagation" : false });
    kExtrudePoly(context, id + "neck", kShiftPoints(profile.neck, shift), profile.ev, length);
    for (var i = 0; i < size(profile.supports); i += 1)
        kExtrudePoly(context, id + ("support" ~ i), kShiftPoints(profile.supports[i], shift), profile.ev, length);
    return kJoinBodies(context, id + "union", [qBodyType(qCreatedBy(id, EntityType.BODY), BodyType.SOLID)]);
}

function kReferenceCopy(context is Context, id is Id, bodies is Query, face is map) returns Query
{
    if (kIdentityFace(face))
        return bodies;
    opPattern(context, id, { "entities" : bodies, "transforms" : [transform(vector(0, 0, 0) * millimeter)], "instanceNames" : ["reference"] });
    const copy = qCreatedBy(id, EntityType.BODY);
    const referenceSystem = coordSystem(face.referencePts[0] * millimeter, normalize(face.referencePts[1] - face.referencePts[0]), face.referenceN);
    const currentSystem = coordSystem(face.pts[0] * millimeter, normalize(face.pts[1] - face.pts[0]), face.n);
    opTransform(context, id + "toReference", { "bodies" : copy, "transform" : toWorld(referenceSystem) * fromWorld(currentSystem) });
    return copy;
}

function kInsertionEnvelope(context is Context, id is Id, records is array, a is map, b is map, panelA is Query, panelB is Query,
                            p0 is Vector, ev is Vector, travel is number, d is map)
{
    var swept = [];
    var fixed = [];
    for (var i = 0; i < size(records); i += 1)
    {
        const record = records[i];
        swept = append(swept, kMalePrisms(context, id + ("sweptKey" ~ i), record.profile,
            record.length + travel, -travel * ev, false, d));
        fixed = append(fixed, record.female);
    }
    const movingPanel = kReferenceCopy(context, id + "movingPanel", panelA, a);
    const fixedPanel = kReferenceCopy(context, id + "fixedPanel", panelB, b);
    fixed = append(fixed, fixedPanel);
    // A bounding prism conservatively contains the whole moving owner panel,
    // including ribs and collars. Holes/fillets are ignored.
    const n = a.referenceN;
    const y = cross(n, ev);
    const bounds = evBox3d(context, { "topology" : movingPanel, "cSys" : coordSystem(p0 * millimeter, ev, n), "tight" : true });
    const lo = bounds.minCorner / millimeter;
    const hi = bounds.maxCorner / millimeter;
    kExtrudePoly(context, id + "sweptOwner", kRectangle(p0 + lo[2] * n, ev, y, lo[0] - travel, hi[0], lo[1], hi[1]), n, hi[2] - lo[2]);
    swept = append(swept, qCreatedBy(id + "sweptOwner" + "ext", EntityType.BODY));
    if (kHasVolumeContact(context, qUnion(swept), qUnion(fixed)))
        throw regenError("The continuous insertion envelope reaches the mating receiver, support or panel. Increase key spacing/clearance or change joint size/placement; lacing avoids a rigid sliding assembly path.");
    opDeleteBodies(context, id + "cleanup", { "entities" : qBodyType(qCreatedBy(id, EntityType.BODY), BodyType.SOLID) });
}

function kDatumName(context is Context, entities is Query, name is string, description is string)
{
    setProperty(context, { "entities" : entities, "propertyType" : PropertyType.NAME, "value" : name });
    setProperty(context, { "entities" : entities, "propertyType" : PropertyType.DESCRIPTION, "value" : description });
}

function kCoordinateDatum(context is Context, id is Id, origin is Vector, x is Vector, z is Vector, owner is Query, name is string, description is string)
{
    opMateConnector(context, id, { "coordSystem" : coordSystem(origin * millimeter, x, z), "owner" : owner });
    kDatumName(context, qCreatedBy(id, EntityType.BODY), name, description);
}

function kTwoDigits(value is number) returns string
{
    return (value < 10 ? "0" : "") ~ value;
}

function kDatums(context is Context, id is Id, faces is array, creases is array, centers is array, owners is array, d is map)
{
    kCoordinateDatum(context, id + "master", vector(0, 0, 0), vector(1, 0, 0), vector(0, 0, 1), qNothing(),
        "KRESLING_MASTER_ORIGIN__LONGITUDINAL_AXIS_Z", "Folded reference coordinates. +Z is the longitudinal axis; +X and +Y match the input offset directions. This is a real mate connector.");
    opPlane(context, id + "printBed", { "plane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1), vector(1, 0, 0)),
        "width" : 60 * millimeter, "height" : 60 * millimeter });
    kDatumName(context, qCreatedBy(id + "printBed", EntityType.BODY), "PRINT_BED_XY",
        "Actual construction plane at Z=0. Net rotation is about +Z; the panel outer reference surfaces lie in this plane.");
    if (d.showCellDatums)
        for (var cell = 0; cell < d.cells; cell += 1)
            kCoordinateDatum(context, id + ("cellBase" ~ cell), centers[cell], vector(1, 0, 0), vector(0, 0, 1), qNothing(),
                "CELL_BASE_DATUM_" ~ kTwoDigits(cell + 1) ~ "__FOLDED_REFERENCE", "Reference cell-base center in assembled coordinates. This datum remains in the folded reference frame in Net mode.");
    for (var cr in creases)
    {
        cr = kOrientConnection(cr, d);
        const a = faces[cr.a];
        const b = faces[cr.b];
        if (a.cap || b.cap)
            continue;
        const seam = a.cell == b.cell && abs(a.order - b.order) == 2 * d.sides - 1;
        const moduleInterface = d.manufacturingMode == KManufacturing.MODULAR && kIsModuleSplice(cr, faces, d);
        if (!seam && !moduleInterface)
            continue;
        const reference = kReferenceFace(a);
        var ascending = a.ids[cr.ia] < a.ids[(cr.ia + 1) % size(a.ids)];
        if (d.reverseJoint != (d.connectionSide == KConnectionSide.EXTERIOR))
            ascending = !ascending;
        const p0 = reference.pts[ascending ? cr.ia : (cr.ia + 1) % size(reference.pts)];
        const p1 = reference.pts[ascending ? (cr.ia + 1) % size(reference.pts) : cr.ia];
        const dir = normalize(p1 - p0);
        const normalSum = a.referenceN + b.referenceN;
        const inside = (d.connectionSide == KConnectionSide.EXTERIOR ? -1 : 1) * (norm(normalSum) < 1e-7 ? a.referenceN : normalize(normalSum));
        var across = normalize(cross(dir, inside));
        if (dot(across, kEdgeInward(b.referencePts, cr.ib, b.referenceC)) < 0)
            across = -across;
        const tag = seam ? "NET_SEAM_DATUM_" ~ kTwoDigits(a.cell + 1) : "MODULE_INTERFACE_" ~ kTwoDigits(min(a.cell, b.cell) + 1);
        for (var side = 0; side < 2; side += 1)
        {
            const face = side == 0 ? a : b;
            const point = kReferencePoint(face, (p0 + p1) / 2);
            const z = normalize(kReferencePoint(face, (p0 + p1) / 2 + dir) - point);
            const sideId = id + (tag ~ (side == 0 ? "A" : "B"));
            const x = normalize(kReferencePoint(face, (p0 + p1) / 2 + across) - point);
            kCoordinateDatum(context, sideId, point, x, z, d.modifierEnabled && d.modifierOnly ? qNothing() : owners[side == 0 ? cr.a : cr.b],
                tag ~ (side == 0 ? "__A" : "__B"), "Owner-attached seam midpoint reference: +Z is axial pin/rail insertion, +X is cross-seam entry and +Y is lift/release. Reverse and swap controls update these frames; the origin is a reference-edge midpoint, not a fastener center.");
        }
    }
}

function kJointSupportProfiles(root is array, origin is Vector, across is Vector, inside is Vector, normal is Vector,
                               left is number, right is number, height is number, top is number,
                               receiverBottom is number, wall is number, clearance is number, profileNormal is Vector) returns array
{
    var xmin = 1e10;
    var xmax = -1e10;
    var ymin = 1e10;
    for (var point in root)
    {
        xmin = min(xmin, dot(point - origin, across));
        xmax = max(xmax, dot(point - origin, across));
        ymin = min(ymin, dot(point - origin, inside));
    }
    const bed = (max(-left * dot(across, normal), -right * dot(across, normal)) + 0.05) / dot(inside, normal);
    const route = max(bed, min(ymin, receiverBottom - clearance - wall));
    if (route + wall > receiverBottom - clearance + 1e-6)
        throw regenError("A joint support cannot clear the bed and receiver. Reduce receiver wall/depth or change the flare angle; support standoff is derived.");
    const foot = kRectangle(origin, across, inside, xmin, xmax, route, route + wall);
    return [kHull(concatenateArrays([root, foot]), profileNormal),
        kRectangle(origin, across, inside, min(left, xmin), max(right, xmax), route, route + wall),
        kRectangle(origin, across, inside, left, right, route, height + top)];
}

// Batch circles in one sketch/extrusion. The caller supplies disjoint holes or
// collars on one face, so no region selection or per-circle Boolean is needed.
function kCircleBatch(context is Context, id is Id, origin is Vector, normal is Vector, circles is array, depth is number)
{
    const x = normalize(abs(normal[0]) < 0.9 ? cross(normal, vector(1, 0, 0)) : cross(normal, vector(0, 1, 0)));
    const y = cross(normal, x);
    const sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(origin * millimeter, normal, x) });
    for (var i = 0; i < size(circles); i += 1)
        skCircle(sk, "circle" ~ i, { "center" : kSketchPoint(circles[i].center, origin, x, y), "radius" : circles[i].radius * millimeter });
    skSolve(sk);
    opExtrude(context, id + "ext", { "entities" : qSketchRegion(id + "sk"), "direction" : normal,
        "endBound" : BoundingType.BLIND, "endDepth" : depth * millimeter });
    opDeleteBodies(context, id + "del", { "entities" : qCreatedBy(id + "sk", EntityType.BODY) });
}

function kBatchCut(context is Context, id is Id, target is Query, face is map, holes is array, depth is number)
{
    if (size(holes) == 0)
        return;
    const targets = kSolidSnapshot(context, target);
    const below = face.holeBelow == undefined ? 0 : face.holeBelow;
    kCircleBatch(context, id, face.pts[0] - (0.1 + below) * face.n, face.n, holes, depth + below + 0.2);
    kSubtract(context, id + "cut", targets, qCreatedBy(id + "ext", EntityType.BODY), false);
}

function kBounds(points is array, offset is Vector) returns map
{
    var lo = vector(1e10, 1e10, 1e10);
    var hi = -lo;
    for (var point in points)
        for (var p in [point, point + offset])
            for (var j = 0; j < 3; j += 1)
            {
                lo[j] = min(lo[j], p[j]);
                hi[j] = max(hi[j], p[j]);
            }
    return { "lo" : lo, "hi" : hi };
}

function kMergeBounds(a is map, b is map) returns map
{
    for (var j = 0; j < 3; j += 1)
    {
        a.lo[j] = min(a.lo[j], b.lo[j]);
        a.hi[j] = max(a.hi[j], b.hi[j]);
    }
    return a;
}

function kBoundsOverlap(a is map, b is map) returns boolean
{
    for (var j = 0; j < 3; j += 1)
        if (a.hi[j] < b.lo[j] - 1e-4 || b.hi[j] < a.lo[j] - 1e-4)
            return false;
    return true;
}

function kBodyBounds(context is Context, body is Query) returns map
{
    const b = evBox3d(context, { "topology" : body, "tight" : false });
    return { "lo" : b.minCorner / millimeter, "hi" : b.maxCorner / millimeter };
}

function kIdentityFace(face is map) returns boolean
{
    return norm(face.pts[0] - face.referencePts[0]) < 1e-8 &&
        norm(face.pts[1] - face.referencePts[1]) < 1e-8 && norm(face.n - face.referenceN) < 1e-8;
}
function kMechanicalFrame(cr is map, faces is array, gaps is array, d is map, span is number, minX is number, maxX is number, halfY is number) returns map
{
    const a = kReferenceFace(faces[cr.a]);
    const b = kReferenceFace(faces[cr.b]);
    var ascending = a.ids[cr.ia] < a.ids[(cr.ia + 1) % size(a.ids)];
    if (d.reverseJoint != (d.connectionSide == KConnectionSide.EXTERIOR))
        ascending = !ascending;
    const p0 = a.pts[ascending ? cr.ia : (cr.ia + 1) % size(a.pts)];
    const p1 = a.pts[ascending ? (cr.ia + 1) % size(a.pts) : cr.ia];
    const ev = normalize(p1 - p0);
    if (norm(a.n + b.n) < 1e-5)
        throw regenError("Connection planes are ill-conditioned. Change twist/height or choose lacing.");
    const y = (d.connectionSide == KConnectionSide.EXTERIOR ? -1 : 1) * normalize(a.n + b.n);
    var x = normalize(cross(ev, y));
    const ua = kEdgeInward(a.pts, cr.ia, a.c);
    const ub = kEdgeInward(b.pts, cr.ib, b.c);
    if (dot(x, ub) < 0)
        x = -x;
    const ga = gaps[cr.a][cr.ia];
    const gb = gaps[cr.b][cr.ib];
    const root = max(d.overlap, d.minWall) / millimeter;
    var interval = [d.relief / millimeter, norm(p1 - p0) - d.relief / millimeter];
    interval = kClipAttachment(interval, a, cr.ia, gaps[cr.a], p0, ev, ua, ga, root, d.endRootR / millimeter);
    interval = kClipAttachment(interval, b, cr.ib, gaps[cr.b], p0, ev, ub, gb, root, d.endRootR / millimeter);
    const available = interval[1] - interval[0];
    const clearance = d.endClearance / millimeter;
    const wall = d.endWall / millimeter;
    if (available < d.endCount * span + (d.endCount - 1) * clearance)
        throw regenError("Connections do not fit this usable edge. Reduce count/width or increase the cell size.", ["endCount", "endWidth", "cellHeight", "diameter"]);
    const maxAcross = max(abs(minX), abs(maxX)) + wall;
    const exterior = d.connectionSide == KConnectionSide.EXTERIOR;
    const normalA = exterior ? -a.n : a.n;
    const normalB = exterior ? -b.n : b.n;
    const floorA = ((exterior ? 0 : a.t) + clearance + maxAcross * abs(dot(x, a.n))) / dot(y, normalA);
    const floorB = ((exterior ? 0 : b.t) + clearance + maxAcross * abs(dot(x, b.n))) / dot(y, normalB);
    const bottom = max(max(floorA, floorB), wall + clearance + 0.1) + d.connectionStandOff / millimeter;
    var stations = [];
    const used = d.endCount * span + (d.endCount - 1) * clearance;
    const start = interval[0] + (available - used) * d.endPosition;
    for (var i = 0; i < d.endCount; i += 1)
        stations = append(stations, start + i * (span + clearance) + span / 2);
    return { "p0" : p0, "ev" : ev, "x" : x, "y" : y, "height" : bottom + halfY + wall + clearance,
        "bottom" : bottom, "halfY" : halfY, "a" : a, "b" : b, "ua" : ua, "ub" : ub, "ga" : ga, "gb" : gb,
        "root" : root, "stations" : stations, "span" : span };
}

// A mounted part is made in the common folded frame, then rigidly carried
// with its owning facet. Mount roots and routed side spines clear the mate.
function kMountPart(context is Context, id is Id, raw is Query, frame is map, side is number,
                    start is number, length is number, left is number, right is number, top is number,
                    owner is number, faces is array, panels is array, d is map) returns map
{
    const face = side == 0 ? frame.a : frame.b;
    const u = side == 0 ? frame.ua : frame.ub;
    const gap = side == 0 ? frame.ga : frame.gb;
    const origin = frame.p0 + start * frame.ev;
    const root = kRectangle(origin, u, face.n, gap, gap + frame.root, face.t - min(face.t, d.minWall / millimeter), face.t);
    const supports = kJointSupportProfiles(root, origin, frame.x, frame.y, d.connectionSide == KConnectionSide.EXTERIOR ? -face.n : face.n, left, right,
        frame.height, top, frame.height - frame.halfY, d.endWall / millimeter, d.endClearance / millimeter,
        normalize(cross(frame.x, frame.y)));
    var pieces = [raw];
    for (var i = 0; i < size(supports); i += 1)
    {
        const supportId = id + ("support" ~ i);
        kExtrudePoly(context, supportId, supports[i], frame.ev, length);
        pieces = append(pieces, qCreatedBy(supportId + "ext", EntityType.BODY));
    }
    const body = kJoinBodies(context, id + "union", pieces);
    if (size(evaluateQuery(context, body)) != 1)
        throw regenError("A connection mount is disconnected.");
    kMoveFromReference(context, id + "mapped", body, faces[owner]);
    if (!kHasVolumeContact(context, body, panels[owner]))
        throw regenError("A connection misses its owning panel. Change placement or enlarge the panel.");
    return { "body" : body, "owner" : owner };
}

function kRevolvedCone(context is Context, id is Id, origin is Vector, axis is Vector, outerRadius is number, innerRadius is number, depth is number)
{
    const x = normalize(abs(axis[0]) < 0.9 ? cross(axis, vector(1, 0, 0)) : cross(axis, vector(0, 1, 0)));
    const sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(origin * millimeter, cross(x, axis), x) });
    const pts = [vector(0, 0), vector(outerRadius, 0), vector(innerRadius, depth), vector(0, depth)];
    for (var i = 0; i < 4; i += 1)
        skLineSegment(sk, "edge" ~ i, { "start" : pts[i] * millimeter, "end" : pts[(i + 1) % 4] * millimeter });
    skSolve(sk);
    opRevolve(context, id + "rev", { "entities" : qSketchRegion(id + "sk"), "axis" : line(origin * millimeter, axis), "angleForward" : 360 * degree });
    opDeleteBodies(context, id + "del", { "entities" : qCreatedBy(id + "sk", EntityType.BODY) });
}

function kPrintedPin(context is Context, id is Id, origin is Vector, axis is Vector, diameter is number, length is number, wall is number, clearance is number, d is map) returns map
{
    const head = wall;
    kCylinder(context, id + "head", origin - head * axis, axis, diameter / 2 + wall, head + 0.05);
    kCylinder(context, id + "shaft", origin, axis, diameter / 2, length);
    if (d.endPinLead > 0 * millimeter)
    {
        if (d.endPinLead / millimeter >= min(diameter / 4, wall / 2))
            throw regenError("Pin entry chamfer is too large for the shaft/head dimensions.", ["endPinLead", "endPinD"]);
        opChamfer(context, id + "entry", { "entities" : qCapEntity(id + "shaft" + "ext", CapType.END, EntityType.EDGE),
            "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : d.endPinLead, "tangentPropagation" : false });
    }
    const pin = kJoinBodies(context, id + "union", [qBodyType(qCreatedBy(id, EntityType.BODY), BodyType.SOLID)]);
    const crossAxis = normalize(abs(axis[0]) < 0.9 ? cross(axis, vector(1, 0, 0)) : cross(axis, vector(0, 1, 0)));
    const keeperD = max(0.8, d.minHinge / millimeter * 2);
    if (diameter < keeperD + 2 * d.minWall / millimeter)
        throw regenError("The pin cannot retain enough wall around its keeper hole. Increase printed pin diameter.", ["endPinD"]);
    kCircleCut(context, id + "keeper", pin, origin + (length - wall - keeperD / 2) * axis - diameter * crossAxis,
        crossAxis, keeperD / 2, 2 * diameter);
    kNameBodies(context, pin, "ASSEMBLY_PIN__head_and_keeper_hole", kRoleColor(d, "solid"), d);
    return { "body" : pin, "axis" : axis };
}

function kClevisPair(context is Context, id is Id, cr is map, faces is array, gaps is array, panels is array, kind is KSeamConnection, d is map) returns map
{
    const c = d.endClearance / millimeter;
    const wall = d.endWall / millimeter;
    const width = d.endWidth / millimeter;
    const diameter = (kind == KSeamConnection.BOLT ? d.endFastenerD : d.endPinD) / millimeter;
    const fingers = kind == KSeamConnection.FINGER ? d.endFingers : 3;
    const lug = (width - (fingers - 1) * c) / fingers;
    const bore = diameter / 2 + c;
    const radius = max(bore + wall, kind == KSeamConnection.BOLT && d.endCountersink ? d.endHeadD / millimeter / 2 + wall : 0);
    const pinExtra = kind == KSeamConnection.BOLT ? 0 : 2 * wall + max(0.8, 2 * d.minHinge / millimeter);
    if (fingers % 2 == 0 || lug < d.minWall / millimeter || kind == KSeamConnection.BOLT && d.endCountersink &&
        (lug < d.endHeadDepth / millimeter + d.minWall / millimeter || d.endHeadD <= d.endFastenerD + 2 * d.endClearance))
        throw regenError("Finger/lug width or countersink ligament is too small. Use an odd finger count, increase connection width or reduce head depth.", ["endFingers", "endWidth", "endHeadDepth"]);
    const frame = kMechanicalFrame(cr, faces, gaps, d, width + pinExtra + 2 * wall + 2 * c, -radius - wall, radius + wall, radius);
    var parts = [];
    var pins = [];
    for (var station = 0; station < size(frame.stations); station += 1)
    {
        const start = frame.stations[station] - width / 2;
        for (var finger = 0; finger < fingers; finger += 1)
        {
            const side = finger % 2;
            const owner = side == 0 ? cr.a : cr.b;
            const offset = start + finger * (lug + c);
            const origin = frame.p0 + offset * frame.ev + frame.height * frame.y;
            const item = id + ("station" ~ station) + ("finger" ~ finger);
            if (kind == KSeamConnection.FINGER)
                kExtrudeRounded(context, item + "lug", kRectangle(origin, frame.x, frame.y, -radius, radius, -radius, radius), frame.ev, lug, d.endRootR / millimeter);
            else
                kCylinder(context, item + "lug", origin, frame.ev, radius, lug);
            var mounted = kMountPart(context, item + "mount", qCreatedBy(item + "lug" + "ext", EntityType.BODY), frame, side, offset, lug,
                side == 0 ? -radius - wall : radius - 0.05, side == 0 ? -radius + 0.05 : radius + wall,
                radius, owner, faces, panels, d);
            parts = append(parts, mounted);
        }
    }
    const firstStart = frame.stations[0] - width / 2;
    const boreDepth = frame.stations[size(frame.stations) - 1] - frame.stations[0] + width;
    const referenceOrigin = frame.p0 + firstStart * frame.ev + frame.height * frame.y;
    // All knuckles on one owner share an axis: one bore tool per side, even
    // for several stations, instead of a sketch/extrusion/cut for every lug.
    for (var side = 0; side < 2; side += 1)
    {
        const owner = side == 0 ? cr.a : cr.b;
        var targets = [];
        for (var part in parts)
            if (part.owner == owner)
                targets = append(targets, part.body);
        const origin = kReferencePoint(faces[owner], referenceOrigin);
        const axis = normalize(kReferencePoint(faces[owner], referenceOrigin + frame.ev) - origin);
        kCircleCut(context, id + ("boreSide" ~ side), qUnion(targets), origin, axis, bore, boreDepth);
    }
    if (kind == KSeamConnection.BOLT && d.endCountersink)
    {
        const origin = kReferencePoint(faces[cr.a], referenceOrigin);
        const axis = normalize(kReferencePoint(faces[cr.a], referenceOrigin + frame.ev) - origin);
        kRevolvedCone(context, id + "sink", origin - 0.05 * axis, axis, d.endHeadD / millimeter / 2, bore, d.endHeadDepth / millimeter + 0.05);
        kSubtract(context, id + "sinkCut", parts[0].body, qCreatedBy(id + "sink" + "rev", EntityType.BODY), false);
    }
    for (var part in parts)
        if (size(evaluateQuery(context, part.body)) != 1)
            throw regenError("A bore splits the connection reinforcement.");
    if (kind != KSeamConnection.BOLT)
    {
        const first = frame.stations[0] - width / 2 - c;
        const length = frame.stations[size(frame.stations) - 1] - frame.stations[0] + width + 2 * c + pinExtra;
        const pinOrigin = frame.p0 + first * frame.ev + frame.height * frame.y;
        const pin = kPrintedPin(context, id + "assemblyPin", pinOrigin, frame.ev, diameter, length, wall, c, d);
        kNameBodies(context, pin.body, "ASSEMBLY_PIN__interface_" ~ cr.a ~ "_" ~ cr.b, kRoleColor(d, "solid"), d);
        pins = append(pins, pin);
    }
    return { "parts" : parts, "pins" : pins };
}

function kWindow(context is Context, id is Id, origin is Vector, x is Vector, y is Vector, z is Vector,
                 width is number, height is number, wall is number, clearance is number) returns Query
{
    const outer = kRectangle(origin, y, z, -height / 2 - wall, height / 2 + wall, -width / 2 - wall, width / 2 + wall);
    kExtrudeRounded(context, id + "outer", outer, x, wall, min(0.2, wall / 4));
    kExtrudeRounded(context, id + "opening", kRectangle(origin - 0.1 * x, y, z, -height / 2, height / 2, -width / 2, width / 2), x, wall + 0.2, min(0.15, clearance / 2));
    const body = qCreatedBy(id + "outer" + "ext", EntityType.BODY);
    kSubtract(context, id + "cut", body, qCreatedBy(id + "opening" + "ext", EntityType.BODY), false);
    return body;
}

function kSnapPair(context is Context, id is Id, cr is map, faces is array, gaps is array, panels is array, d is map) returns map
{
    const c = d.endClearance / millimeter;
    const wall = d.endWall / millimeter;
    const t = d.endThickness / millimeter;
    const reach = d.endReach / millimeter;
    const engagement = d.endHookDepth / millimeter;
    const width = d.endWidth / millimeter;
    const radius = min(d.endRootR / millimeter, min(t / 4, engagement / 4));
    if (engagement <= c + 0.2 || 1.5 * t * engagement / (reach * reach) > 0.04)
        throw regenError("Snap engagement is too small for clearance or its beam is too short/thick. Increase free spring length or reduce engagement/thickness. Material fatigue still needs a coupon.", ["endHookDepth", "endReach", "endThickness"]);
    const frame = kMechanicalFrame(cr, faces, gaps, d, width + 2 * wall + 2 * c, -reach - wall, 2 * wall, t / 2 + engagement + wall + c);
    var parts = [];
    for (var station = 0; station < size(frame.stations); station += 1)
    {
        const middle = frame.p0 + frame.stations[station] * frame.ev + frame.height * frame.y;
        const start = frame.stations[station] - width / 2;
        const item = id + ("station" ~ station);
        const tooth = wall + c;
        var hook = [];
        for (var xy in [vector(-reach - 0.05, -t / 2), vector(tooth + engagement, -t / 2), vector(tooth + engagement + wall, 0),
            vector(tooth + engagement, t / 2 + engagement), vector(tooth, t / 2 + engagement), vector(tooth, t / 2), vector(-reach - 0.05, t / 2)])
            hook = append(hook, middle - width / 2 * frame.ev + xy[0] * frame.x + xy[1] * frame.y);
        kExtrudeRounded(context, item + "hook", hook, frame.ev, width, radius);
        parts = append(parts, kMountPart(context, item + "maleMount", qCreatedBy(item + "hook" + "ext", EntityType.BODY), frame, 0, start, width,
            -reach - wall, -reach, t / 2, cr.a, faces, panels, d));
        const loop = kWindow(context, item + "receiver", middle - engagement / 2 * frame.y, frame.x, frame.y, frame.ev, width + 2 * c, t + engagement + 2 * c, wall, c);
        parts = append(parts, kMountPart(context, item + "femaleMount", loop, frame, 1, start - c - wall, width + 2 * c + 2 * wall,
            wall - 0.05, 2 * wall, -t / 2 - engagement - c - wall / 2, cr.b, faces, panels, d));
    }
    return { "parts" : parts, "pins" : [] };
}

function kStrapPair(context is Context, id is Id, cr is map, faces is array, gaps is array, panels is array, d is map) returns map
{
    const c = d.endClearance / millimeter;
    const wall = d.endWall / millimeter;
    const t = d.endThickness / millimeter;
    const width = d.endWidth / millimeter;
    const postD = max(2.4, 2 * d.minWall / millimeter + 0.8);
    const holeR = postD / 2 + c;
    const headR = postD / 2 + wall / 2;
    const pitch = d.strapPitch / millimeter;
    const buttonX = 2 * wall + headR;
    const firstHole = buttonX - (d.strapPosition - 1) * pitch;
    const lastHole = firstHole + (d.strapPositions - 1) * pitch;
    const left = min(-d.endReach / millimeter, firstHole - holeR - wall);
    const right = lastHole + holeR + wall;
    if (d.strapPosition > d.strapPositions || pitch < 2 * holeR + d.minWall / millimeter || width < 2 * holeR + 2 * d.minWall / millimeter || headR <= holeR + 0.1)
        throw regenError("Strap positions, pitch, width or button retention do not fit. Increase strap pitch/width or reduce clearance.", ["strapPosition", "strapPitch", "endWidth", "endClearance"]);
    const frame = kMechanicalFrame(cr, faces, gaps, d, width + 2 * c + 2 * wall, left - wall, right + wall, t + 2 * wall + c);
    var parts = [];
    for (var station = 0; station < size(frame.stations); station += 1)
    {
        const middle = frame.p0 + frame.stations[station] * frame.ev + frame.height * frame.y;
        const start = frame.stations[station] - width / 2;
        const item = id + ("station" ~ station);
        kExtrudeRounded(context, item + "strap", kRectangle(middle - t / 2 * frame.y, frame.x, frame.ev, left, right, -width / 2, width / 2), frame.y, t, min(d.endRootR / millimeter, t / 4));
        var strap = kMountPart(context, item + "strapMount", qCreatedBy(item + "strap" + "ext", EntityType.BODY), frame, 0, start, width,
            left - wall, left + 0.05, t / 2, cr.a, faces, panels, d);
        var holes = [];
        for (var h = 0; h < d.strapPositions; h += 1)
            holes = append(holes, { "center" : kReferencePoint(faces[cr.a], middle + (firstHole + h * pitch) * frame.x - (t / 2 + 0.1) * frame.y), "radius" : holeR });
        const mappedY = normalize(kReferencePoint(faces[cr.a], middle + frame.y) - kReferencePoint(faces[cr.a], middle));
        kCircleBatch(context, item + "strapHoles", holes[0].center, mappedY, holes, t + 0.2);
        kSubtract(context, item + "strapCut", strap.body, qCreatedBy(item + "strapHoles" + "ext", EntityType.BODY), false);
        parts = append(parts, strap);
        const loop = kWindow(context, item + "loop", middle, frame.x, frame.y, frame.ev, width + 2 * c, t + 2 * c, wall, c);
        const platform = kRectangle(middle - (t / 2 + c + wall) * frame.y, frame.x, frame.ev, wall - 0.05, buttonX + headR + wall, -width / 2 - c - wall, width / 2 + c + wall);
        kExtrudePoly(context, item + "buttonBase", platform, frame.y, wall);
        const postBase = middle + buttonX * frame.x - (t / 2 + c + 0.05) * frame.y;
        kCylinder(context, item + "post", postBase, frame.y, postD / 2, t + 2 * c + 0.1);
        kCylinder(context, item + "head", middle + buttonX * frame.x + (t / 2 + c) * frame.y, frame.y, headR, wall);
        const receiver = kJoinBodies(context, item + "receiverUnion", [loop, qCreatedBy(item + "buttonBase" + "ext", EntityType.BODY), qCreatedBy(item + "post" + "ext", EntityType.BODY), qCreatedBy(item + "head" + "ext", EntityType.BODY)]);
        parts = append(parts, kMountPart(context, item + "loopMount", receiver, frame, 1, start - c - wall, width + 2 * c + 2 * wall,
            buttonX + headR + wall - 0.05, buttonX + headR + 2 * wall, -t / 2 - c, cr.b, faces, panels, d));
    }
    return { "parts" : parts, "pins" : [] };
}

function kBayonetPair(context is Context, id is Id, cr is map, faces is array, gaps is array, panels is array, d is map) returns map
{
    const c = d.endClearance / millimeter;
    const wall = d.endWall / millimeter;
    const neckR = d.endPinD / millimeter / 2;
    const headR = neckR + wall;
    const shift = max(d.endWidth / millimeter / 2, 2 * headR + wall);
    const halfX = headR + c + wall;
    const z0 = -shift - headR - c - wall;
    const z1 = headR + c + wall;
    const frame = kMechanicalFrame(cr, faces, gaps, d, z1 - z0 + 2 * c, -halfX - wall, halfX + wall, 2 * wall + c);
    var parts = [];
    for (var station = 0; station < size(frame.stations); station += 1)
    {
        const centerS = frame.stations[station] - (z0 + z1) / 2;
        const base = frame.p0 + centerS * frame.ev + frame.height * frame.y;
        const item = id + ("station" ~ station);
        kExtrudeRounded(context, item + "tongue", kRectangle(base - (wall + c) * frame.y, frame.x, frame.ev, -halfX - wall, neckR + wall, -headR - wall, headR + wall), frame.y, wall, d.endRootR / millimeter);
        kCylinder(context, item + "stud", base - (c + 0.05) * frame.y, frame.y, neckR, wall + 2 * c + 0.1);
        kCylinder(context, item + "head", base + (wall + c) * frame.y, frame.y, headR, wall);
        const male = kJoinBodies(context, item + "maleUnion", [qCreatedBy(item + "tongue" + "ext", EntityType.BODY), qCreatedBy(item + "stud" + "ext", EntityType.BODY), qCreatedBy(item + "head" + "ext", EntityType.BODY)]);
        parts = append(parts, kMountPart(context, item + "maleMount", male, frame, 0, centerS - headR - wall, 2 * (headR + wall),
            -halfX - wall, -halfX + 0.05, -c, cr.a, faces, panels, d));
        kExtrudeRounded(context, item + "plate", kRectangle(base, frame.x, frame.ev, -halfX, halfX, z0, z1), frame.y, wall, d.endRootR / millimeter);
        var female = kMountPart(context, item + "femaleMount", qCreatedBy(item + "plate" + "ext", EntityType.BODY), frame, 1, centerS + z0, z1 - z0,
            halfX - 0.05, halfX + wall, wall, cr.b, faces, panels, d);
        const owner = faces[cr.b];
        const mappedBase = kReferencePoint(owner, base);
        const mappedY = normalize(kReferencePoint(owner, base + frame.y) - mappedBase);
        const mappedX = normalize(kReferencePoint(owner, base + frame.x) - mappedBase);
        const mappedZ = normalize(kReferencePoint(owner, base + frame.ev) - mappedBase);
        kCylinder(context, item + "entry", mappedBase - shift * mappedZ - 0.1 * mappedY, mappedY, headR + c, wall + 0.2);
        kExtrudeRounded(context, item + "slot", kRectangle(mappedBase - 0.1 * mappedY, mappedX, mappedZ, -neckR - c, neckR + c, -shift, neckR + c), mappedY, wall + 0.2, min(0.15, c / 2));
        kSubtract(context, item + "opening", female.body, qUnion([qCreatedBy(item + "entry" + "ext", EntityType.BODY), qCreatedBy(item + "slot" + "ext", EntityType.BODY)]), false);
        // Integral side detents narrow the return path. Spread the slotted
        // receiver sides to release; their elastic response needs calibration.
        var detents = [];
        const nib = min(0.4, wall / 3);
        for (var sign in [-1, 1])
        {
            const detentId = item + (sign < 0 ? "detentLeft" : "detentRight");
            const x0 = sign < 0 ? -neckR - c - wall / 2 : neckR + c - nib;
            const x1 = sign < 0 ? -neckR - c + nib : neckR + c + wall / 2;
            kExtrudeRounded(context, detentId, kRectangle(mappedBase, mappedX, mappedZ, x0, x1, -neckR - c - wall, -neckR - c), mappedY, wall, min(0.15, nib / 3));
            detents = append(detents, qCreatedBy(detentId + "ext", EntityType.BODY));
        }
        female.body = kJoinBodies(context, item + "detentUnion", concatenateArrays([[female.body], detents]));
        parts = append(parts, female);
    }
    return { "parts" : parts, "pins" : [] };
}

function kMechanicalPair(context is Context, id is Id, cr is map, faces is array, gaps is array, panels is array, kind is KSeamConnection, d is map) returns map
{
    cr = kOrientConnection(cr, d);
    if (kind == KSeamConnection.SNAP)
        return kSnapPair(context, id, cr, faces, gaps, panels, d);
    if (kind == KSeamConnection.HOOK_SLOT)
        return kBayonetPair(context, id, cr, faces, gaps, panels, d);
    if (kind == KSeamConnection.STRAP)
        return kStrapPair(context, id, cr, faces, gaps, panels, d);
    return kClevisPair(context, id, cr, faces, gaps, panels, kind, d);
}

function kEndValidation(d is map)
{
    const mechanical = d.seamConnection != KSeamConnection.OPEN && d.seamConnection != KSeamConnection.LACING && d.seamConnection != KSeamConnection.DOVETAIL ||
        d.manufacturingMode == KManufacturing.MODULAR && (d.sectionConnection == KSectionConnection.SNAP || d.sectionConnection == KSectionConnection.TAB_SLOT || d.sectionConnection == KSectionConnection.PIN_SOCKET);
    if (mechanical && (d.endWall < d.minWall || d.endThickness < d.minWall || d.endRootR > d.endThickness / 3))
        throw regenError("Connection walls/springs must meet minimum printable wall; root radius cannot exceed one-third of spring thickness.", ["endWall", "endThickness", "endRootR"]);
}

function kPlacePins(context is Context, id is Id, pins is array, panels is Query, d is map)
{
    const bounds = evBox3d(context, { "topology" : panels, "tight" : false });
    var cursor = bounds.maxCorner[0] / millimeter + 10;
    for (var i = 0; i < size(pins); i += 1)
    {
        const pin = pins[i].body;
        const axis = pins[i].axis;
        const rotation = rotationMatrix3d(axis, vector(0, 0, 1));
        opTransform(context, id + ("orient" ~ i), { "bodies" : pin, "transform" : transform(rotation, vector(0, 0, 0) * millimeter) });
        const box3 = evBox3d(context, { "topology" : pin, "tight" : true });
        const move = vector(cursor - box3.minCorner[0] / millimeter, -box3.minCorner[1] / millimeter, -box3.minCorner[2] / millimeter) * millimeter;
        opTransform(context, id + ("place" ~ i), { "bodies" : pin, "transform" : transform(move) });
        cursor += (box3.maxCorner[0] - box3.minCorner[0]) / millimeter + 5;
    }
}

function kConnectionCoupon(context is Context, id is Id, d is map)
{
    if (d.panelT < d.minWall)
        throw regenError("Coupon panels must meet the minimum printable wall.", ["panelT", "minWall"]);
    const length = max(60, d.endCount * (d.endWidth / millimeter + 12));
    const width = max(30, d.endReach / millimeter + d.strapPositions * d.strapPitch / millimeter + 10);
    const pts = [vector(-width, 0, 0), vector(0, 0, 0), vector(0, length, 0), vector(-width, length, 0), vector(width, 0, 0), vector(width, length, 0)];
    var faces = [kFace([0, 1, 2, 3], pts, d.panelT / millimeter, vector(0, 0, 10), 0, 0, false),
        kFace([1, 4, 5, 2], pts, d.panelT / millimeter, vector(0, 0, 10), 0, 2 * d.sides - 1, false)];
    const cr = { "a" : 0, "b" : 1, "ia" : 1, "ib" : 3 };
    const gaps = [[0, 0.8, 0, 0], [0, 0, 0, 0.8]];
    const spacing = 2 * width + 20;
    faces[1].pts = kShiftPoints(faces[1].pts, vector(spacing, 0, 0));
    faces[1].c = kCentroid(faces[1].pts);
    for (var i = 0; i < 2; i += 1)
    {
        faces[i].netPts = faces[i].pts;
        faces[i].holeBelow = d.connectionSide == KConnectionSide.EXTERIOR && !d.projectEyeletTabs ? d.eyeletCollarHeight / millimeter : 0;
    }
    var panels = [];
    for (var i = 0; i < 2; i += 1)
    {
        const partId = id + ("couponPanel" ~ i);
        kExtrudePoly(context, partId, kInset(faces[i].pts, gaps[i], faces[i].c), faces[i].n, faces[i].t);
        panels = append(panels, qCreatedBy(partId + "ext", EntityType.BODY));
    }
    var parts = [];
    var pins = [];
    if (d.seamConnection == KSeamConnection.DOVETAIL)
        parts = kDovetailPair(context, id + "couponJoint", cr, faces, gaps, panels, [[], []], d);
    else if (d.seamConnection == KSeamConnection.LACING)
    {
        const peer = { "face" : faces[1], "edge" : 3, "gaps" : gaps[1] };
        const rowA = kEyeletPair(faces[0], 1, gaps[0], peer, true, d);
        const rowB = kEyeletPair(faces[1], 3, gaps[1], { "face" : faces[0], "edge" : 1, "gaps" : gaps[0] }, false,
            mergeMaps(d, { "eyeletSpacingMode" : KEyeletSpacing.MANUAL, "connectionHolePitch" : rowA.pitch * millimeter }));
        for (var i = 0; i < 2; i += 1)
        {
            const eyeletId = id + ("couponEyelets" ~ i);
            const holes = kEyelets(context, eyeletId, faces[i], i == 0 ? 1 : 3, gaps[i], i == 0 ? rowA : rowB, d);
            panels[i] = kJoinBodies(context, eyeletId + "union", [panels[i], qBodyType(qCreatedBy(eyeletId, EntityType.BODY), BodyType.SOLID)]);
            var circles = [];
            for (var hole in holes)
                circles = append(circles, { "center" : hole.center, "radius" : d.seamEyeletHoleD / millimeter / 2 });
            kBatchCut(context, eyeletId + "holes", panels[i], faces[i], circles, faces[i].t + d.eyeletCollarHeight / millimeter);
        }
    }
    else
    {
        const pair = kMechanicalPair(context, id + "couponJoint", cr, faces, gaps, panels, d.seamConnection, d);
        parts = pair.parts;
        pins = pair.pins;
    }
    for (var i = 0; i < size(parts); i += 1)
    {
        const part = parts[i];
        panels[part.owner] = kJoinBodies(context, id + ("couponOwner" ~ i), [panels[part.owner], part.body]);
    }
    if (kHasVolumeContact(context, panels[0], panels[1]))
        throw regenError("The separated coupon pieces collide. Increase coupon spacing.");
    for (var i = 0; i < 2; i += 1)
    {
        if (size(evaluateQuery(context, panels[i])) != 1)
            throw regenError("A coupon panel or connection is disconnected.");
        kNameBodies(context, panels[i], i == 0 ? "COUPON_A" : "COUPON_B", kRoleColor(d, "solid"), d);
    }
    kPrintPose(context, id + "couponPrintPose", qUnion(panels), qUnion(panels), d);
    if (size(pins) > 0)
        kPlacePins(context, id + "couponPins", pins, qUnion(panels), d);
}

function kOrientConnection(cr is map, d is map) returns map
{
    return d.swapEndSides ? { "a" : cr.b, "b" : cr.a, "ia" : cr.ib, "ib" : cr.ia } : cr;
}

// Creation queries are live: descendants created later can enter qCreatedBy.
// Capture the current solid identities BEFORE making any subtraction tool.
function kSolidSnapshot(context is Context, bodies is Query) returns Query
{
    return qUnion(evaluateQuery(context, qBodyType(bodies, BodyType.SOLID)));
}

function kSubtract(context is Context, id is Id, targets is Query, tools is Query, keepTools is boolean)
{
    const targetBodies = kSolidSnapshot(context, targets);
    const toolBodies = kSolidSnapshot(context, tools);
    if (size(evaluateQuery(context, targetBodies)) == 0 || size(evaluateQuery(context, toolBodies)) == 0)
        throw regenError("Subtraction has no solid target or tool. Check the connection/cutter geometry.");
    if (size(evaluateQuery(context, qIntersection([targetBodies, toolBodies]))) > 0)
        throw regenError("A subtraction tool is also a target. The operation's ownership queries overlap.");
    opBoolean(context, id, { "targets" : targetBodies, "tools" : toolBodies,
        "operationType" : BooleanOperationType.SUBTRACTION, "keepTools" : keepTools });
}

function kAnchor(context is Context, id is Id, face is map, keepouts is array, base is Vector, ev is Vector,
                 u is Vector, gap is number, outer is boolean, webT is number, panel is Query, d is map)
{
    const mm = millimeter;
    const headR = d.anchorHeadD / mm / 2;
    const shaftR = d.anchorShaftD / mm / 2;
    const headT = d.anchorHeadH / mm;
    const embed = d.anchorEngagement / mm;
    const center = base + (gap + embed) * u;
    const envelope = headR * (d.anchorProfile == KAnchorProfile.BEAM_KEY ? sqrt(2) : 1);
    for (var hole in keepouts)
        if (norm(center - hole.center) < hole.radius + envelope + d.anchorLigament / mm)
            throw regenError("An anchor pocket reaches a lacing, ventilation or end-plate hole. Reduce holes or change anchor spacing.", ["ventD", "holeD", "seamEyeletDepth", "anchorCount"]);
    const beamOrigin = base + (outer ? 0 : face.t - webT) * face.n;
    const beam = kRectangle(beamOrigin, ev, u, -d.anchorBeamW / mm / 2, d.anchorBeamW / mm / 2,
                            gap + d.overlap / mm / 2, gap + embed);
    kExtrudePoly(context, id + "beam", beam, face.n, webT);
    if (d.anchorProfile == KAnchorProfile.RIVET)
    {
        kCylinder(context, id + "shaft", center, face.n, shaftR, face.t);
        kCylinder(context, id + "outerHead", center, face.n, headR, headT);
        kCylinder(context, id + "innerHead", center + (face.t - headT) * face.n, face.n, headR, headT);
    }
    else
    {
        kExtrudePoly(context, id + "shaft", kRectangle(center, ev, u, -shaftR, shaftR, -shaftR, shaftR), face.n, face.t);
        const head = kRectangle(center, ev, u, -headR, headR, -headR, headR);
        kExtrudePoly(context, id + "outerHead", head, face.n, headT);
        var inner = [];
        for (var p in head)
            inner = append(inner, p + (face.t - headT) * face.n);
        kExtrudePoly(context, id + "innerHead", inner, face.n, headT);
    }
    if (!kHasVolumeContact(context, qCreatedBy(id + "shaft" + "ext", EntityType.BODY), panel))
        throw regenError("An anchor shaft does not pass through its intended panel.");
}


function kClipAnchor(interval is array, face is map, gaps is array, origin is Vector, ev is Vector,
                     offset is Vector, radius is number) returns array
{
    for (var e = 0; e < size(face.pts); e += 1)
    {
        const u = kEdgeInward(face.pts, e, face.c);
        const need = gaps[e] + radius - dot(origin + offset - face.pts[e], u);
        const slope = dot(ev, u);
        if (abs(slope) < 1e-9)
        {
            if (need > 1e-6)
                throw regenError("A connection footprint does not fit its panel. Increase inset or panel size, or reduce the anchor/boss width.", ["anchorEngagement", "anchorHeadD", "seamEyeletDepth", "seamEyeletW"]);
        }
        else if (slope > 0)
            interval[0] = max(interval[0], need / slope);
        else
            interval[1] = min(interval[1], need / slope);
    }
    return interval;
}


// Connectivity of the designed material assembly is checked as a contact graph.
// This avoids making a scratch union/copy of every multi-material body.
function kValidateMaterialAssembly(context is Context, rigid is Query, flexible is Query)
{
    const bodies = evaluateQuery(context, qUnion([rigid, flexible]));
    if (size(bodies) == 0)
        throw regenError("The material assembly contains no solids.");
    var bounds = [];
    for (var body in bodies)
        bounds = append(bounds, kBodyBounds(context, body));
    var reached = makeArray(size(bodies), false);
    reached[0] = true;
    var queue = [0];
    var queueCursor = 0;
    while (queueCursor < size(queue))
    {
        const a = queue[queueCursor];
        queueCursor += 1;
        for (var b = 0; b < size(bodies); b += 1)
            if (!reached[b] && kBoundsOverlap(bounds[a], bounds[b]) &&
                size(evCollision(context, { "tools" : bodies[a], "targets" : bodies[b] })) > 0)
            {
                reached[b] = true;
                queue = append(queue, b);
            }
    }
    if (size(queue) != size(bodies))
        throw regenError("The rigid/TPU contact graph is disconnected. A selected hinge or anchor misses its panel.");
}

function kTransformPoints(points is array, placement is Transform) returns array
{
    var out = [];
    for (var point in points)
        out = append(out, placement * (point * millimeter) / millimeter);
    return out;
}

// Orient the entire net together; never flip TPU or modifier components alone.
// Pins are laid out afterward. Only printable bodies set the bed height;
// modifier allowance may extend outside them without making the print float.
function kPrintPose(context is Context, id is Id, solids is Query, bedBodies is Query, d is map) returns map
{
    const flip = d.netBuildFace == KNetBuildFace.OUTER_UP ||
        (d.netBuildFace == KNetBuildFace.AUTO && d.connectionSide == KConnectionSide.EXTERIOR);
    var placement = flip ? toWorld(coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, -1))) : transform(vector(0, 0, 0) * millimeter);
    if (flip)
        opTransform(context, id + "face", { "bodies" : solids, "transform" : placement });
    const bounds = evBox3d(context, { "topology" : bedBodies, "tight" : true });
    const lift = -bounds.minCorner[2];
    const bedShift = -bounds.minCorner;
    if (norm(bedShift) > 1e-8 * millimeter)
    {
        const shift = transform(bedShift);
        opTransform(context, id + "bed", { "bodies" : solids, "transform" : shift });
        placement = shift * placement;
    }
    return { "transform" : placement, "top" : (bounds.maxCorner[2] + lift) / millimeter };
}
