using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using JetBrains.Annotations;
using Verse;

namespace RoofFramework;

[UsedImplicitly]
public class RoofMod : Mod
{
	public RoofMod(ModContentPack content) : base(content)
	{
		Harmony harmony = new("xyz.nekogaming.rimworld.roofframework");
		harmony.PatchAllUncategorized();
		Assembly thisAssembly = Assembly.GetExecutingAssembly();
		IEnumerable<Assembly> assemblies =
			content.assemblies.loadedAssemblies.Where(assembly => assembly != thisAssembly);
		Dictionary<Assembly, List<Type>> harmonyInitializerTypes = assemblies.ToDictionary(assembly => assembly,
			assembly => assembly.GetTypes().Where(t => t.Name == "HarmonyPatchInitializer").ToList());
		foreach ((Assembly assembly, List<Type> types) in harmonyInitializerTypes)
		{
			if (types.Empty())
			{
				harmony.PatchAllUncategorized(assembly);
			}
			else
			{
				foreach (Type type in types)
				{
					AccessTools.Method(type, "Initialize")?.Invoke(null, [harmony]);
				}
			}
		}

		LongEventHandler.QueueLongEvent(() =>
		{
			harmony.PatchCategory("Late");
			foreach ((Assembly assembly, List<Type> types) in harmonyInitializerTypes)
			{
				if (types.Empty())
				{
					harmony.PatchCategory(assembly, "Late");
				}
				else
				{
					foreach (Type type in types)
					{
						AccessTools.Method(type, "InitializeLate")?.Invoke(null, [harmony]);
					}
				}
			}
		}, "Roof Framework", true, null);
	}
}