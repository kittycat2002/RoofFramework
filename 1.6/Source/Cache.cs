using System.Collections.Generic;
using RimWorld.Planet;
using Verse;

namespace RoofFramework;

public class Cache
{
	internal static readonly Dictionary<MoveableAreas, Dictionary<ThingDef, MoveableArea>> gravshipAreaCache = [];
}