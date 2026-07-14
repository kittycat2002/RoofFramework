using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using Verse;

namespace RoofFramework;

public class RoofModExtension : DefModExtension
{
	[UsedImplicitly] public float transparency;
	[UsedImplicitly] public bool blockOutdoorsBuildings = true;
	public bool? canBeDeconstructed = null;
	[UsedImplicitly] public bool skyfallerPassthrough;
	[UsedImplicitly] public ThingDef? skyfallerMote;
	[UsedImplicitly] public bool drawShadows;
}

public class BuildableRoofModExtension : DefModExtension
{
	[UsedImplicitly] public List<ThingDefCountClass> costList = [];
	[UsedImplicitly] [MustTranslate] public string? label;
	public Color color = new(0.9f, 0.9f, 0.5f);
	[UsedImplicitly] public float workToBuild = 65f;
	[UsedImplicitly] public int constructionSkillPrerequisite;
}