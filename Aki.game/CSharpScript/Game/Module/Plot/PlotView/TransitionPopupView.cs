using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class TransitionPopupView : UiViewBase
{
	private static class EChildComp
	{
		public const int TitleText = 0;

		public const int ContentText = 1;
	}

	private bool IsHideBattleView;

	public bool IsLimitOperation;

	private float Duration;

	public TransitionPopupView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		TransitionPopupViewParams transitionPopupViewParams = OpenParam as TransitionPopupViewParams;
		UUIText text = GetText(0);
		UUIText text2 = GetText(1);
		if (transitionPopupViewParams?.Style != null)
		{
			var (tid, tid2) = GetStyleTexts(transitionPopupViewParams.Style);
			ShowText(text, tid);
			ShowText(text2, tid2);
		}
		else
		{
			Nullable val = ((transitionPopupViewParams != null && transitionPopupViewParams.BoardId.HasValue) ? ConfigTransitionPopupById.GetConfig(transitionPopupViewParams.BoardId.Value, true) : ((Nullable)null));
			if (val.HasValue)
			{
				TransitionPopup value = val.Value;
				ShowText(text, value.Title);
				value = val.Value;
				ShowText(text2, value.ContentText);
			}
			else
			{
				if (text != null)
				{
					((UUIItem)text).SetUIActive(false);
				}
				if (text2 != null)
				{
					((UUIItem)text2).SetUIActive(false);
				}
			}
		}
		if (transitionPopupViewParams == null || !transitionPopupViewParams.InPlot)
		{
			BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.Plot, null, 1);
			IsHideBattleView = true;
			IsLimitOperation = true;
		}
		Duration = transitionPopupViewParams?.Duration ?? PlotModel.Instance.PlotGlobalConfig.TransitionPopupTime;
	}

	private (string?, string?) GetStyleTexts(ITransitionPopupStyle style)
	{
		ITransitionPopupLeftTopTip val = (ITransitionPopupLeftTopTip)(object)((style is ITransitionPopupLeftTopTip) ? style : null);
		if (val == null)
		{
			ITransitionPopupLeftBottomTransition val2 = (ITransitionPopupLeftBottomTransition)(object)((style is ITransitionPopupLeftBottomTransition) ? style : null);
			if (val2 != null)
			{
				return (val2.TitleText, val2.ContentText);
			}
			return (null, null);
		}
		return (val.TitleText, val.ContentText);
	}

	private void ShowText(UUIText? textWidget, string? tid)
	{
		if (!string.IsNullOrEmpty(tid))
		{
			if (textWidget != null)
			{
				textWidget.ShowTextNew(tid);
			}
		}
		else if (textWidget != null)
		{
			((UUIItem)textWidget).SetUIActive(false);
		}
	}

	protected override void OnAfterShow()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			CloseMe();
		}), Duration * 1000f, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnBeforeDestroy()
	{
		if (IsHideBattleView)
		{
			BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.Plot, 1);
		}
		IsLimitOperation = false;
		IsHideBattleView = false;
	}
}
