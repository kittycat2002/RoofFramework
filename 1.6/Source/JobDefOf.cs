using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;
using RimWorld;
using Verse;

namespace RoofFramework;

[DefOf]
[SuppressMessage("ReSharper", "InconsistentNaming")]
public static class JobDefOf
{
	[UsedImplicitly] public static JobDef? NGXYZ_BuildCustomRoof;

	static JobDefOf()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(JobDefOf));
	}
}