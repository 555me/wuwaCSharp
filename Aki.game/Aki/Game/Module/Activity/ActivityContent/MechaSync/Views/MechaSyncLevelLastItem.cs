using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncLevelLastItem : UiPanelBase
{
	private enum EComponents
	{
		BtnSelf,
		TxtName,
		PnlLock,
		TxtTime,
		PnlRecord,
		TxtNum,
		TxtTips,
		ItemRedDot
	}

	private MechaSyncLevelInfo LevelInfo;

	private bool TimeLocked;

	private ActivityMechaSyncData? ActivityData => ActivityMechaSyncController.Instance.MyActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickSelf));
		BtnBindInfo = list2;
	}

	public void SetData(MechaSyncLevelInfo levelInfo)
	{
		LevelInfo = levelInfo;
	}

	protected override void OnAfterShow()
	{
		RefreshView();
	}

	public void RefreshView()
	{
		RefreshLevelName();
		RefreshState();
		RefreshRedDot();
	}

	private void RefreshLevelName()
	{
		string levelNameKey = MechaSyncUtil.GetLevelNameKey(LevelInfo.LevelId);
		if (!string.IsNullOrEmpty(levelNameKey))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), levelNameKey);
		}
	}

	private void RefreshState()
	{
		bool flag = MechaSyncUtil.IsLevelLocked(LevelInfo);
		TimeLocked = MechaSyncUtil.GetLevelUnlockRemainTime(LevelInfo) > 0.0;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			RefreshLockTime();
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (!flag)
		{
			bool flag2 = LevelInfo.BestScore > 0;
			UUIText? text = GetText(5);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(flag2);
			}
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.SetText(LevelInfo.BestScore.ToString(), true);
			}
			UUIText? text3 = GetText(6);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(!flag2);
			}
		}
	}

	private void RefreshLockTime()
	{
		EMechaSyncLevelLockState levelLockState = MechaSyncUtil.GetLevelLockState(LevelInfo, ActivityData);
		UUIText text = GetText(3);
		if ((levelLockState & EMechaSyncLevelLockState.Time) != 0)
		{
			string text2 = TimeUtil.Instance.GetRemainTimeDataFormat(MechaSyncUtil.GetLevelUnlockRemainTime(LevelInfo)).CountDownText ?? string.Empty;
			if (text != null)
			{
				text.SetText(text2, true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "MechaSync_PreLevelRequired");
		}
	}

	public bool RefreshTimeLock()
	{
		if (!TimeLocked)
		{
			return false;
		}
		if (MechaSyncUtil.GetLevelUnlockRemainTime(LevelInfo) > 0.0)
		{
			RefreshLockTime();
			return false;
		}
		RefreshState();
		RefreshRedDot();
		return true;
	}

	private void RefreshRedDot()
	{
		ActivityMechaSyncData myActivityData = ActivityMechaSyncController.Instance.MyActivityData;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(myActivityData?.HasNewLevelRedDot(LevelInfo.LevelId) ?? false);
		}
	}

	private void OnClickSelf()
	{
		EMechaSyncLevelLockState levelLockState = MechaSyncUtil.GetLevelLockState(LevelInfo, ActivityData);
		if (MechaSyncUtil.IsLevelLocked(LevelInfo))
		{
			string text = string.Empty;
			if ((levelLockState & EMechaSyncLevelLockState.Time) != 0)
			{
				text = "MechaSync_ClickUnlockTipsTime";
			}
			else if ((levelLockState & EMechaSyncLevelLockState.FormerLevel) != 0)
			{
				text = "MechaSync_ClickUnlockTipsFormerLevel";
			}
			if (!string.IsNullOrEmpty(text))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(text);
			}
		}
		else
		{
			ActivityData?.SetNewLevelEnterState(LevelInfo.LevelId, isRead: true);
			UiManager.Instance.OpenView(EUiViewName.ActivityMechaSyncLevelDetailView, LevelInfo.LevelId);
		}
	}
}
