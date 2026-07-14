using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace RoofFramework;

public class WorkGiver_BuildCustomRoof : WorkGiver_BuildRoof
{
	private static readonly string skillTooLowTrans = "SkillTooLowForConstruction".Translate();
	
	public override IEnumerable<IntVec3> PotentialWorkCellsGlobal(Pawn pawn)
	{
		List<Area_BuildCustomRoof> areas = pawn.Map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>().ToList();
		return pawn.Map.AllCells.Where(cell => areas.Any(area => area[cell]));
	}

	public override bool ShouldSkip(Pawn pawn, bool forced = false)
	{
		return pawn.Map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>().All(area => area.thingDef != null || area.TrueCount == 0);
	}

	public override bool HasJobOnCell(Pawn pawn, IntVec3 c, bool forced = false)
	{
		Area_BuildCustomRoof? area = pawn.Map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>()
			.FirstOrDefault(area => area.thingDef == null && area[c]);
		if (area == null)
		{
			return false;
		}

		if (pawn.skills.GetSkill(SkillDefOf.Construction).Level <
		    area.roofDef!.GetModExtension<BuildableRoofModExtension>().constructionSkillPrerequisite)
		{
			JobFailReason.Is(skillTooLowTrans.Formatted(SkillDefOf.Construction.LabelCap));
			return false;
		}

		if (c.Roofed(pawn.Map))
		{
			return false;
		}

		if (!pawn.CanReserve(c, 1, -1, ReservationLayerDefOf.Ceiling, forced))
		{
			return false;
		}

		if (!pawn.CanReach(c, PathEndMode.Touch, pawn.NormalMaxDanger()) &&
		    BuildingToTouchToBeAbleToBuildRoof(c, pawn) == null)
		{
			return false;
		}

		if (!RoofCollapseUtility.WithinRangeOfRoofHolder(c, pawn.Map))
		{
			return false;
		}

		if (!RoofCollapseUtility.ConnectedToRoofHolder(c, pawn.Map, true))
		{
			return false;
		}

		Thing thing = RoofUtility.FirstBlockingThing(c, pawn.Map);
		return thing == null || RoofUtility.CanHandleBlockingThing(thing, pawn, forced);
	}

	public override Job JobOnCell(Pawn pawn, IntVec3 c, bool forced = false)
	{
		LocalTargetInfo localTargetInfo = c;
		Thing thing = RoofUtility.FirstBlockingThing(c, pawn.Map);
		if (thing != null)
		{
			return RoofUtility.HandleBlockingThingJob(thing, pawn, forced);
		}

		if (!pawn.CanReach(c, PathEndMode.Touch, pawn.NormalMaxDanger()))
		{
			localTargetInfo = BuildingToTouchToBeAbleToBuildRoof(c, pawn);
		}

		return JobMaker.MakeJob(JobDefOf.NGXYZ_BuildCustomRoof, c, localTargetInfo);
	}
}