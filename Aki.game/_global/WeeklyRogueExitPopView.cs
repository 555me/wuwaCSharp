using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeeklyRogueExitPopView : UiViewBase
{
	private class EWeeklyRogueExitPopDefine
	{
		public const int TxtCurRoom = 0;

		public const int BtnSettle = 1;

		public const int BtnExit = 2;

		public const int TxtTips = 3;
	}

	private ButtonItem? ButtonItemSettle;

	private ButtonItem? ButtonItemExit;

	public WeeklyRogueExitPopView(UiViewInfo info)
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

	protected override void OnStart()
	{
		ButtonItemSettle = new ButtonItem(GetItem(1));
		ButtonItemExit = new ButtonItem(GetItem(2));
		ButtonItemSettle.SetFunction(OnClickBtnSettle);
		ButtonItemExit.SetFunction(OnClickBtnExit);
		ButtonItemSettle.SetLocalTextNew("WeeklyRogue_ExitTip_button1");
		ButtonItemExit.SetLocalTextNew("WeeklyRogue_ExitTip_button2");
		int currentLayer = WeeklyRogueModel.Instance.CurrentLayer;
		int maxLayer = WeeklyRogueModel.Instance.MaxLayer;
		int currentScore = WeeklyRogueModel.Instance.CurrentScore;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "WeeklyRogue_ExitTip_CurRoom", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentLayer, maxLayer }));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "WeeklyRogue_ExitTip_Desc", new _003C_003Ez__ReadOnlySingleElementList<object>(currentScore));
	}

	private void OnClickBtnSettle(int _)
	{
		UiManager.Instance.CloseView(ViewInfo.Name, (bool success) =>
		{
			(ActivityManager.GetActivityController((ActivityType)36) as WeeklyRogueController)?.InstanceSettleRequest();
		});
	}

	private void OnClickBtnExit(int _)
	{
		WeeklyRogueController.Instance?.MarkAutoOpenDailyActivityWeekly();
		UiManager.Instance.CloseView(ViewInfo.Name, (bool success) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
		});
	}
}
