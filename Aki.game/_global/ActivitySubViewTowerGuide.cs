using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewTowerGuide : ActivitySubViewBase
{
	private class ETowerGuideComponents
	{
		public const int LockLow1 = 0;

		public const int LockLow2 = 1;

		public const int LockLow3 = 2;

		public const int ClaimedLow = 3;

		public const int Progress1 = 4;

		public const int ButtonRolePreview1 = 5;

		public const int ButtonReward1 = 6;

		public const int ClaimedHigh = 7;

		public const int LockHigh1 = 8;

		public const int RewardLayout = 9;

		public const int Progress2 = 10;

		public const int ButtonReward2 = 11;

		public const int ButtonJump = 12;

		public const int ConditionPanel = 13;

		public const int TxtCondition = 14;

		public const int FinishedPanel = 15;

		public const int ButtonRolePreview2 = 16;

		public const int RoleName = 17;

		public const int Title = 18;

		public const int TxtDesc = 19;

		public const int TxtButton = 20;

		public const int PanelTime = 21;

		public const int TxtTime = 22;

		public const int ButtonLock = 23;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewTowerGuide _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewTowerGuide activitySubViewTowerGuide = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010a;
					}
					activitySubViewTowerGuide.ProgressComponent1 = new TowerGuideProgress();
					val2 = activitySubViewTowerGuide.ProgressComponent1.CreateByActorAsync(((UActorComponent)activitySubViewTowerGuide.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				activitySubViewTowerGuide.ProgressComponent2 = new TowerGuideProgress();
				val2 = activitySubViewTowerGuide.ProgressComponent2.CreateByActorAsync(((UActorComponent)activitySubViewTowerGuide.GetItem(10)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_010a;
				IL_010a:
				val.GetResult();
				activitySubViewTowerGuide.RewardLayout = new GenericLayout<ActivityTowerGuideRewardGrid, ITowerGuideRewardItem>((UUILayoutBase)(object)activitySubViewTowerGuide.GetHorizontalLayout(9), activitySubViewTowerGuide.CreateGridItem);
				activitySubViewTowerGuide.RemainTime = activitySubViewTowerGuide.GetText(22);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private int TrialRoleId;

	protected ETowerGuideViewState ViewState;

	private GenericLayout<ActivityTowerGuideRewardGrid, ITowerGuideRewardItem>? RewardLayout;

	private UUIText? RemainTime;

	private bool IsRemainTimeActive = true;

	private TowerGuideProgress? ProgressComponent1;

	private TowerGuideProgress? ProgressComponent2;

	private ActivityTowerGuideData? TowerGuideData => ActivityBaseData as ActivityTowerGuideData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIHorizontalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIButtonComponent)),
			(20, typeof(UUIText)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIText)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIButtonComponent)),
			(17, typeof(UUIText)),
			(18, typeof(UUIText)),
			(19, typeof(UUIText)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIText)),
			(23, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(ButtonRolePreviewClick)),
			(16, new Action(ButtonRolePreviewClick)),
			(6, new Action(ButtonReward1Click)),
			(11, new Action(ButtonReward2Click)),
			(12, new Action(ButtonJumpClick)),
			(23, new Action(ButtonLockClick))
		};
	}

	protected override void OnSetData()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ActivityTowerGuideRewardGrid CreateGridItem()
	{
		return new ActivityTowerGuideRewardGrid();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (TowerGuideData != null && id == TowerGuideData.Id)
		{
			OnRefreshView();
		}
	}

	protected override void OnStart()
	{
		SetTitlePart();
		SetRolePart();
		OnRefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		if (RewardLayout == null)
		{
			return;
		}
		foreach (ActivityTowerGuideRewardGrid layoutItem in RewardLayout.GetLayoutItemList())
		{
			AddChild(layoutItem);
		}
	}

	protected override void OnRefreshView()
	{
		if (TowerGuideData != null)
		{
			ETowerGuideViewState viewState = TowerGuideData.GetViewState();
			SetRemainTimeText();
			SetViewState(viewState);
		}
	}

	private void SetTitlePart()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (TowerGuideData != null)
		{
			GetText(18).SetText(TowerGuideData.GetTitle(), true);
			UUIText? text = GetText(19);
			Activity value = TowerGuideData.LocalConfig.Value;
			text.ShowTextNew(value.Desc);
		}
	}

	private void SetRolePart()
	{
		if (TowerGuideData != null)
		{
			TrialRoleId = TowerGuideData.TrialRoleId;
			RoleDataBase trialRoleData = TowerGuideData.GetTrialRoleData();
			if (trialRoleData != null)
			{
				GetText(17).SetText(trialRoleData.GetName(), true);
			}
		}
	}

	private void SetViewState(ETowerGuideViewState state)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		if (TowerGuideData != null)
		{
			ViewState = state;
			bool flag = state == ETowerGuideViewState.InActive;
			bool flag2 = state == ETowerGuideViewState.Active;
			bool uIActive = state == ETowerGuideViewState.Finished;
			GetItem(0).SetUIActive(flag);
			GetItem(1).SetUIActive(flag);
			GetItem(2).SetUIActive(flag);
			GetItem(8).SetUIActive(flag);
			GetItem(13).SetUIActive(flag);
			((ULGUIBehaviour)GetButton(23)).RootUIComp.Get().SetUIActive(flag);
			if (flag)
			{
				GetText(14).ShowTextNew(GetCurrentLockConditionText());
			}
			ETowerProgressState towerProgressState = TowerGuideData.GetTowerProgressState(1);
			ETowerProgressState towerProgressState2 = TowerGuideData.GetTowerProgressState(2);
			RefreshRewardLayout(flag, towerProgressState2 == ETowerProgressState.FinishedAndUnClaimed);
			ProgressComponent1.SetUiActive(towerProgressState == ETowerProgressState.Active);
			if (towerProgressState == ETowerProgressState.Active)
			{
				var (currentProgress, totalProgress) = TowerGuideData.GetTowerProgress(ETowerDifficultId.Low);
				ProgressComponent1.Refresh(currentProgress, totalProgress);
			}
			GetItem(3).SetUIActive(towerProgressState == ETowerProgressState.FinishedAndClaimed);
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(towerProgressState == ETowerProgressState.FinishedAndUnClaimed);
			ProgressComponent2.SetUiActive(towerProgressState2 == ETowerProgressState.Active);
			if (towerProgressState2 == ETowerProgressState.Active)
			{
				var (currentProgress2, totalProgress2) = TowerGuideData.GetTowerProgress(ETowerDifficultId.High);
				ProgressComponent2.Refresh(currentProgress2, totalProgress2);
			}
			GetItem(7).SetUIActive(towerProgressState2 == ETowerProgressState.FinishedAndClaimed);
			((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(towerProgressState2 == ETowerProgressState.FinishedAndUnClaimed);
			((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(flag2);
			if (flag2)
			{
				string text = (TowerGuideData.GetPreGuideQuestFinishState() ? "ReadyToFightText" : "JumpToQuestText");
				GetText(20).ShowTextNew(text);
			}
			GetItem(15).SetUIActive(uIActive);
		}
	}

	protected override void OnTimer(float gap)
	{
		SetRemainTimeText();
	}

	private void SetRemainTimeActive(bool isActive)
	{
		if (IsRemainTimeActive != isActive)
		{
			IsRemainTimeActive = isActive;
			GetItem(21).SetUIActive(isActive);
		}
	}

	private void SetRemainTimeText()
	{
		var (flag, text, _) = GetTimeVisibleAndRemainTime();
		SetRemainTimeActive(flag);
		if (flag && RemainTime != null)
		{
			RemainTime.SetText(text, true);
		}
	}

	private void RefreshRewardLayout(bool isLock, bool isReceivableVisible)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerGuideById = ActivityTowerGuideConfig.Instance.GetTowerGuideById(2);
		if (!towerGuideById.HasValue || RewardLayout == null)
		{
			return;
		}
		TowerGuide value = towerGuideById.Value;
		List<ITowerGuideRewardItem> list = new List<ITowerGuideRewardItem>();
		for (int i = 0; i < value.RewardItemLength; i++)
		{
			Nullable val = value.RewardItem(i);
			if (val.HasValue)
			{
				DicIntInt value2 = val.Value;
				int key = value2.Key;
				value2 = val.Value;
				int value3 = value2.Value;
				TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value3);
				list.Add(new TowerGuideRewardItem
				{
					Item = item,
					IsLock = isLock,
					IsReceivableVisible = isReceivableVisible
				});
			}
		}
		RewardLayout.RefreshByData(list);
	}

	private void ButtonRolePreviewClick()
	{
		RoleController instance = RoleController.Instance;
		int num = 1;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = TrialRoleId;
		instance.OpenRoleMainView(ERoleAgentType.Preview, 0, list);
	}

	private void ButtonReward1Click()
	{
		if (TowerGuideData != null && TowerGuideData.GetTowerProgressState(1) == ETowerProgressState.FinishedAndUnClaimed)
		{
			ActivityTowerGuideController.Instance.RequestTowerReward(ETowerDifficultId.Low);
		}
	}

	private void ButtonReward2Click()
	{
		if (TowerGuideData != null && TowerGuideData.GetTowerProgressState(2) == ETowerProgressState.FinishedAndUnClaimed)
		{
			ActivityTowerGuideController.Instance.RequestTowerReward(ETowerDifficultId.High);
		}
	}

	private void ButtonJumpClick()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			if (TowerGuideData != null)
			{
				if (!TowerGuideData.GetPreGuideQuestFinishState())
				{
					int unFinishPreGuideQuestId = TowerGuideData.GetUnFinishPreGuideQuestId();
					UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
				}
				else
				{
					TowerController.Instance.OpenTowerView();
				}
			}
		});
	}

	private void ButtonLockClick()
	{
		if (TowerGuideData != null)
		{
			ActivityController.Instance.OpenActivityConditionView(TowerGuideData.Id);
		}
	}
}
