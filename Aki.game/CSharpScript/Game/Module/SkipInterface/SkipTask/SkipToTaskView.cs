using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToTaskView : SkipToMoonChasingBase
{
	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		if (!CheckMainViewOpen())
		{
			SkipToMap(int.Parse(s));
			return;
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.MoonChasingMainView);
		MoonChasingMainViewModel moonChasingMainViewModel = ((viewByName == null || !(viewByName.OpenParam is MoonChasingMainViewModel moonChasingMainViewModel2)) ? new MoonChasingMainViewModel() : moonChasingMainViewModel2);
		moonChasingMainViewModel.SkipTarget = EMoonChasingSkipDefine.Task;
		moonChasingMainViewModel.TaskType = EMoonChasingTaskType.MainLine;
		moonChasingMainViewModel.IsLastTask = true;
		if (UiManager.Instance.IsViewOpen(EUiViewName.RewardMainView))
		{
			UiManager.Instance.CloseView(EUiViewName.RewardMainView);
		}
	}
}
