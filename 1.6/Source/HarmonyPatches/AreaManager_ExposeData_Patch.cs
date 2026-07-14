using System.Linq;
using HarmonyLib;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(AreaManager), nameof(AreaManager.ExposeData))]
internal static class AreaManager_ExposeData_Patch
{
	internal static void Postfix(AreaManager __instance)
	{
		if (Scribe.mode != LoadSaveMode.PostLoadInit)
			return;
		__instance.AllAreas.AddRange(DefDatabase<RoofDef>.AllDefs
			.Where(def =>
				def.HasModExtension<BuildableRoofModExtension>() && __instance.AllAreas.OfType<Area_BuildCustomRoof>()
					.All(area => area.roofDef != def)).Select(def => new Area_BuildCustomRoof(def, __instance)));
	}
}