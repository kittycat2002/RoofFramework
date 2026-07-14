using System.Collections.Generic;
using System.Xml;
using JetBrains.Annotations;
using Verse;

namespace RoofFramework;

public class LateXmlPatchOperation : PatchOperation
{
	protected override bool ApplyWorker(XmlDocument xml)
	{
		if (LatePatchHandler.LatePatching)
		{
			return operation.Apply(xml);
		}

		LatePatchHandler.LateOperations.Add(this);
		return false;
	}

	[UsedImplicitly] private PatchOperation operation = null!;
}

internal static class LatePatchHandler
{
	internal static bool LatePatching;
	internal static List<LateXmlPatchOperation> LateOperations = [];
}