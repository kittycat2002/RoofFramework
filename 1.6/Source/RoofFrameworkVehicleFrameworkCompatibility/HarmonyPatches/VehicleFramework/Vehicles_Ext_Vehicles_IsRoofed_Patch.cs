using HarmonyLib;
using Vehicles;
using Verse;

namespace RoofFramework.HarmonyPatches.VehicleFramework;

[HarmonyPatch(typeof(Ext_Vehicles), nameof(Ext_Vehicles.IsRoofed))]
internal static class Ext_Vehicles_IsRoofed_Patch
{
	internal static bool Prefix(ref bool __result, IntVec3 cell, Map map)
	{
		if (cell.GetRoof(map)?.GetModExtension<RoofModExtension>()?.skyfallerPassthrough is null or false) return true;
		__result = false;
		return false;

	}
}