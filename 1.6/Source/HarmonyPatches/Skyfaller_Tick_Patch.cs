using HarmonyLib;
using RimWorld;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(Skyfaller), "Tick")]
internal class Skyfaller_Tick_Patch
{
	internal static void Postfix(Skyfaller __instance)
	{
		if (__instance.def.skyfaller.reversed && __instance is { ticksToImpact: >= 0, hasHitRoof: false })
		{
			__instance.HitRoof();
		}
	}
}