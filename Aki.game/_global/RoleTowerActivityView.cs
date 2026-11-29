using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class RoleTowerActivityView : UiViewBase
{
	private static class EChildType
	{
		public const int TxtTitle = 0;

		public const int PnlTime = 1;

		public const int TxtTime = 2;

		public const int BtnBuff = 3;

		public const int BtnBuffRedDot = 4;

		public const int BtnRank = 5;

		public const int BtnRankRedDot = 6;

		public const int BtnReward = 7;

		public const int TxtRewardValue = 8;

		public const int BtnRewardRedDot = 9;

		public const int BtnLearn = 10;

		public const int TexRole = 11;

		public const int BtnLearnRedDot = 12;

		public const int BtnBattle = 13;

		public const int BtnBattleRedDot = 14;

		public const int UiItemCaption = 15;

		public const int PnlBattleLock = 16;
	}

	private TimerHandle? RefreshTimerHandle;

	private PopupCaptionItem? Caption;

	private int CurTeachGroupId;

	private int CurRoleGroupId;

	public RoleTowerActivityView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUITexture)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickBuff)),
			(5, new Action(OnClickRank)),
			(7, new Action(OnClickReward)),
			(10, new Action(OnClickLearn)),
			(13, new Action(OnClickBattle))
		};
	}

	protected override void OnStart()
	{
		if (OpenParam as bool? == true)
		{
			UiViewSequence.StartSequenceName = "StartZ";
		}
		Caption = new PopupCaptionItem(GetItem(15));
		Caption.SetCloseCallBack(() =>
		{
			CloseMe();
			if (GameModeController.Instance.IsInInstance())
			{
				RoleTowerModel.Instance.LeaveDungeon();
			}
		});
		RoleTowerModel.Instance.AddHomeBtnLeaveDungeonCallback(UiBehaviourHomeBtn);
		RefreshGroupButtons();
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam as bool? == true)
		{
			RoleTowerModel.Instance.NotifyActivityIntroStart();
		}
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeShow()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		GetActivityData()?.ReadFirstOpenPageRedDot();
		RefreshTitle();
		RefreshLimitReward();
		RefreshRedDots();
		UpdateRemainTime();
		RefreshTimerHandle = TimerSystem.Instance.Forever((TTimerAction)OnTimerRefresh, 500f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoleTowerRewardReceive, (Action)RefreshLimitReward);
		EventSystem.Instance.Add(EEventName.RoleTowerInfoUpdate, (Action)RefreshLimitReward);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnActivityRedDotRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleTowerRewardReceive, (Action)RefreshLimitReward);
		EventSystem.Instance.Remove(EEventName.RoleTowerInfoUpdate, (Action)RefreshLimitReward);
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnActivityRedDotRefresh);
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimer();
	}

	private void RefreshTitle()
	{
		string text = GetActivityData()?.GetTitleTextId();
		if (!string.IsNullOrEmpty(text))
		{
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				text2.ShowTextNew(text);
			}
		}
	}

	private void RefreshGroupButtons()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (RoleTowerLevelGroup groupCfg in RoleTowerModel.Instance.GetGroupCfgList())
		{
			RoleTowerLevelGroup current = groupCfg;
			if (current.Type == 1)
			{
				num = current.Id;
			}
			else if (current.Type == 2)
			{
				num2 = current.Id;
			}
		}
		CurTeachGroupId = num;
		CurRoleGroupId = num2;
		UUIButtonComponent? button = GetButton(10);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(num > 0);
			}
		}
		UUIButtonComponent? button2 = GetButton(13);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(num2 > 0);
			}
		}
		bool uIActive = num2 > 0 && RoleTowerModel.Instance.IsGroupAllLocked(num2);
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshLimitReward()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (RoleTowerReward rewardCfg in RoleTowerModel.Instance.GetRewardCfgList())
		{
			RoleTowerReward current = rewardCfg;
			num2++;
			RoleTowerRewardData? rewardState = RoleTowerModel.Instance.GetRewardState(current.Id);
			if (rewardState != null && rewardState.State == ERoleTowerRewardState.Received)
			{
				num++;
			}
		}
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.SetText($"{num}/{num2}", true);
		}
	}

	private void RefreshRedDots()
	{
		ActivityRoleTowerData activityData = GetActivityData();
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(CurTeachGroupId > 0 && (activityData?.HasTeachRedDot() ?? false));
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(CurRoleGroupId > 0 && (activityData?.HasNewLevelRedDot(ActivityRoleTowerData.ENewLevelRedDotDepth.RoleGroupButton) ?? false));
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(activityData?.HasAnyNewRecordRedDot() ?? false);
		}
		UUIItem? item4 = GetItem(9);
		if (item4 != null)
		{
			item4.SetUIActive(RoleTowerModel.Instance.HasAnyRedDot());
		}
	}

	private void OnActivityRedDotRefresh(int activityId)
	{
		if (activityId == GetActivityData()?.Id)
		{
			RefreshRedDots();
		}
	}

	private void OnTimerRefresh(float delta)
	{
		UpdateRemainTime();
	}

	private void UpdateRemainTime()
	{
		ActivityRoleTowerData activityData = GetActivityData();
		if (activityData == null)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		(bool, string, long) timeVisibleAndRemainTime = ActivityModel.Instance.GetTimeVisibleAndRemainTime(activityData);
		bool item2 = timeVisibleAndRemainTime.Item1;
		string item3 = timeVisibleAndRemainTime.Item2;
		UUIItem? item4 = GetItem(1);
		if (item4 != null)
		{
			item4.SetUIActive(item2);
		}
		if (item2)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(item3, true);
			}
		}
	}

	private void ClearTimer()
	{
		if (RefreshTimerHandle != null)
		{
			TimerSystem.Instance.Remove(RefreshTimerHandle);
			RefreshTimerHandle = null;
		}
	}

	private void OnClickBuff()
	{
		RoleTowerModel.Instance.OpenTokenCodexView();
	}

	private void OnClickRank()
	{
		RoleTowerModel.Instance.OpenRankView(0);
	}

	private void OnClickReward()
	{
		RoleTowerModel.Instance.OpenRewardView();
	}

	private void OnClickLearn()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (CurTeachGroupId > 0)
		{
			GetActivityData()?.ClearTeachRedDot();
			IReadOnlyList<RoleTowerLevel> levelCfgListByGroup = RoleTowerModel.Instance.GetLevelCfgListByGroup(CurTeachGroupId);
			int num;
			if (levelCfgListByGroup.Count <= 0)
			{
				num = 0;
			}
			else
			{
				RoleTowerLevel val = levelCfgListByGroup[0];
				num = val.Id;
			}
			int num2 = num;
			bool isFromSave = RoleTowerModel.Instance.GetLevelState(num2)?.HasSave ?? false;
			RoleTowerModel.Instance.OpenPrepareView(num2, isFromSave);
		}
	}

	private void OnClickBattle()
	{
		if (CurRoleGroupId > 0)
		{
			if (RoleTowerModel.Instance.IsGroupAllLocked(CurRoleGroupId))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RoleTowerLevelGroupLockTips");
			}
			else
			{
				RoleTowerModel.Instance.OpenLevelSelectView(CurRoleGroupId);
			}
		}
	}

	private ActivityRoleTowerData? GetActivityData()
	{
		return ActivityRoleTowerController.Instance.Data;
	}
}
