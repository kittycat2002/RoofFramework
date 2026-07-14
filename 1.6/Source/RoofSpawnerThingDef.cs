using JetBrains.Annotations;
using Verse;

namespace RoofFramework;

public class RoofSpawnerThingDef : ThingDef
{
	[UsedImplicitly] public RoofDef? roofToSpawnDef;
}

public class RoofSpawnerThing : Building
{
	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		map.roofGrid.SetRoof(Position, def.GetModExtension<RoofSpawnerModExtension>().def);
		Destroy();
	}
}