using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterHallEntrance : UiPanelBase
{
	private enum EComponents
	{
		BtnEntrance,
		PnlLevelBg01,
		PnlLevelBg02,
		PnlContent,
		PnlLock,
		TxtName,
		ArtTxtLeft,
		ArtTxtRight,
		PnlChecked,
		ItemRedDot
	}

	private readonly Dictionary<int, string> BossEntranceUnlockTitleMap = new Dictionary<int, string>
	{
		{ 1, "RN_BOSS_Title_Unlock_1" },
		{ 2, "RN_BOSS_Title_Unlock_2" }
	};

	private int ViewBossId;

	public Action? OnEnterClick;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIArtText));
		num2++;
		span[num2] = (7, typeof(UUIArtText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickEntrance));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	public void DataInit()
	{
		RefreshView();
	}

	public void RefreshView()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		ViewBossId = RedNameMonsterUtil.GetLowestUncheckedBossId();
		bool flag = ViewBossId == 0;
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		RefreshRedDot();
		if (flag)
		{
			return;
		}
		Nullable redNameBossConfig = RedNameMonsterConfig.Instance.GetRedNameBossConfig(ViewBossId);
		if (!redNameBossConfig.HasValue)
		{
			return;
		}
		int clearedPointCount = RedNameMonsterUtil.GetClearedPointCount();
		(int Level, int NeedCount) bossLevelAndNeedCount = RedNameMonsterUtil.GetBossLevelAndNeedCount(ViewBossId);
		int item3 = bossLevelAndNeedCount.Level;
		int item4 = bossLevelAndNeedCount.NeedCount;
		bool flag2 = clearedPointCount < item4;
		UUIItem? item5 = GetItem(1);
		if (item5 != null)
		{
			item5.SetUIActive(item3 == 1);
		}
		UUIItem? item6 = GetItem(2);
		if (item6 != null)
		{
			item6.SetUIActive(item3 >= 2);
		}
		string text;
		if (!flag2)
		{
			text = BossEntranceUnlockTitleMap[Math.Min(item3, 2)];
		}
		else
		{
			RedNameBoss value = redNameBossConfig.Value;
			text = value.BossTitle;
		}
		string textStringId = text;
		LguiUtil.Instance.SetLocalTextNew(GetText(5), textStringId);
		UUIArtText? artText = GetArtText(6);
		if (artText != null)
		{
			((UUIItem)artText).SetUIActive(flag2);
		}
		UUIArtText? artText2 = GetArtText(7);
		if (artText2 != null)
		{
			((UUIItem)artText2).SetUIActive(flag2);
		}
		if (flag2)
		{
			UUIArtText? artText3 = GetArtText(6);
			if (artText3 != null)
			{
				artText3.SetText(clearedPointCount.ToString());
			}
			UUIArtText? artText4 = GetArtText(7);
			if (artText4 != null)
			{
				artText4.SetText("/" + item4);
			}
		}
		UUIItem? item7 = GetItem(4);
		if (item7 != null)
		{
			item7.SetUIActive(flag2);
		}
	}

	private void RefreshRedDot()
	{
		ActivityRedNameMonsterData myActivityData = ActivityRedNameMonsterController.Instance.MyActivityData;
		bool uIActive = ViewBossId != 0 && (myActivityData?.HasNewBossUnlockedRedDot(ViewBossId) ?? false);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void OnRefreshCommonActivityRedDot(int activityId)
	{
		if (activityId == ActivityRedNameMonsterController.Instance.MyActivityId)
		{
			RefreshView();
		}
	}

	private void OnClickEntrance()
	{
		OnEnterClick?.Invoke();
		UiManager.Instance.OpenView(EUiViewName.RedNameMonsterBattleHallView, ViewBossId);
	}
}
