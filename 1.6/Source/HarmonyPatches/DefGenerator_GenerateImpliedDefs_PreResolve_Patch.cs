using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(DefGenerator), nameof(DefGenerator.GenerateImpliedDefs_PreResolve))]
internal static class DefGenerator_GenerateImpliedDefs_PreResolve_Patch
{
	internal static void Postfix(bool hotReload)
	{
		foreach (ThingDef thingDef in
		         ThingDefGenerator_RoofFrame.ImpliedThingDefs(hotReload))
		{
			DefGenerator.AddImpliedDef(thingDef, hotReload);
		}
	}
}