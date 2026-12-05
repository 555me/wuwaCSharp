using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskVisionIntensifyView : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		int uniqueId = (int)data[0];
		VisionIntensifyViewPassData visionIntensifyViewPassData = new VisionIntensifyViewPassData();
		visionIntensifyViewPassData.UniqueId = uniqueId;
		UiManager.Instance.OpenView(EUiViewName.VisionIntensifyView, visionIntensifyViewPassData);
		Finish();
	}
}
