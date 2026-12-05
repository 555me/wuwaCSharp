using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskAdventureGuideNew : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GuideData value = ConfigGuideDataById.GetConfig(int.Parse((string)data[0]), true).Value;
		string childViewName = value.ChildViewName;
		string s = (string)data[1];
		string s2 = (string)data[2];
		EUiTabViewName eUiTabViewName = new EUiTabViewName(childViewName);
		if (UiManager.Instance.IsViewShow(EUiViewName.AdventureGuideView) && AdventureGuideModel.Instance.CurrentGuideTabName == eUiTabViewName)
		{
			GenericPromptController.Instance.ShowPromptByCode("IsInView");
			Finish();
			return;
		}
		int num = int.Parse(s);
		int result = 0;
		int.TryParse(s2, out result);
		if (eUiTabViewName == EUiTabViewName.NewSoundAreaView && !AdventureGuideModel.Instance.CheckTargetDungeonTypeCanShow((EDungeonType)num))
		{
			GenericPromptController.Instance.ShowPromptByCode("NotOpen");
			return;
		}
		AdventureGuideViewOpenData adventureGuideViewOpenData = new AdventureGuideViewOpenData();
		adventureGuideViewOpenData.OpenTabViewName = eUiTabViewName;
		adventureGuideViewOpenData.OpenParam = num;
		adventureGuideViewOpenData.JumpToGridId = result;
		AdventureGuideController.Instance.OpenGuideViewWithOpenData(adventureGuideViewOpenData, (bool success, int viewId) =>
		{
			Finish();
		});
		if (UiManager.Instance.IsViewShow(EUiViewName.AdventureGuideView))
		{
			Finish();
		}
	}
}
