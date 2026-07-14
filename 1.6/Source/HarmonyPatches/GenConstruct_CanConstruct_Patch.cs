using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(GenConstruct), nameof(GenConstruct.CanConstruct), typeof(Thing), typeof(Pawn), typeof(bool), typeof(bool), typeof(JobDef))]
internal static class GenConstruct_CanConstruct_Patch
{
	internal static bool Postfix(bool __result, Thing t, Pawn p, bool forced)
	{
		if (!__result)
			return false;
		else if (t is Frame_CustomRoof or Blueprint_CustomRoof)
		{
			if (!RoofCollapseUtility.WithinRangeOfRoofHolder(t.Position, t.Map) || !RoofCollapseUtility.ConnectedToRoofHolder(t.Position, t.Map, true))
			{
				JobFailReason.Is("RoofFramework.NoSupportingRoof".Translate());
				return false;
			}

			Thing thing = RoofUtility.FirstBlockingThing(t.Position, t.Map);
			return thing == null || RoofUtility.CanHandleBlockingThing(thing, p, forced);
		}

		return __result;
	}
}