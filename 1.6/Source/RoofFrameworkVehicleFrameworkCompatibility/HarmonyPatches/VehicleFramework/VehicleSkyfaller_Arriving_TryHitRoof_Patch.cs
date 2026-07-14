using System.Linq;
using HarmonyLib;
using Vehicles;
using Verse;
using Verse.Sound;

namespace RoofFramework.HarmonyPatches.VehicleFramework;

[HarmonyPatch(typeof(VehicleSkyfaller_Arriving), "TryHitRoof")]
public class VehicleSkyfaller_Arriving_TryHitRoof_Patch
{
	internal static void Prefix(VehicleSkyfaller_Arriving __instance)
	{
		CellRect cellRect = GenAdj.OccupiedRect(__instance.Position, __instance.LandingRotation,
			__instance.vehicle.VehicleDef.Size);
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