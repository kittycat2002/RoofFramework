using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(DropCellFinder), nameof(DropCellFinder.CanPhysicallyDropInto))]
internal static class DropCellFinder_CanPhysicallyDropInto_Patch
{
	internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatcher codeMatcher = new(instructions);
		codeMatcher.MatchEndForward(
			new CodeMatch(OpCodes.Ldarg_2),
			new CodeMatch(OpCodes.Brtrue_S),
			new CodeMatch(OpCodes.Ldc_I4_0)
		);
		codeMatcher.Insert(
			CodeInstruction.LoadLocal(0),
			CodeInstruction.Call(typeof(DropCellFinder_CanPhysicallyDropInto_Patch), nameof(BlockFaller)),
			new CodeInstruction(OpCodes.Brfalse, codeMatcher.InstructionAt(-1).operand)
		);
		return codeMatcher.InstructionEnumeration();
	}

	private static bool BlockFaller(RoofDef def)
	{
		return !def.GetModExtension<RoofModExtension>()?.skyfallerPassthrough ?? true;
	}
}