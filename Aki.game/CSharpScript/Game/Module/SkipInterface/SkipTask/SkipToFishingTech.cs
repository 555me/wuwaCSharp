using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToFishingTech : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		string s2 = (string)data[1];
		int type = int.Parse(s);
		int nodeId = int.Parse(s2);
		FishingTechOpenParam param = new FishingTechOpenParam
		{
			Type = type,
			NodeId = nodeId
		};
		UiManager.Instance.OpenView(EUiViewName.FishingTechRootView, param);
		Finish();
	}
}
