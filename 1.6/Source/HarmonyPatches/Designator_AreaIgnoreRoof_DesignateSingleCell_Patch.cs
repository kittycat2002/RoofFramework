using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(Designator_AreaIgnoreRoof), nameof(Designator_AreaIgnoreRoof.DesignateSingleCell))]
internal static class Designator_AreaIgnoreRoof_DesignateSingleCell_Patch
{
	internal static void Postfix(Designator_AreaNoRoof __instance, IntVec3 c)
	{
		foreach (Area_BuildCustomRoof area in __instance.Map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>())
		{
			if (area[c] && area.thingDef != null)
			{
				Designator_AreaBuildCustomRoof.TryRemoveBlueprintsAndFrames(c, __instance.Map, area.thingDef);
			}
			area[c] = false;
		}
	}
}