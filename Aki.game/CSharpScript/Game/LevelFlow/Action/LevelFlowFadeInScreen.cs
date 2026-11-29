using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowFadeInScreen : LevelFlowActionBase
{
	private FadeInScreen? InParams;

	public LevelFlowFadeInScreen Init(FadeInScreen inParams)
	{
		InParams = inParams;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Invalid comparison between Unknown and I4
		if (InParams == null)
		{
			return;
		}
		PlotModel.Instance.IsFadeIn = true;
		CameraModel.Instance?.MainModel.FightCamera?.LogicComponent?.ExitCameraHook(fadeOut: false);
		if (InParams.FadeBackground != null)
		{
			PlotModel.Instance.BlackScreenType = EBlackScreenType.Ui;
			FadeBackgroundController.Instance.OpenFadeBackground(InParams.FadeBackground);
			FinishExecute(isSuccess: true);
			return;
		}
		if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC && InParams.TypeOverride.HasValue)
		{
			PlotModel.Instance.BlackScreenType = EBlackScreenType.Plot;
		}
		else
		{
			PlotModel.Instance.BlackScreenType = EBlackScreenType.Ui;
		}
		if (PlotModel.Instance.BlackScreenType == EBlackScreenType.Ui)
		{
			Nullable screenType = InParams.ScreenType;
			if (screenType.HasValue)
			{
				EFadeInScreenShowType valueOrDefault = screenType.GetValueOrDefault();
				if ((int)valueOrDefault != 0)
				{
					if ((int)valueOrDefault == 1)
					{
						LoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectBlack;
					}
				}
				else
				{
					LoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectWhite;
				}
			}
			LevelLoadingController instance = LevelLoadingController.Instance;
			System.Action callback = () =>
			{
				FinishExecute(isSuccess: true);
			};
			object[] array = new object[4];
			IEaseData ease = InParams.Ease;
			array[0] = ((ease != null) ? new float?(ease.Duration) : ((float?)null));
			array[1] = InParams.ScreenType;
			array[2] = true;
			array[3] = true;
			instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "LevelFlowFadeInScreen", callback, array);
		}
		else
		{
			EventSystem.Instance.Emit<bool, System.Action>(EEventName.PlotViewBgFadeBlackScreen, p1: true, OnFadeComplete);
		}
	}

	private void OnFadeComplete()
	{
		FinishExecute(isSuccess: true);
	}
}
