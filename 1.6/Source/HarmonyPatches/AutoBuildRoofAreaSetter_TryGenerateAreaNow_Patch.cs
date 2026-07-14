using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(AutoBuildRoofAreaSetter), "TryGenerateAreaNow")]
internal static class AutoBuildRoofAreaSetter_TryGenerateAreaNow_Patch
{
	internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions,
		ILGenerator ilGenerator)
	{
		CodeMatcher codeMatcher = new(instructions, ilGenerator);
		codeMatcher.MatchEndForward(
			CodeMatch.Calls(AccessTools.IndexerGetter(typeof(Area), [typeof(IntVec3)])),
			CodeMatch.Branches()
		);
		codeMatcher.InsertAfter(
			CodeInstruction.LoadLocal(15),
			CodeInstruction.LoadArgument(0),
			CodeInstruction.LoadField(typeof(AutoBuildRoofAreaSetter), "map"),
		CodeInstruction.Call(typeof(AutoBuildRoofAreaSetter_TryGenerateAreaNow_Patch), nameof(AnyRoofArea)),
		new CodeInstruction(OpCodes.Brtrue, codeMatcher.Operand)
			);
		return codeMatcher.InstructionEnumeration();
	}

	internal static bool AnyRoofArea(IntVec3 cell, Map map)
	{
		return map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>().Any(area => area[cell]);
	}
}