using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(PlaceWorker_NotUnderRoof), nameof(PlaceWorker_NotUnderRoof.AllowsPlacing))]
internal static class PlaceWorker_NotUnderRoof_AllowsPlacing_Patch
{
	internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatcher codeMatcher = new(instructions);
		codeMatcher.MatchEndForward(
			CodeMatch.Calls(AccessTools.Method(typeof(RoofGrid), nameof(RoofGrid.Roofed), [typeof(IntVec3)])),
			new CodeMatch(OpCodes.Brfalse_S)
		);
		codeMatcher.InsertAfterAndAdvance(
			CodeInstruction.LoadArgument(4),
			CodeInstruction.LoadField(typeof(Map), nameof(Map.roofGrid)),
			CodeInstruction.LoadArgument(2),
			new CodeInstruction(OpCodes.Call,
				AccessTools.Method(typeof(RoofGrid), nameof(RoofGrid.RoofAt), [typeof(IntVec3)])),
			CodeInstruction.Call(typeof(PlaceWorker_NotUnderRoof_AllowsPlacing_Patch), nameof(BlocksBuildings)),
			new CodeInstruction(OpCodes.Brfalse, codeMatcher.Operand)
		);
		codeMatcher.MatchEndForward(
			CodeMatch.Calls(AccessTools.Method(typeof(RoofGrid), nameof(RoofGrid.Roofed), [typeof(IntVec3)])),
			new CodeMatch(OpCodes.Brfalse_S)
		);
		codeMatcher.InsertAfterAndAdvance(
			CodeInstruction.LoadArgument(4),
			CodeInstruction.LoadField(typeof(Map), nameof(Map.roofGrid)),
			CodeInstruction.LoadLocal(2),
			new CodeInstruction(OpCodes.Call,
				AccessTools.Method(typeof(RoofGrid), nameof(RoofGrid.RoofAt), [typeof(IntVec3)])),
			CodeInstruction.Call(typeof(PlaceWorker_NotUnderRoof_AllowsPlacing_Patch), nameof(BlocksBuildings)),
			new CodeInstruction(OpCodes.Brfalse, codeMatcher.Operand)
		);
		return codeMatcher.InstructionEnumeration();
	}

	private static bool BlocksBuildings(RoofDef def)
	{
		return def.GetModExtension<RoofModExtension>()?.blockOutdoorsBuildings ?? true;
	}
}