using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeeklyRogueResultCheckView : UiViewBase
{
	private class EWeeklyRogueResultCheckDefine
	{
		public const int TxtCurRoom = 0;

		public const int BtnSettle = 1;

		public const int BtnExit = 2;

		public const int TxtTips = 3;
	}

	private int CurrentInGameScore;

	private int MaxInGameScore;

	private ButtonItem? ButtonItemSettle;

	private ButtonItem? ButtonItemExit;

	public WeeklyRogueResultCheckView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		WeeklyRogueResultCheckData weeklyRogueResultCheckData = OpenParam as WeeklyRogueResultCheckData;
		CurrentInGameScore = weeklyRogueResultCheckData?.CurrentInGameScore ?? 0;
		MaxInGameScore = weeklyRogueResultCheckData?.MaxInGameScore ?? 0;
	}

	protected override void OnStart()
	{
		ButtonItemSettle = new ButtonItem(GetItem(1));
		ButtonItemExit = new ButtonItem(GetItem(2));
		ButtonItemSettle.SetFunction(OnClickBtnSettle);
		ButtonItemExit.SetFunction(OnClickBtnExit);
		ButtonItemSettle.SetLocalTextNew("WeRougeEndButtonBack");
		ButtonItemExit.SetLocalTextNew("WeRougeEndButtonQuit");
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "WeRouge_ExitCopyPopup", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { CurrentInGameScore, MaxInGameScore }));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "PrefabtextItem_Roguetuichu02_Text");
	}

	private void OnClickBtnSettle(int _)
	{
		CloseMe();
	}

	private void OnClickBtnExit(int _)
	{
		UiManager.Instance.CloseView(ViewInfo.Name, (bool success) =>
		{
			(ActivityManager.GetActivityController((ActivityType)36) as WeeklyRogueController)?.InstanceSettleRequest();
		});
	}
}
