using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventFadeOutScreen : LevelEventBase
{
	public LevelEventFadeOutScreen(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FadeBackgroundController.Instance.CloseFadeBackground();
		if (inParams == null)
		{
			return;
		}
		FadeOutScreen val = (FadeOutScreen)(object)((inParams is FadeOutScreen) ? inParams : null);
		PlotModel.Instance.IsFadeIn = false;
		if (PlotModel.Instance.BlackScreenType == EBlackScreenType.Plot && PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC)
		{
			EventSystem.Instance.Emit<bool, Action>(EEventName.PlotViewBgFadeBlackScreen, p1: false, OnFadeComplete);
			return;
		}
		Global.CharacterCameraManager.FadeAmount = 0f;
		LevelLoadingController instance = LevelLoadingController.Instance;
		Action callback = () =>
		{
			FinishExecute(value: true);
			LoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectNone;
			PlotModel.Instance.LastPlotAspect = -1f;
			PlotModel.Instance.LastPlotColor = -1;
		};
		float? duration;
		if (val == null)
		{
			duration = null;
		}
		else
		{
			IEaseData ease = val.Ease;
			duration = ((ease != null) ? new float?(ease.Duration) : ((float?)null));
		}
		instance.CloseLoading(ELoadingReason.Common, null, callback, duration);
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FadeBackgroundController.Instance.CloseFadeBackground();
		LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, null, () =>
		{
			FinishExecute(value: true);
			LoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectNone;
		}, 0f);
	}

	private void OnFadeComplete()
	{
		FinishExecute(value: true);
	}

	protected override void OnUpdateGuarantee()
	{
		GuaranteeActionInfo p = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.ActionBlackScreenFadeOut
		};
		EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.RemGuaranteeAction, Type, BaseContext, p, null);
	}
}
