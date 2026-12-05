using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToDetectionMaterial : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		string text = (string)data[0];
		int confId = ((text != null) ? int.Parse(text) : 0);
		AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
		AdventureGuideController.Instance.RequestForDetection((DetectionType)3, Array.Empty<int>(), confId);
	}
}
