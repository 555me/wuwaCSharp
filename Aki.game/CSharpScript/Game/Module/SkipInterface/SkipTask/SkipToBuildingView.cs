using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToBuildingView : SkipToMoonChasingBase
{
	private const string ZERO_STRING = "0";

	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		string text = (string)data[1];
		if (!CheckMainViewOpen())
		{
			SkipToMap(int.Parse(s));
			return;
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.MoonChasingMainView);
		MoonChasingMainViewModel moonChasingMainViewModel = ((viewByName == null || !(viewByName.OpenParam is MoonChasingMainViewModel moonChasingMainViewModel2)) ? new MoonChasingMainViewModel() : moonChasingMainViewModel2);
		moonChasingMainViewModel.SkipTarget = EMoonChasingSkipDefine.Build;
		if (UiManager.Instance.IsViewOpen(EUiViewName.RewardMainView))
		{
			if (text != "0")
			{
				MoonChasingController.Instance.OpenBuildingTipsInfoView(int.Parse(text));
			}
			UiManager.Instance.CloseView(EUiViewName.RewardMainView);
		}
	}
}
