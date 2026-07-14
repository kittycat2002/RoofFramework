using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(CompLaunchable), "AnyInGroupIsUnderRoof", MethodType.Getter)]
internal static class CompLaunchable_AnyInGroupIsUnderRoof_Patch
{
	internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator ilGenerator)
	{
		CodeMatcher codeMatcher = new(instructions, ilGenerator);
		codeMatcher.MatchStartForward(
			CodeMatch.Calls(AccessTools.PropertyGetter(typeof(Thing), nameof(Thing.Position)))
		);
		codeMatcher.DeclareLocal(typeof(IntVec3), out LocalBuilder positionVariable);
		codeMatcher.InsertAfterAndAdvance(
			new CodeInstruction(OpCodes.Dup),
			CodeInstruction.StoreLocal(positionVariable.LocalIndex)
		);
		codeMatcher.MatchStartForward(
			CodeMatch.Calls(AccessTools.PropertyGetter(typeof(Thing), nameof(Thing.Map)))
		);
		codeMatcher.DeclareLocal(typeof(Map), out LocalBuilder mapVariable);
		codeMatcher.InsertAfterAndAdvance(
			new CodeInstruction(OpCodes.Dup),
			CodeInstruction.StoreLocal(mapVariable.LocalIndex)
		);
		codeMatcher.MatchStartForward(
			CodeMatch.Calls(AccessTools.Method(typeof(GridsUtility), nameof(GridsUtility.Roofed)))
		);
		codeMatcher.Advance(1);
		codeMatcher.InsertAfter(
			CodeInstruction.LoadLocal(positionVariable.LocalIndex),
			CodeInstruction.LoadLocal(mapVariable.LocalIndex),
			CodeInstruction.Call(typeof(GridsUtility), nameof(GridsUtility.GetRoof)),
			CodeInstruction.Call(typeof(CompLaunchable_AnyInGroupIsUnderRoof_Patch), nameof(BlockTransporter)),
			new CodeInstruction(OpCodes.Brfalse, codeMatcher.Operand)
			
		);
		return codeMatcher.InstructionEnumeration();
	}

	private static bool BlockTransporter(RoofDef def)
	{
		return !def.GetModExtension<RoofModExtension>()?.skyfallerPassthrough ?? true;
	}
}