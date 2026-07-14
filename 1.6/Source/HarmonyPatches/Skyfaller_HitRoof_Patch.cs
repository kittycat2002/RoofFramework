using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.Sound;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(Skyfaller), "HitRoof")]
internal static class Skyfaller_HitRoof_Patch
{
	private static Type? localDataType;

	internal static void Prepare(MethodBase? method)
	{
		if (method == null)
			return;
		localDataType = method.GetMethodBody()?.LocalVariables[0].LocalType;
	}

	internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions,
		ILGenerator ilGenerator)
	{
		CodeMatcher codeMatcher = new(instructions, ilGenerator);
		codeMatcher.MatchStartForward(
			CodeMatch.Calls(AccessTools.Method(typeof(SoundStarter), nameof(SoundStarter.PlayOneShot)))
		);
		codeMatcher.DefineLabel(out Label label);
		codeMatcher.InsertAfterAndAdvance(
			CodeInstruction.LoadLocal(0).WithLabels(codeMatcher.InstructionAt(1).ExtractLabels()),
			CodeInstruction.LoadField(localDataType, "cr"),
			CodeInstruction.LoadArgument(0),
			new CodeInstruction(OpCodes.Call, AccessTools.PropertyGetter(typeof(Skyfaller), nameof(Skyfaller.Map))),
			CodeInstruction.Call(typeof(Utils), nameof(Utils.DoRoofMotes)),
			CodeInstruction.LoadLocal(0).WithLabels(codeMatcher.InstructionAt(1).ExtractLabels()),
			CodeInstruction.LoadField(localDataType, "cr"),
			CodeInstruction.LoadArgument(0),
			new CodeInstruction(OpCodes.Call, AccessTools.PropertyGetter(typeof(Skyfaller), nameof(Skyfaller.Map))),
			CodeInstruction.Call(typeof(Skyfaller_HitRoof_Patch), nameof(AnyRoofCollision)),
			new CodeInstruction(OpCodes.Brtrue, label),
			new CodeInstruction(OpCodes.Ret)
		);
		codeMatcher.Labels.Add(label);
		return codeMatcher.InstructionEnumeration();
	}

	private static bool AnyRoofCollision(CellRect cellRect, Map map)
	{
		return cellRect.Any(pos =>
		{
			if (pos.InBounds(map))
				return false;
			RoofDef? roof = pos.GetRoof(map);
			if (roof == null)
				return false;
			return roof.GetModExtension<RoofModExtension>() is not { skyfallerPassthrough: true };
		});
	}
}