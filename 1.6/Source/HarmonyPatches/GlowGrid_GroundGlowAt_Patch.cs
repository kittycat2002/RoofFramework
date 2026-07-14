using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyBefore("ReBuildDoorsAndCornersMod")]
[HarmonyPatch(typeof(GlowGrid), nameof(GlowGrid.GroundGlowAt))]
internal static class GlowGrid_GroundGlowAt_Patch
{
	internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions,
		ILGenerator ilGenerator)
	{
		CodeMatcher codeMatcher = new(instructions, ilGenerator);
		codeMatcher.Start();
		codeMatcher.DeclareLocal(typeof(float), out LocalBuilder transparencyVariable);
		codeMatcher.InsertAndAdvance(
			new CodeInstruction(OpCodes.Ldc_R4, 1f),
			CodeInstruction.StoreLocal(transparencyVariable.LocalIndex)
		);
		codeMatcher.MatchStartForward(
			CodeMatch.LoadsField(AccessTools.Field(typeof(Map), nameof(Map.roofGrid)))
		);
		codeMatcher.DeclareLocal(typeof(RoofGrid), out LocalBuilder roofGridVariable);
		codeMatcher.InsertAfterAndAdvance(
			new CodeInstruction(OpCodes.Dup),
			CodeInstruction.StoreLocal(roofGridVariable.LocalIndex)
		);
		codeMatcher.MatchStartForward(
			CodeMatch.Calls(AccessTools.Method(typeof(RoofGrid), nameof(RoofGrid.Roofed), [typeof(IntVec3)]))
		);
		codeMatcher.Advance(1);
		codeMatcher.DefineLabel(out Label label);
		Label label2 = (Label)codeMatcher.Operand;
		codeMatcher.Instruction.opcode = OpCodes.Brfalse;
		codeMatcher.Instruction.operand = label;
		codeMatcher.InsertAfterAndAdvance(
			CodeInstruction.LoadLocal(roofGridVariable.LocalIndex),
			CodeInstruction.LoadArgument(1),
			CodeInstruction.Call(typeof(RoofGrid), nameof(RoofGrid.RoofAt), [typeof(IntVec3)]),
			CodeInstruction.Call(typeof(GlowGrid_GroundGlowAt_Patch), nameof(GetTransparency)),
			new CodeInstruction(OpCodes.Dup),
			CodeInstruction.StoreLocal(transparencyVariable.LocalIndex),
			new CodeInstruction(OpCodes.Ldc_R4, 0f),
			new CodeInstruction(OpCodes.Ble, label2)
		);
		codeMatcher.InstructionAt(1).labels.Add(label);
		codeMatcher.MatchStartForward(
			CodeMatch.Calls(AccessTools.PropertyGetter(typeof(SkyManager), nameof(SkyManager.CurSkyGlow)))
		);
		codeMatcher.InsertAfterAndAdvance(
			CodeInstruction.LoadLocal(transparencyVariable.LocalIndex),
			new CodeInstruction(OpCodes.Mul)
		);
		return codeMatcher.InstructionEnumeration();
	}

	private static float GetTransparency(RoofDef def)
	{
		return def.GetModExtension<RoofModExtension>()?.transparency ?? 0f;
	}
}