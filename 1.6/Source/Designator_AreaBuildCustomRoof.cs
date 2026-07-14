using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using RimWorld;
using UnityEngine;
using Verse;

namespace RoofFramework;

[UsedImplicitly]
public class Designator_AreaBuildCustomRoof : Designator_AreaBuildRoof
{
	public static Area_BuildRoof? SelectedArea;

	private static readonly List<ThingDefCountClass> tmpCostList = [];

	public override string Label => SelectedArea is Area_BuildCustomRoof ? $"build {SelectedArea.Label}" : base.Label;

	public override AcceptanceReport CanDesignateCell(IntVec3 c)
	{
		if (!c.InBounds(Map))
		{
			return false;
		}

		if (c.Fogged(Map))
		{
			return false;
		}

		return !Map.areaManager.AllAreas.OfType<Area_BuildRoof>().First(area => area == SelectedArea)[c];
	}

	public override void DesignateSingleCell(IntVec3 c)
	{
		Map.areaManager.BuildRoof[c] = Map.areaManager.BuildRoof == SelectedArea;
		Map.areaManager.NoRoof[c] = false;
		foreach (Area_BuildCustomRoof area in Map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>())
		{
			if (area == SelectedArea)
			{
				if (!area[c] && area.thingDef != null)
				{
					Thing t = GenSpawn.Spawn(area.thingDef.blueprintDef, c, Map);
					t.SetFaction(Faction.OfPlayer);
				}
			}
			else
			{
				if (area[c] && area.thingDef != null)
				{
					TryRemoveBlueprintsAndFrames(c, Map, area.thingDef);
				}
			}

			area[c] = area == SelectedArea;
		}
	}

	public override void SelectedUpdate()
	{
		base.SelectedUpdate();
		foreach (Area_BuildCustomRoof area in Map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>())
		{
			area.MarkForDraw();
		}
	}

	public override void ProcessInput(Event ev)
	{
		if (!CheckCanInteract()) return;
		SelectedArea ??= Map.areaManager.BuildRoof;
		if (SelectedArea.Map != Map)
		{
			if (SelectedArea is Area_BuildCustomRoof customRoofArea)
			{
				SelectedArea = Map.areaManager.AllAreas.OfType<Area_BuildCustomRoof>()
					.FirstOrFallback<Area_BuildCustomRoof>(area => area.thingDef == customRoofArea.thingDef);
			}
			else
			{
				SelectedArea = Map.areaManager.BuildRoof;
			}
		}

		base.ProcessInput(ev);

		FloatMenuUtility.MakeMenu(Map.areaManager.AllAreas.OfType<Area_BuildRoof>(), area => $"{area.Label}",
			area => () => SelectedArea = area);
	}

	public override void DrawPanelReadout(ref float curY, float width)
	{
		if (SelectedArea is not Area_BuildCustomRoof { thingDef: not null } area ||
		    area.thingDef.costList.NullOrEmpty())
			return;
		ThingDef thingDef = area.thingDef!;
		Text.Font = GameFont.Small;
		tmpCostList.Clear();
		tmpCostList.AddRange(thingDef.CostListAdjusted(null, errorOnNullStuff: false));
		tmpCostList.Sort((a, b) => b.count - a.count);
		foreach (ThingDefCountClass thingDefCountClass in tmpCostList)
		{
			Color color = GUI.color;
			Widgets.ThingIcon(new Rect(0f, curY, 20f, 20f), thingDefCountClass.thingDef);
			GUI.color = color;
			if (thingDefCountClass.thingDef != null &&
			    thingDefCountClass.thingDef.resourceReadoutPriority != ResourceCountPriority.Uncounted &&
			    base.Map.resourceCounter.GetCount(thingDefCountClass.thingDef) < thingDefCountClass.count)
			{
				GUI.color = Color.red;
			}

			Widgets.Label(new Rect(26f, curY + 2f, 50f, 100f), thingDefCountClass.count.ToString());
			GUI.color = Color.white;
			string text = thingDefCountClass.thingDef?.LabelCap ?? $"({"UnchosenStuff".Translate()})";
			float width2 = width - 60f;
			float num2 = Text.CalcHeight(text, width2) - 5f;
			Widgets.Label(new Rect(60f, curY + 2f, width2, num2 + 5f), text);
			curY += num2;
		}

		if (thingDef.constructionSkillPrerequisite > 0)
		{
			DrawSkillRequirement(SkillDefOf.Construction, thingDef.constructionSkillPrerequisite, width, ref curY);
		}

		if (thingDef.artisticSkillPrerequisite > 0)
		{
			DrawSkillRequirement(SkillDefOf.Artistic, thingDef.artisticSkillPrerequisite, width, ref curY);
		}

		bool flag = Enumerable.Any(Find.CurrentMap.mapPawns.FreeColonists,
			freeColonist =>
				freeColonist.skills.GetSkill(SkillDefOf.Construction).Level >= thingDef.constructionSkillPrerequisite &&
				freeColonist.skills.GetSkill(SkillDefOf.Artistic).Level >= thingDef.artisticSkillPrerequisite);

		if (!flag)
		{
			TaggedString taggedString2 =
				"NoColonistWithAllSkillsForConstructing".Translate(Faction.OfPlayer.def.pawnsPlural);
			GUI.color = Color.red;
			if (AnyMechWithSkillsRequired(thingDef, out Pawn pawn))
			{
				taggedString2 += " " + "MechCanBuildThis".Translate(pawn.kindDef.label);
				GUI.color = Color.white;
			}

			Rect rect2 = new(0f, curY + 2f, width, Text.CalcHeight(taggedString2, width));
			Widgets.Label(rect2, taggedString2);
			GUI.color = Color.white;
			curY += rect2.height;
		}

		curY += 4f;
	}

