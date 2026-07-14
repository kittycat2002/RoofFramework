using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(ShipLandingArea), nameof(ShipLandingArea.RecalculateBlockingThing))]
internal static class ShipLandingArea_RecalculateBlockingThing_Patch
{
	internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions,
		ILGenerator ilGenerator)
	{
		CodeMatcher codeMatcher = new(instructions, ilGenerator);
		codeMatcher.MatchEndForward(
			CodeMatch.Calls(AccessTools.Method(typeof(GridsUtility), nameof(GridsUtility.Roofed))),
			CodeMatch.Branches()
		);
		codeMatcher.InsertAfterAndAdvance(
			CodeInstruction.LoadLocal(1),
			CodeInstruction.LoadArgument(0),
			CodeInstruction.LoadField(typeof(ShipLandingArea), "map"),
			CodeInstruction.Call(typeof(GridsUtility), nameof(GridsUtility.GetRoof)),
			CodeInstruction.Call(typeof(ShipLandingArea_RecalculateBlockingThing_Patch), nameof(BlocksShuttles)),
			new CodeInstruction(OpCodes.Brfalse, codeMatcher.Operand)
		);
		return codeMatcher.InstructionEnumeration();
	}

	private static bool BlocksShuttles(RoofDef def)
	{
		return !def.GetModExtension<RoofModExtension>()?.skyfallerPassthrough ?? true;
	}
}