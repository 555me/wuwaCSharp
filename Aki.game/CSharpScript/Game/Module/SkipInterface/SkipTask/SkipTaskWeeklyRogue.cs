using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskWeeklyRogue : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.WeeklyRogueActivityView))
		{
			GenericPromptController.Instance.ShowPromptByCode("IsInView");
			Finish();
			return;
		}
		WeeklyRogueData weeklyRogueData = WeeklyRogueModel.Instance?.ActivityDataNew;
		if (weeklyRogueData == null)
		{
			Finish();
			return;
		}
		if (!weeklyRogueData.IsUnLock())
		{
			Finish();
			return;
		}
		int unFinishPreGuideQuestId = weeklyRogueData.GetUnFinishPreGuideQuestId();
		if (unFinishPreGuideQuestId > 0)
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			Finish();
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.WeeklyRogueActivityView, EWeeklyRogueOpenWay.UI);
			Finish();
		}
	}
}