	private static bool AnyColonistWithSkill(int skill, SkillDef skillDef, bool careIfDisabled)
	{
		return Enumerable.Any(Find.CurrentMap.mapPawns.FreeColonists,
			freeColonist => freeColonist.skills.GetSkill(skillDef).Level >= skill &&
			                (!careIfDisabled || freeColonist.workSettings.WorkIsActive(WorkTypeDefOf.Construction)));
	}

	private static bool AnyMechWithSkillsRequired(BuildableDef def, out Pawn pawn)
	{
		return MechanitorUtility.AnyPlayerMechCanDoWork(WorkTypeDefOf.Construction, def.constructionSkillPrerequisite,
			out pawn);
	}

	public override void DrawMouseAttachments()
	{
		Vector2 vector = Event.current.mousePosition + Designator_Place.PlaceMouseAttachmentDrawOffset;
		float x = vector.x;
		float y = vector.y;
		if (SelectedArea is not Area_BuildCustomRoof { thingDef: not null } area ||
		    area.thingDef.costList.NullOrEmpty())
			return;
		ThingDef thingDef = area.thingDef!;
		if (ArchitectCategoryTab.InfoRect.Contains(UI.MousePositionOnUIInverted)) return;
		DesignationDragger dragger = Find.DesignatorManager.Dragger;
		int num = dragger.Dragging ? dragger.DragCells.Count : 1;
		List<ThingDefCountClass> list = thingDef.CostListAdjusted(null, false);
		foreach (ThingDefCountClass thingDefCountClass in list)
		{
			float num2 = y;
			Widgets.ThingIcon(new Rect(x, num2, 27f, 27f), thingDefCountClass.thingDef);
			Rect rect2 = new Rect(x + 29f, num2, 999f, 29f);
			int num3 = num * thingDefCountClass.count;
			string text = num3.ToString();
			if (base.Map.resourceCounter.GetCount(thingDefCountClass.thingDef) < num3)
			{
				GUI.color = Color.red;
				text += " (" + "NotEnoughStoredLower".Translate() + ")";
			}

			Text.Font = GameFont.Small;
			Text.Anchor = TextAnchor.MiddleLeft;
			Widgets.Label(rect2, text);
			Text.Anchor = TextAnchor.UpperLeft;
			GUI.color = Color.white;
			y += 29f;
		}
	}

	private static void DrawSkillRequirement(SkillDef skillDef, int requirement, float width, ref float curY)
	{
		Rect rect = new(0f, curY + 2f, width, 24f);
		if (!AnyColonistWithSkill(requirement, skillDef, careIfDisabled: false))
		{
			GUI.color = Color.red;
			TooltipHandler.TipRegionByKey(rect, "NoColonistWithSkillTip", Faction.OfPlayer.def.pawnsPlural);
		}
		else if (!AnyColonistWithSkill(requirement, skillDef, careIfDisabled: true))
		{
			GUI.color = Color.yellow;
			TooltipHandler.TipRegionByKey(rect, "AllColonistsWithSkillHaveDisabledConstructingTip",
				Faction.OfPlayer.def.pawnsPlural, WorkTypeDefOf.Construction.gerundLabel);
		}
		else
		{
			GUI.color = new Color(0.72f, 0.87f, 0.72f);
		}

		Widgets.Label(rect, $"{"SkillNeededForConstructing".Translate(skillDef.LabelCap)}: {requirement}");
		GUI.color = Color.white;
		curY += 18f;
	}

	internal static void TryRemoveBlueprintsAndFrames(IntVec3 c, Map map, ThingDef def)
	{
		foreach (Thing thing in c.GetThingList(map).Where(thing => thing.def.entityDefToBuild == def).ToList())
		{
			thing.Destroy(thing.def.IsFrame ? DestroyMode.Deconstruct : DestroyMode.Cancel);
		}
	}
}