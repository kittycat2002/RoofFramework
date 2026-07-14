using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(GravshipPlacementUtility), "ClearThingsAt")]
internal static class GravshipPlacementUtility_ClearThingsAt_Patch
{
	internal static void Prefix(IntVec3 cell, Map map)
	{
		foreach (Area_BuildCustomRoof area in map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>())
		{
			area[cell] = false;
		}
	}
}