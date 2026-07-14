using System.Linq;
using HarmonyLib;
using Vehicles;
using Verse;
using Verse.Sound;

namespace RoofFramework.HarmonyPatches.VehicleFramework;

[HarmonyPatch(typeof(VehicleSkyfaller_Crashing), "HitRoof")]
public class VehicleSkyfaller_Crashing_HitRoof_Patch
{
	internal static void Prefix(VehicleSkyfaller_Crashing __instance)
	{
		if (!__instance.def.skyfaller.hitRoof)
			return;
		CellRect cellRect = __instance.OccupiedRect();
		Utils.DoRoofMotes(cellRect, __instance.Map);
		if (cellRect.Cells.Any(pos => Ext_Vehicles.IsRoofed(pos, __instance.Map))) return;

		RoofDef? roof = cellRect.Cells.Select(pos => pos.GetRoof(__instance.Map)).FirstOrDefault();
		if (roof == null) return;
		if (!roof.soundPunchThrough.NullOrUndefined())
		{
			roof.soundPunchThrough.PlayOneShot(new TargetInfo(__instance.Position, __instance.Map));
		}
	}
}