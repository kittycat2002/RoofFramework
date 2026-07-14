using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch]
internal static class Designator_CancelOrDeconstruct_CanDesignateThing_Patch
{
	internal static IEnumerable<MethodBase> TargetMethods()
	{
		yield return AccessTools.Method(typeof(Designator_Deconstruct),
			nameof(Designator_Deconstruct.CanDesignateThing));
		yield return AccessTools.Method(typeof(Designator_Cancel), nameof(Designator_Cancel.CanDesignateThing));
	}

	internal static bool Prefix(ref AcceptanceReport __result, Thing t)
	{
		if (t is not (Frame_CustomRoof or Blueprint_CustomRoof)) return true;
		__result = false;
		return false;
	}
}