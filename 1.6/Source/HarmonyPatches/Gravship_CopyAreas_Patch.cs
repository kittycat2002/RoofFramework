using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(Gravship), "CopyAreas")]
internal static class Gravship_CopyAreas_Patch
{
	private static Type? localDataType;

	internal static void Prepare(MethodBase? method)
	{
		if (method == null)
			return;
		localDataType = method.GetMethodBody()?.LocalVariables[1].LocalType;
	}

	internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions,
		ILGenerator ilGenerator)
	{
		CodeMatcher codeMatcher = new(instructions, ilGenerator);
		codeMatcher.MatchStartForward(
			new CodeMatch(OpCodes.Ldloc_1),
			CodeMatch.LoadsField(AccessTools.Field(localDataType, "area")),
			new CodeMatch(OpCodes.Isinst, typeof(Area_NoRoof))
		);
		codeMatcher.DefineLabel(out Label label);
		codeMatcher.InsertAfter(
			CodeInstruction.LoadField(localDataType, "area"),
			new CodeInstruction(OpCodes.Isinst, typeof(Area_BuildCustomRoof)),
			new CodeInstruction(OpCodes.Brfalse, label),
			new CodeInstruction(OpCodes.Ldarg_0),
			CodeInstruction.LoadField(typeof(Gravship), nameof(Gravship.areas)),
			CodeInstruction.LoadLocal(10),
			new CodeInstruction(OpCodes.Ldloc_1),
			CodeInstruction.LoadField(localDataType, "area"),
			CodeInstruction.LoadField(typeof(Area_BuildCustomRoof), nameof(Area_BuildCustomRoof.thingDef)),
			CodeInstruction.Call(typeof(Gravship_CopyAreas_Patch), nameof(SaveArea)),
			new CodeInstruction(OpCodes.Br, codeMatcher.InstructionAt(-1).operand),
			CodeInstruction.LoadLocal(1).WithLabels(label)
		);
		return codeMatcher.InstructionEnumeration();
	}

	private static void SaveArea(MoveableAreas areas, MoveableArea area, ThingDef def)
	{
		if (Cache.gravshipAreaCache.TryGetValue(areas, out Dictionary<ThingDef, MoveableArea>? areaDict))
		{
			areaDict[def] = area;
		}
		else
		{
			Cache.gravshipAreaCache[areas] = new Dictionary<ThingDef, MoveableArea>
			{
				{ def, area }
			};
		}
	}
}