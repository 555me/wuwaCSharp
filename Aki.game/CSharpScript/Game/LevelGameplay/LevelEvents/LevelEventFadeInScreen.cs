using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventFadeInScreen : LevelEventBase
{
	private bool KeepFadeAfterTreeEnd;

	public LevelEventFadeInScreen(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Invalid comparison between Unknown and I4
		if (inParams == null)
		{
			return;
		}
		int? num = null;
		FadeInScreen val = (FadeInScreen)(object)((inParams is FadeInScreen) ? inParams : null);
		if (val.KeepFadeAfterTreeEnd == true)
		{
			KeepFadeAfterTreeEnd = val.KeepFadeAfterTreeEnd.Value;
		}
		if (!KeepFadeAfterTreeEnd && context != null && context.Type == EGeneralContextType.GeneralLogicTree && context is GeneralLogicTreeContext generalLogicTreeContext && (int)generalLogicTreeContext.BtType == 2)
		{
			num = generalLogicTreeContext.TreeConfigId;
			Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "玩法内开启黑幕：", new ReadOnlySpan<(string, object)>(("treeId", (object)generalLogicTreeContext.TreeConfigId)));
		}
		PlotModel.Instance.IsFadeIn = true;
		CameraModel.Instance?.MainModel.FightCamera?.LogicComponent?.ExitCameraHook(fadeOut: false);
		if (val.FadeBackground != null)
		{
			PlotModel.Instance.BlackScreenType = EBlackScreenType.Ui;
			FadeBackgroundController.Instance.OpenFadeBackground(val.FadeBackground);
			FinishExecute(value: true);
			return;
		}
		if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC && val.TypeOverride.HasValue)
		{
			PlotModel.Instance.BlackScreenType = EBlackScreenType.Plot;
		}
		else
		{
			PlotModel.Instance.BlackScreenType = EBlackScreenType.Ui;
		}
		if (PlotModel.Instance.BlackScreenType == EBlackScreenType.Ui)
		{
			Nullable screenType = val.ScreenType;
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
			Action callback = () =>
			{
				FinishExecute(value: true);
			};
			object[] array = new object[5];
			float? num2;
			if (val == null)
			{
				num2 = null;
			}
			else
			{
				IEaseData ease = val.Ease;
				num2 = ((ease != null) ? new float?(ease.Duration) : ((float?)null));
			}
			array[0] = num2;
			array[1] = val.ScreenType;
			array[2] = true;
			array[3] = true;
			array[4] = num;
			instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, null, callback, array);
		}
		else
		{
			EventSystem.Instance.Emit<bool, Action>(EEventName.PlotViewBgFadeBlackScreen, p1: true, OnFadeComplete);
		}
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	private void OnFadeComplete()
	{
		FinishExecute(value: true);
	}

	protected override void OnUpdateGuarantee()
	{
		if (!KeepFadeAfterTreeEnd)
		{
			GuaranteeActionInfo p = new GuaranteeActionInfo
			{
				Name = EGuaranteeAction.ActionBlackScreenFadeOut
			};
			EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.AddGuaranteeAction, Type, BaseContext, p, null);
		}
		else
		{
			GuaranteeActionInfo p2 = new GuaranteeActionInfo
			{
				Name = EGuaranteeAction.ActionBlackScreenFadeOut
			};
			EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.RemGuaranteeAction, Type, BaseContext, p2, null);
		}
	}

	protected override void OnReset()
	{
		KeepFadeAfterTreeEnd = false;
	}
}
