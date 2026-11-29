using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToDailyActivityWeeklyTab : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		if (!FunctionModel.Instance.IsOpen(EFunctionType.WeeklyChallenge) || WeeklyChallengeModel.Instance.WeeklyConfigId == 0)
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
			return;
		}
		Finish();
		AdventureGuideController.Instance.OpenGuideView(EUiTabViewName.DailyActivityTabView, 2);
	}
}
