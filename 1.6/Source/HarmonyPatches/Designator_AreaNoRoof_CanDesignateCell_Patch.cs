using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(Designator_AreaNoRoof), nameof(Designator_AreaNoRoof.CanDesignateCell))]
internal static class Designator_AreaNoRoof_CanDesignateCell_Patch
{
	internal static AcceptanceReport Postfix(AcceptanceReport __result, Designator_AreaNoRoof __instance, IntVec3 c)
	{
		if (!c.InBounds(__instance.Map) || c.Fogged(__instance.Map) || __instance.Map.areaManager.NoRoof[c])
			return __result;
		RoofDef? roofDef = __instance.Map.roofGrid.RoofAt(c);
		if (roofDef == null)
			return __result;
		RoofModExtension? extension = roofDef.GetModExtension<RoofModExtension>();
		if (extension == null || roofDef.isThickRoof && extension.canBeDeconstructed != true)
			return __result;
		return extension.canBeDeconstructed == false ? "RoofFramework.MessageRoofCannotBeDeconstructed".Translate() : true;
	}
}