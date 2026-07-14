using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Xml;
using HarmonyLib;
using Verse;

namespace RoofFramework.HarmonyPatches;

[HarmonyPatch(typeof(LoadedModManager), nameof(LoadedModManager.ApplyPatches))]
internal static class LoadedModManager_ApplyPatches_Patch
{
	internal static void Postfix(XmlDocument xmlDoc)
	{
		LatePatchHandler.LatePatching = true;
		foreach (LateXmlPatchOperation patchOperation in LatePatchHandler.LateOperations)
		{
			try
			{
				patchOperation.Apply(xmlDoc);
			}
			catch (Exception ex)
			{
				Log.Error("Error in patch.Apply(): " + ex);
			}
		}

		LatePatchHandler.LatePatching = false;
		LatePatchHandler.LateOperations = [];
	}
}