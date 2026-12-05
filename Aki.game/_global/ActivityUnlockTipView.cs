using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityUnlockTipView : UiViewBase
{
	private static class EComponents
	{
		public const int Title = 0;
	}

	protected ActivityBaseData ActivityBaseData { get; set; }

	public ActivityUnlockTipView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}

	protected override void OnStart()
	{
		ActivityBaseData = OpenParam as ActivityBaseData;
		Refresh();
	}

	protected void Refresh()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Activity value = ActivityBaseData.LocalConfig.Value;
		SetTitle(value.Title);
	}

	protected void SetTitle(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId);
	}
}
