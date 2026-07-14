using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(Graphic_Shadow), nameof(Graphic_Shadow.DrawWorker))]
internal static class Graphic_Shadow_DrawWorker_Patch
{
	internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions,
		ILGenerator ilGenerator)
	{
		CodeMatcher codeMatcher = new(instructions, ilGenerator);
		codeMatcher.MatchStartForward(
			CodeMatch.LoadsField(AccessTools.Field(typeof(Map), nameof(Map.roofGrid)))
		);
		codeMatcher.DeclareLocal(typeof(RoofGrid), out LocalBuilder roofGridVariable);
		codeMatcher.InsertAfter(
			new CodeInstruction(OpCodes.Dup),
			CodeInstruction.StoreLocal(roofGridVariable.LocalIndex)
		);
		codeMatcher.MatchStartForward(
			CodeMatch.Calls(AccessTools.Method(typeof(IntVec3Utility), nameof(IntVec3Utility.ToIntVec3)))
		);
		codeMatcher.DeclareLocal(typeof(IntVec3), out LocalBuilder positionVariable);
		codeMatcher.InsertAfter(
			new CodeInstruction(OpCodes.Dup),
			CodeInstruction.StoreLocal(positionVariable.LocalIndex)
		);
		codeMatcher.MatchEndForward(
			CodeMatch.Calls(AccessTools.Method(typeof(RoofGrid), nameof(RoofGrid.Roofed), [typeof(IntVec3)])),
			new CodeMatch(OpCodes.Brtrue_S)
		);
		Label labelEnd = (Label)codeMatcher.Operand;
		codeMatcher.Instruction.opcode = OpCodes.Brfalse;
		codeMatcher.Instruction.operand = codeMatcher.InstructionAt(1).labels[0];
		codeMatcher.InsertAfter(
			CodeInstruction.LoadLocal(roofGridVariable.LocalIndex),
			CodeInstruction.LoadLocal(positionVariable.LocalIndex),
			new CodeInstruction(OpCodes.Call,
				AccessTools.Method(typeof(RoofGrid), nameof(RoofGrid.RoofAt), [typeof(IntVec3)])),
			CodeInstruction.Call(typeof(Graphic_Shadow_DrawWorker_Patch), nameof(DrawShadows)),
			new CodeInstruction(OpCodes.Brfalse, labelEnd)
		);
		return codeMatcher.InstructionEnumeration();
	}

	private static bool DrawShadows(RoofDef def)
	{
		return def.GetModExtension<RoofModExtension>()?.drawShadows ?? false;
	}
}