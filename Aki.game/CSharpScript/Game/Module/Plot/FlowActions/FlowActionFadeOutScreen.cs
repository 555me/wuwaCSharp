using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionFadeOutScreen : FlowActionBase
{
	protected override void OnExecute()
	{
		FadeBackgroundController.Instance.CloseFadeBackground();
		FlowController.Instance.EnableSkip(enable: true);
		ActionParams val = ActionInfo.Params;
		FadeOutScreen val2 = (FadeOutScreen)(object)((val is FadeOutScreen) ? val : null);
		PlotModel.Instance.IsFadeIn = false;
		PlotModel.Instance.LastPlotAspect = -1f;
		if (PlotModel.Instance.BlackScreenType == EBlackScreenType.Plot && PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC)
		{
			PlotController.Instance.PlotViewManager.PlotViewBgFadeBlackScreen(isFadeIn: false, OnFadeComplete);
			return;
		}
		Global.CharacterCameraManager.FadeAmount = 0f;
		LevelLoadingController instance = LevelLoadingController.Instance;
		Action callback = OnFadeComplete;
		float? duration;
		if (val2 == null)
		{
			duration = null;
		}
		else
		{
			IEaseData ease = val2.Ease;
			duration = ((ease != null) ? new float?(ease.Duration) : ((float?)null));
		}
		instance.CloseLoading(ELoadingReason.Common, "FlowActionFadeOutScreen", callback, duration);
	}

	protected override void OnBackgroundExecute()
	{
		FadeBackgroundController.Instance.CloseFadeBackground();
		PlotModel.Instance.IsFadeIn = false;
		FinishExecute(isSuccess: true);
	}

	private void OnFadeComplete()
	{
		FinishExecute(isSuccess: true);
	}
}
