using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(AreaManager), nameof(AreaManager.AddStartingAreas))]
internal static class AreaManager_AddStartingAreas_Patch
{
	private static List<RoofDef>? roofDefs;

	private static List<RoofDef> RoofDefs => roofDefs ??= DefDatabase<RoofDef>.AllDefs
		.Where(def => def.HasModExtension<BuildableRoofModExtension>()).ToList();

	internal static void Postfix(AreaManager __instance)
	{
		__instance.AllAreas.AddRange(RoofDefs.Select(def => new Area_BuildCustomRoof(def, __instance)));
	}
}