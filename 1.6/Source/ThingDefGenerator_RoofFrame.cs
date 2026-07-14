using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace RoofFramework;

public static class ThingDefGenerator_RoofFrame
{
	public static IEnumerable<ThingDef> ImpliedThingDefs(bool hotReload = false)
	{
		if (hotReload)
		{
			roofDefToThing.Clear();
		}

		foreach (RoofDef roofDef in DefDatabase<RoofDef>.AllDefs.Where(def =>
			         !def.GetModExtension<BuildableRoofModExtension>()?.costList.NullOrEmpty() ?? false))
		{
			ThingDef def = BaseRoofSpawnerThingDef();
			BuildableRoofModExtension extension = roofDef.GetModExtension<BuildableRoofModExtension>();
			def.defName = $"NGXYZ_{roofDef.defName}_RoofSpawner";
			def.label = roofDef.label;
			def.modExtensions =
			[
				new RoofSpawnerModExtension
				{
					def = roofDef
				}
			];
			def.costList = extension.costList;
			def.constructionSkillPrerequisite = extension.constructionSkillPrerequisite;
			def.statBases =
			[
				new StatModifier
				{
					stat = StatDefOf.WorkToBuild,
					value = extension.workToBuild
				}
			];
			roofDefToThing[roofDef] = def;
			yield return def;
			ThingDef blueprintDef = ThingDefGenerator_Buildings.NewBlueprintDef_Thing(def, false, null, hotReload);
			blueprintDef.selectable = false;
			yield return blueprintDef;
			ThingDef frameDef = ThingDefGenerator_Buildings.NewFrameDef_Thing(def, hotReload);
			frameDef.thingClass = typeof(Frame_CustomRoof);
			frameDef.selectable = true;
			yield return frameDef;
		}
	}

	private static ThingDef BaseRoofSpawnerThingDef()
	{
		return new ThingDef
		{
			category = ThingCategory.Building,
			thingClass = typeof(RoofSpawnerThing),
			useHitPoints = false,
			drawerType = DrawerType.None,
			building = new BuildingProperties
			{
				isEdifice = false,
				blueprintClass = typeof(Blueprint_CustomRoof),
				blueprintGraphicData = new GraphicData
				{
					texPath = "Blank"
				},
				canConstructInCorner = true
			},
			scatterableOnMapGen = false,
			clearBuildingArea = false,
			rotatable = false
		};
	}

	public static readonly Dictionary<RoofDef, ThingDef> roofDefToThing = [];
}