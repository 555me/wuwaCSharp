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
		int num = int.Parse(s);
		int.TryParse(s2, out var result);
		EUiTabViewName eUiTabViewName = new EUiTabViewName(childViewName);
		AdventureGuideViewOpenData adventureGuideViewOpenData = new AdventureGuideViewOpenData
		{
			OpenTabViewName = eUiTabViewName
		};
		if (eUiTabViewName == EUiTabViewName.RoleTeachingView)
		{
			if (num == 62)
			{
				adventureGuideViewOpenData.RoleTeachingTab = ERoleTeachingTab.BasicTraining;
			}
		}
		else
		{
			adventureGuideViewOpenData.OpenParam = num;
			adventureGuideViewOpenData.JumpToGridId = result;
		}
		if (UiManager.Instance.IsViewShow(EUiViewName.AdventureGuideView))
		{
			EUiTabViewName? currentGuideTabName = AdventureGuideModel.Instance.CurrentGuideTabName;
			EUiTabViewName eUiTabViewName2 = eUiTabViewName;
			if (currentGuideTabName.HasValue && currentGuideTabName.GetValueOrDefault() == eUiTabViewName2 && adventureGuideViewOpenData.RoleTeachingTab != ERoleTeachingTab.BasicTraining)
			{
				GenericPromptController.Instance.ShowPromptByCode("IsInView");
				Finish();
				return;
			}
		}
		if (eUiTabViewName == EUiTabViewName.NewSoundAreaView && !AdventureGuideModel.Instance.CheckTargetDungeonTypeCanShow((EDungeonType)num))
		{
			GenericPromptController.Instance.ShowPromptByCode("NotOpen");
			return;
		}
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
