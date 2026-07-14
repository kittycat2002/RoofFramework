using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(SectionLayer_LightingOverlay), "GenerateLightingOverlay")]
internal static class SectionLayer_LightingOverlay_GenerateLightingOverlay_Patch
{
	internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions,
		ILGenerator ilGenerator)
	{
		CodeMatcher codeMatcher = new(instructions, ilGenerator);
		codeMatcher.MatchStartForward(
			new CodeMatch(instruction =>
				instruction.opcode == OpCodes.Stloc_S && instruction.operand is LocalBuilder { LocalIndex: 19 })
		);
		codeMatcher.DeclareLocal(typeof(int), out LocalBuilder alphaVariable);
		codeMatcher.InsertAfterAndAdvance(
			new CodeInstruction(OpCodes.Ldc_I4, 100),
			CodeInstruction.StoreLocal(alphaVariable.LocalIndex)
		);
		codeMatcher.MatchEndForward(
			CodeMatch.LoadsConstant(0),
			new CodeMatch(instruction =>
				instruction.opcode == OpCodes.Stloc_S && instruction.operand is LocalBuilder { LocalIndex: 24 })
		);
		codeMatcher.DeclareLocal(typeof(int), out LocalBuilder alphaVariable2);
		codeMatcher.InsertAfterAndAdvance(
			new CodeInstruction(OpCodes.Ldc_I4, 0),
			CodeInstruction.StoreLocal(alphaVariable2.LocalIndex)
		);
		codeMatcher.MatchStartForward(
			new CodeMatch(OpCodes.Ldc_I4_1),
			new CodeMatch(instruction =>
				instruction.opcode == OpCodes.Stloc_S && instruction.operand is LocalBuilder { LocalIndex: 24 })
		);
		codeMatcher.ThrowIfInvalid("1");
		codeMatcher.DefineLabel(out Label label);
		codeMatcher.InsertAndAdvance(
			CodeInstruction.LoadLocal(28).WithLabels(codeMatcher.Instruction.ExtractLabels()),
			CodeInstruction.Call(typeof(SectionLayer_LightingOverlay_GenerateLightingOverlay_Patch), nameof(GetAlpha)),
			new CodeInstruction(OpCodes.Dup),
			CodeInstruction.StoreLocal(alphaVariable.LocalIndex),
			new CodeInstruction(OpCodes.Ldc_I4_0),
			new CodeInstruction(OpCodes.Ble, codeMatcher.InstructionAt(-1).operand),
			CodeInstruction.LoadLocal(alphaVariable.LocalIndex),
			CodeInstruction.LoadLocal(alphaVariable2.LocalIndex),
			new CodeInstruction(OpCodes.Ble, label),
			CodeInstruction.LoadLocal(alphaVariable.LocalIndex),
			CodeInstruction.StoreLocal(alphaVariable2.LocalIndex)
		);
		codeMatcher.Labels.Add(label);
		codeMatcher.MatchStartForward(
			CodeMatch.LoadsConstant(100)
		);
		codeMatcher.ThrowIfInvalid("2");
		codeMatcher.RemoveInstruction();
		codeMatcher.InsertAndAdvance(
			CodeInstruction.LoadLocal(alphaVariable2.LocalIndex)
		);
		codeMatcher.MatchStartForward(
			CodeMatch.LoadsConstant(100)
		);
		codeMatcher.ThrowIfInvalid("3");
		codeMatcher.RemoveInstruction();
		codeMatcher.InsertAndAdvance(
			CodeInstruction.LoadLocal(alphaVariable2.LocalIndex)
		);
		codeMatcher.MatchStartForward(
			new CodeMatch(OpCodes.Ldloc_0),
			new CodeMatch(instruction =>
				instruction.opcode == OpCodes.Ldloc_S && instruction.operand is LocalBuilder { LocalIndex: 31 }),
			new CodeMatch(OpCodes.Ldelema)
		);
		codeMatcher.ThrowIfInvalid("4");
		codeMatcher.InsertAndAdvance(
			CodeInstruction.LoadLocal(7),
			CodeInstruction.LoadLocal(32),
			CodeInstruction.Call(typeof(RoofGrid), nameof(RoofGrid.RoofAt), [typeof(int)]),
			CodeInstruction.Call(typeof(SectionLayer_LightingOverlay_GenerateLightingOverlay_Patch), nameof(GetAlpha)),
			CodeInstruction.StoreLocal(alphaVariable.LocalIndex)
		);
		codeMatcher.MatchStartForward(
			CodeMatch.LoadsConstant(100)
		);
		codeMatcher.ThrowIfInvalid("5");
		codeMatcher.RemoveInstruction();
		codeMatcher.InsertAndAdvance(
			CodeInstruction.LoadLocal(alphaVariable.LocalIndex)
		);
		codeMatcher.MatchStartForward(
			CodeMatch.LoadsConstant(100)
		);
		codeMatcher.ThrowIfInvalid("6");
		codeMatcher.RemoveInstruction();
		codeMatcher.InsertAndAdvance(
			CodeInstruction.LoadLocal(alphaVariable.LocalIndex)
		);
		return codeMatcher.InstructionEnumeration();
	}

	private static int GetAlpha(RoofDef? def)
	{
		return 100 - (int)((def?.GetModExtension<RoofModExtension>()?.transparency ?? 0) * 100);
	}
}