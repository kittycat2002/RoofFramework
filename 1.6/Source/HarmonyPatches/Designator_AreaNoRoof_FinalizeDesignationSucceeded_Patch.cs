using System;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(Designator_AreaNoRoof), "FinalizeDesignationSucceeded")]
internal static class Designator_AreaNoRoof_FinalizeDesignationSucceeded_Patch
{
	private static readonly IntPtr baseFinalizeDesignationSucceeded = AccessTools.Method(typeof(Designator_Cells), "FinalizeDesignationSucceeded").MethodHandle.GetFunctionPointer();

	internal static bool Prefix(Designator_AreaNoRoof __instance)
	{
		((Action)Activator.CreateInstance(typeof(Action), __instance, baseFinalizeDesignationSucceeded))();
		foreach (IntVec3 t in Designator_AreaNoRoof.justAddedCells)
		{
			foreach (Area_BuildRoof area in __instance.Map.areaManager.AllAreas.OfType<Area_BuildRoof>())
			{
				if (area is Area_BuildCustomRoof area2 && area2[t] && area2.thingDef != null)
				{
					Designator_AreaBuildCustomRoof.TryRemoveBlueprintsAndFrames(t, __instance.Map, area2.thingDef);
				}
				area[t] = false;
			}
		}

		Designator_AreaNoRoof.justAddedCells.Clear();

		return false;
	}
}