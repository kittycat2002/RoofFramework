using System.Collections.Generic;
using HarmonyLib;
using RimWorld.Planet;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(MoveableAreas), nameof(MoveableArea.ExposeData))]
internal static class MoveableAreas_ExposeData_Patch
{
	internal static void Postfix(MoveableAreas __instance)
	{
		if (!Cache.gravshipAreaCache.ContainsKey(__instance))
			Cache.gravshipAreaCache[__instance] = new Dictionary<ThingDef, MoveableArea>();
		Dictionary<ThingDef, MoveableArea> dictionary = Cache.gravshipAreaCache[__instance];
		Scribe_Collections.Look(ref dictionary, "customRoofAreas", LookMode.Def, LookMode.Deep);
		Cache.gravshipAreaCache[__instance] = dictionary;
	}
}