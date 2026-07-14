using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch]
internal static class Designator_AreaIgnoreOrNoRoof_SelectedUpdate_Patch
{
	internal static IEnumerable<MethodBase> TargetMethods()
	{
		yield return AccessTools.Method(typeof(Designator_AreaIgnoreRoof),
			nameof(Designator_AreaIgnoreRoof.SelectedUpdate));
		yield return AccessTools.Method(typeof(Designator_AreaNoRoof), nameof(Designator_AreaNoRoof.SelectedUpdate));
	}

	internal static void Postfix(Designator_AreaNoRoof __instance)
	{
		foreach (Area_BuildCustomRoof area in __instance.Map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>())
		{
			area.MarkForDraw();
		}
	}
}