using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace RoofFramework;

public class JobDriver_BuildCustomRoof : JobDriver_AffectRoof
{
	private Area_BuildCustomRoof? area;
	private RoofDef? def;

	protected override PathEndMode PathEndMode => PathEndMode.Touch;

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOn(() => !Map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>().Any(area2 => area2[Cell]));
		this.FailOn(() => !RoofCollapseUtility.WithinRangeOfRoofHolder(Cell, Map));
		this.FailOn(() => !RoofCollapseUtility.ConnectedToRoofHolder(Cell, Map, assumeRoofAtRoot: true));
		this.FailOnDespawnedOrNull(TargetIndex.B);
		Toil go = Toils_Goto.Goto(TargetIndex.B, PathEndMode);
		go.AddFinishAction(() =>
		{
			area = Map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>().FirstOrDefault(area2 => area2[Cell]);
			def = area?.roofDef;
		});
		yield return go;
		Toil doWork = ToilMaker.MakeToil();
		doWork.initAction = delegate { workLeft = def!.GetModExtension<BuildableRoofModExtension>().workToBuild; };
		doWork.tickIntervalAction = delegate(int delta)
		{
			float num = doWork.actor.GetStatValue(StatDefOf.ConstructionSpeed) * 1.7f * delta;
			workLeft -= num;
			if (!(workLeft <= 0f)) return;
			DoEffect();
			ReadyForNextToil();
		};
		doWork.FailOnCannotTouch(TargetIndex.B, PathEndMode);
		doWork.PlaySoundAtStart(SoundDefOf.Roof_Start);
		doWork.PlaySoundAtEnd(SoundDefOf.Roof_Finish);
		doWork.WithEffect(EffecterDefOf.RoofWork, TargetIndex.A);
		doWork.FailOn(DoWorkFailOn);
		doWork.WithProgressBar(TargetIndex.A,
			() => 1f - workLeft / area!.roofDef!.GetModExtension<BuildableRoofModExtension>().workToBuild);
		doWork.defaultCompleteMode = ToilCompleteMode.Never;
		doWork.activeSkill = () => SkillDefOf.Construction;
		yield return doWork;
	}

	public override void ExposeData()
	{
		if (Scribe.mode == LoadSaveMode.PostLoadInit)
			area = Map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>().First(area2 => area2.roofDef == def);
		base.ExposeData();
		Scribe_Defs.Look(ref def, "roofDef");
	}

	protected override void DoEffect()
	{
		for (int i = 0; i < 9; i++)
		{
			IntVec3 intVec = Cell + GenAdj.AdjacentCellsAndInside[i];
			if (!intVec.InBounds(Map) || !area![intVec] || intVec.Roofed(Map) ||
			    !RoofCollapseUtility.WithinRangeOfRoofHolder(intVec, Map) ||
			    RoofUtility.FirstBlockingThing(intVec, Map) != null)
			{
				continue;
			}

			Map.roofGrid.SetRoof(intVec, area!.roofDef);
			MoteMaker.PlaceTempRoof(intVec, Map);
			List<Thing> list = Map.thingGrid.ThingsListAt(intVec);
			foreach (Thing thing in list)
			{
				if (thing.def.building is { IsMortar: true } && thing.TryGetComp(out CompWakeUpDormant comp))
				{
					comp.Activate(pawn);
				}
			}
		}
	}

	protected override bool DoWorkFailOn()
	{
		return Cell.Roofed(Map) || !area![Cell];
	}
}