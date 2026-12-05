using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowFadeOutScreen : LevelFlowActionBase
{
	private FadeOutScreen? InParams;

	public LevelFlowFadeOutScreen Init(FadeOutScreen inParams)
	{
		InParams = inParams;
		return this;
	}

	protected override void OnExecute()
	{
		FadeBackgroundController.Instance.CloseFadeBackground();
		if (InParams == null)
		{
			FinishExecute(isSuccess: false);
			return;
		}
		FadeOutScreen inParams = InParams;
		PlotModel.Instance.IsFadeIn = false;
		if (PlotModel.Instance.BlackScreenType == EBlackScreenType.Plot && PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC)
		{
			EventSystem.Instance.Emit<bool, System.Action>(EEventName.PlotViewBgFadeBlackScreen, p1: false, OnFadeComplete);
			return;
		}
		Global.CharacterCameraManager.FadeAmount = 0f;
		LevelLoadingController instance = LevelLoadingController.Instance;
		System.Action callback = () =>
		{
			FinishExecute(isSuccess: true);
			LoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectNone;
			PlotModel.Instance.LastPlotAspect = -1f;
			PlotModel.Instance.LastPlotColor = -1;
		};
		IEaseData ease = inParams.Ease;
		instance.CloseLoading(ELoadingReason.Common, "LevelFlowFadeOutScreen", callback, (ease != null) ? new float?(ease.Duration) : ((float?)null));
	}

	private void OnFadeComplete()
	{
		FinishExecute(isSuccess: true);
	}
}
