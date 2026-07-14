using RimWorld;
using UnityEngine;
using Verse;

namespace RoofFramework;

public class Area_BuildCustomRoof : Area_BuildRoof
{
	public RoofDef? roofDef;
	public ThingDef? thingDef;

	public override string Label => roofDef!.GetModExtension<BuildableRoofModExtension>().label ?? roofDef.label;

	public override Color Color => roofDef!.GetModExtension<BuildableRoofModExtension>().color;

	public Area_BuildCustomRoof()
	{
	}

	public Area_BuildCustomRoof(RoofDef roofDef)
	{
		this.roofDef = roofDef;
		thingDef = ThingDefGenerator_RoofFrame.roofDefToThing!.TryGetValue(roofDef);
	}

	public Area_BuildCustomRoof(RoofDef roofDef, AreaManager areaManager)
		: base(areaManager)
	{
		this.roofDef = roofDef;
		thingDef = ThingDefGenerator_RoofFrame.roofDefToThing!.TryGetValue(roofDef);
	}

	public override string GetUniqueLoadID() => $"Area_{ID}_BuildCustomRoof_{roofDef!.defName}";

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Defs.Look(ref roofDef, "roofDef");
		if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs)
		{
			thingDef = ThingDefGenerator_RoofFrame.roofDefToThing!.TryGetValue(roofDef);
		}
	}
}