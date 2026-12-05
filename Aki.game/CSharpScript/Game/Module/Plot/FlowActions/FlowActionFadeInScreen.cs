using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionFadeInScreen : FlowActionBase
{
	protected override void OnExecute()
	{
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		FlowController.Instance.EnableSkip(enable: false);
		ActionParams val = ActionInfo.Params;
		FadeInScreen val2 = (FadeInScreen)(object)((val is FadeInScreen) ? val : null);
		PlotModel.Instance.IsFadeIn = true;
		PlotModel.Instance.BlackScreenType = EBlackScreenType.Plot;
		if (((val2 != null) ? val2.FadeBackground : null) != null)
		{
			PlotModel.Instance.BlackScreenType = EBlackScreenType.Ui;
			FadeBackgroundController.Instance.OpenFadeBackground(val2.FadeBackground);
			RecordAction();
			OnFadeComplete();
			return;
		}
		if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC && val2 != null && val2.TypeOverride.HasValue)
		{
			PlotModel.Instance.BlackScreenType = EBlackScreenType.Plot;
		}
		else
		{
			PlotModel.Instance.BlackScreenType = EBlackScreenType.Ui;
		}
		if (PlotModel.Instance.BlackScreenType == EBlackScreenType.Ui)
		{
			LevelLoadingController instance = LevelLoadingController.Instance;
			Action callback = OnFadeComplete;
			object[] array = new object[2];
			float? num;
			if (val2 == null)
			{
				num = null;
			}
			else
			{
				IEaseData ease = val2.Ease;
				num = ((ease != null) ? new float?(ease.Duration) : ((float?)null));
			}
			array[0] = num;
			array[1] = ((val2 != null) ? val2.ScreenType : ((Nullable)null)) ?? LevelLoadingController.Instance.CameraFade.ColorSearch();
			instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "FlowActionFadeInScreen", callback, array);
		}
		else
		{
			PlotController.Instance.PlotViewManager.PlotViewBgFadeBlackScreen(isFadeIn: true, OnFadeComplete);
		}
		RecordAction();
	}

	protected override void OnBackgroundExecute()
	{
		PlotModel.Instance.IsFadeIn = true;
		FinishExecute(isSuccess: true);
	}

	private void OnFadeComplete()
	{
		FinishExecute(isSuccess: true);
	}

	protected override void OnRollback(ActionRecord actionInfo, FlowContext context)
	{
		FadeBackgroundController.Instance.CloseFadeBackground();
		LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "FlowActionFadeInScreen_Rollback");
	}
}
