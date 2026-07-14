using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(Designator_AreaIgnoreRoof), nameof(Designator_AreaIgnoreRoof.CanDesignateCell))]
internal static class Designator_AreaIgnoreRoof_CanDesignateCell_Patch
{
	internal static AcceptanceReport Postfix(AcceptanceReport __result, Designator_AreaNoRoof __instance, IntVec3 c)
	{
		if (__result)
			return __result;
		return __instance.Map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>().Any(area => area[c]);
	}
}