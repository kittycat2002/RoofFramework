using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(GravshipPlacementUtility), "CopyAreasIntoMap")]
internal static class GravshipPlacementUtility_CopyAreasIntoMap_Patch
{
	internal static void Postfix(Gravship gravship, Map map, IntVec3 root)
	{
		if (!Cache.gravshipAreaCache.TryGetValue(gravship.areas, out Dictionary<ThingDef, MoveableArea> areaDict))
			return;
		foreach (KeyValuePair<ThingDef, MoveableArea> areaPair in areaDict)
		{
			Area_BuildCustomRoof? area = (Area_BuildCustomRoof)map.areaManager.AllAreas.FirstOrDefault(area =>
				area is Area_BuildCustomRoof roofArea && roofArea.thingDef == areaPair.Key);
			if (area == null) continue;
			foreach (IntVec3 cell in areaPair.Value.RelativeCells)
			{
				area[root + cell] = true;
			}
		}
	}
}