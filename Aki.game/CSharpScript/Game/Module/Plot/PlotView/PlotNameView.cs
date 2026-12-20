using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotNameView : UiViewBase
{
	private static class EChildComp
	{
		public const int TxtName = 0;

		public const int TxtTip = 1;

		public const int PnlOffset = 2;
	}

	private PlotNameViewParams? Params;

	private TimerHandle? CloseTimerId;

	public PlotNameView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Params = OpenParam as PlotNameViewParams;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetAnchorOffsetX(Params.OffsetX);
		}
		if (item != null)
		{
			item.SetAnchorOffsetY(Params.OffsetY);
		}
		string configTextByTable = PublicUtil.Instance.GetConfigTextByTable(ETableText.SpeakerName, Params.NameTextId);
		if (configTextByTable != null)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(configTextByTable, true);
			}
			string text2 = ConfigMultiTextLang.GetLocalTextNew(PublicUtil.Instance.GetConfigIdByTable(ETableText.SpeakerName, Params.NameTextId), "en") ?? "None";
			UUIText? text3 = GetText(1);
			if (text3 != null)
			{
				text3.SetText(text2, true);
			}
		}
	}

	protected override void OnAfterShow()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		RemoveCloseTimer();
		if (Params == null || !float.IsFinite(Params.DurationMs) || Params.DurationMs <= 0f)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)27, "PlotNameView 缺少有效的 OpenParam 或 DurationMs", default(ReadOnlySpan<(string, object)>));
			CloseTimerId = TimerSystem.Instance.Next((TTimerAction)OnCloseTimer, (Stat)null, (string)null);
			return;
		}
		CloseTimerId = ((Params.DurationMs < 20f) ? TimerSystem.Instance.Next((TTimerAction)OnCloseTimer, (Stat)null, (string)null) : TimerSystem.Instance.Delay((TTimerAction)OnCloseTimer, Params.DurationMs, (Stat)null, "PlotNameView", true, 1f));
		if (CloseTimerId == null)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)27, "PlotNameView 启动关闭计时器失败", default(ReadOnlySpan<(string, object)>));
			CloseTimerId = TimerSystem.Instance.Next((TTimerAction)OnCloseTimer, (Stat)null, (string)null);
		}
	}

	private void OnCloseTimer(float _)
	{
		CloseTimerId = null;
		CloseMe();
	}

	protected override void OnBeforeHide()
	{
		RemoveCloseTimer();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveCloseTimer();
	}

	private void RemoveCloseTimer()
	{
		if (CloseTimerId != null)
		{
			TimerSystem.Instance.Remove(CloseTimerId);
			CloseTimerId = null;
		}
	}
}
