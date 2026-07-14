using System.Linq;
using Verse;

namespace RoofFramework;

public static class Utils
{
	public static void DoRoofMotes(CellRect cellRect, Map map)
	{
		Log.Message(cellRect);
		foreach (IntVec3 pos in cellRect.Where(pos => pos.InBounds(map) && pos.ShouldSpawnMotesAt(map)))
		{
			ThingDef? moteDef = pos.GetRoof(map)?.GetModExtension<RoofModExtension>()?.skyfallerMote;
			if (moteDef == null) continue;
			Mote mote = (Mote)ThingMaker.MakeThing(moteDef);
			mote.exactPosition = pos.ToVector3Shifted();
			GenSpawn.Spawn(mote, pos, map);
		}
	}
}