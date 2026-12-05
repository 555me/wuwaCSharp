using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskAdventureGuide : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		string value = (string)data[1];
		EUiTabViewName eUiTabViewName = new EUiTabViewName(value);
		if (UiManager.Instance.IsViewShow(EUiViewName.AdventureGuideView) && AdventureGuideModel.Instance.CurrentGuideTabName == eUiTabViewName)
		{
			GenericPromptController.Instance.ShowPromptByCode("IsInView");
			Finish();
			return;
		}
		int num = int.Parse(s);
		int? jumpToGridId = null;
		if (data.Length > 2 && int.TryParse(data[2] as string, out var result) && result > 0)
		{
			jumpToGridId = result;
		}
		if (eUiTabViewName == EUiTabViewName.NewSoundAreaView && !AdventureGuideModel.Instance.CheckTargetDungeonTypeCanShow((EDungeonType)num))
		{
			GenericPromptController.Instance.ShowPromptByCode("NotOpen");
			return;
		}
		AdventureGuideController.Instance.OpenGuideView(eUiTabViewName, num, (bool success, int viewId) =>
		{
			Finish();
		}, jumpToGridId);
		if (UiManager.Instance.IsViewShow(EUiViewName.AdventureGuideView))
		{
			Finish();
		}
	}
}
