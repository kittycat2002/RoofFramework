using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(SectionLayer_IndoorMask), "HideCommon")]
internal static class SectionLayer_IndoorMask_HideCommon_Patch
{
	internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatcher codeMatcher = new(instructions);
		codeMatcher.MatchEndForward(
			CodeMatch.Calls(AccessTools.Method(typeof(GridsUtility), nameof(GridsUtility.Roofed))),
			new CodeMatch(OpCodes.Brfalse_S)
		);
		codeMatcher.InsertAfter(
			CodeInstruction.LoadArgument(1),
			CodeInstruction.LoadArgument(0),
			CodeInstruction.Call(typeof(GridsUtility), nameof(GridsUtility.GetRoof)),
			CodeInstruction.Call(typeof(SectionLayer_IndoorMask_HideCommon_Patch), nameof(DrawShadows)),
			new CodeInstruction(OpCodes.Brtrue, codeMatcher.Operand)
		);
		return codeMatcher.InstructionEnumeration();
	}

	private static bool DrawShadows(RoofDef def)
	{
		return def.GetModExtension<RoofModExtension>()?.drawShadows ?? false;
	}
}