using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerNewSubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckUpdateDataAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerNewSubView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerNewSubView wheelTowerNewSubView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0073;
				}
				if (wheelTowerNewSubView.ShouldUpdateData())
				{
					val = ActivityController.Instance.RequestActivityData().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckUpdateDataAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0073;
				}
				goto end_IL_000e;
				IL_0073:
				val.GetResult();
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerNewSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerNewSubView wheelTowerNewSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerNewSubView.CommonActivityInfo = new WheelTowerNewSubViewGeneralInfo();
					wheelTowerNewSubView.CommonActivityInfo.SetData(wheelTowerNewSubView.ActivityBaseData);
					wheelTowerNewSubView.RewardButton = new ActivityCircleButtonItem();
					wheelTowerNewSubView.SeasonRewardButton = new ActivityCircleButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						wheelTowerNewSubView.CommonActivityInfo.CreateThenShowByActorAsync(((UActorComponent)wheelTowerNewSubView.GetItem(0)).GetOwner()),
						wheelTowerNewSubView.RewardButton.CreateThenShowByActorAsync(((UActorComponent)wheelTowerNewSubView.GetItem(4)).GetOwner()),
						wheelTowerNewSubView.SeasonRewardButton.CreateThenShowByActorAsync(((UActorComponent)wheelTowerNewSubView.GetItem(1)).GetOwner()),
						wheelTowerNewSubView.CheckUpdateDataAsync(),
						WheelTowerController.Instance.RequestMedalInfo()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	private WheelTowerNewSubViewGeneralInfo? CommonActivityInfo;

	private ActivityCircleButtonItem? SeasonRewardButton;

	private ActivityCircleButtonItem? RewardButton;

	private bool IsUpdatingData;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CommonActivityInfo?.SetClickFunc((ActivityBaseData? _) =>
		{
			OnClickEnter();
		});
		CommonActivityInfo?.SetBtnText("PrefabTextItem_3920397242_Text");
		RewardButton?.SetOnClick(OnClickReward);
		SeasonRewardButton?.SetOnClick(OnClickSeasonReward);
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIText? text2 = GetText(9);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		OnRefreshView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRedDotRefresh));
	}

	protected override void OnRefreshView()
	{
		WheelTowerData obj = ActivityBaseData as WheelTowerData;
		bool flag = obj?.IsUnLock() ?? false;
		bool flag2 = obj?.IsInCycle() ?? false;
		if (!flag || !flag2)
		{
			RefreshUnlockState();
			return;
		}
		RefreshRewardButton();
		RefreshFunctionButton();
		RefreshScorePanel();
		CommonActivityInfo?.OnRefreshView();
	}

	protected override void OnTimer(float gap)
	{
		RefreshUnlockTimeText();
		CheckUpdateData();
	}

	private void OnRedDotRefresh(int activityId)
	{
		if (activityId == ActivityBaseData?.Id)
		{
			OnRefreshView();
		}
	}

	private bool ShouldUpdateData()
	{
		if (!(ActivityBaseData is WheelTowerData wheelTowerData) || IsUpdatingData)
		{
			return false;
		}
		double cycleBeginTime = wheelTowerData.CycleBeginTime;
		double cycleEndTime = wheelTowerData.CycleEndTime;
		if (cycleBeginTime == -1.0 && cycleEndTime == -1.0)
		{
			return false;
		}
		if (TimeUtil.Instance.GetServerTime() > cycleEndTime)
		{
			return true;
		}
		if (wheelTowerData.IsUnLock() && wheelTowerData.IsInCycleTime())
		{
			return !wheelTowerData.IsInCycle();
		}
		return false;
	}

	private void CheckUpdateData()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (ShouldUpdateData())
		{
			IsUpdatingData = true;
			UniTaskExtensions.ContinueWith<bool, bool>(ActivityController.Instance.RequestActivityData(), (Func<bool, bool>)((bool result) => IsUpdatingData = false));
		}
	}

	[AsyncStateMachine(typeof(_003CCheckUpdateDataAsync_003Ed__14))]
	private UniTask CheckUpdateDataAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckUpdateDataAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckUpdateDataAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshUnlockState()
	{
		SeasonRewardButton?.SetUiActive(visibility: false);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(7);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		ActivityFunctionalTypeA? activityFunctionalTypeA = CommonActivityInfo?.GetFunctional();
		activityFunctionalTypeA?.FunctionButton?.SetUiActive(visibility: false);
		activityFunctionalTypeA?.PanelLock?.SetUiActive(visibility: true);
		RefreshUnlockTimeText();
	}

	private void RefreshUnlockTimeText()
	{
		WheelTowerData obj = ActivityBaseData as WheelTowerData;
		if (obj != null && obj.IsInCycleTime())
		{
			CommonActivityInfo?.RefreshFunction();
			return;
		}
		CommonActivityInfo?.GetFunctional()?.SetLockConditionButtonVisible(bVisible: false);
		string nextCycleRemainTime = WheelTowerModel.Instance.GetNextCycleRemainTime();
		if (string.IsNullOrEmpty(nextCycleRemainTime))
		{
			CommonActivityInfo?.GetFunctional()?.SetLockTextByTextId("WheelTower_NonCycle");
			return;
		}
		CommonActivityInfo?.GetFunctional()?.SetLockTextByTextId("WheelTower_TimeLimit", nextCycleRemainTime);
	}

	private void RefreshRewardButton()
	{
		WheelTowerData wheelTowerData = ActivityBaseData as WheelTowerData;
		bool flag = wheelTowerData?.IsUnLock() ?? false;
		RewardButton?.SetUiActive(flag);
		SeasonRewardButton?.SetUiActive(flag);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag && wheelTowerData != null)
		{
			SeasonRewardButton?.SetSubText($"{wheelTowerData.GetReceivedSeasonRewardIds().Count}/{wheelTowerData.GetSeasonTaskList().Count}");
			SeasonRewardButton?.SetRedDotVisible(wheelTowerData.ShouldShowSeasonRewardRedDot());
			RewardButton?.SetSubText($"{wheelTowerData.GetCurrentRewardProgress()}/{wheelTowerData.GetTotalRewardProgress()}");
			RewardButton?.SetRedDotVisible(wheelTowerData.ShouldShowRewardRedDot());
		}
	}

	private void RefreshFunctionButton()
	{
		if (ActivityBaseData is WheelTowerData wheelTowerData)
		{
			bool functionRedDotVisible = wheelTowerData.CheckFirstOpenPage() || WheelTowerModel.Instance.HasUnreadSeasonMedalRedDot(wheelTowerData.SeasonId);
			CommonActivityInfo?.SetFunctionRedDotVisible(functionRedDotVisible);
		}
	}

	private void RefreshScorePanel()
	{
		if (ActivityBaseData is WheelTowerData wheelTowerData)
		{
			bool flag = wheelTowerData.IsLevelUnlocked(endless: true);
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(!flag);
			}
			UUIItem? item2 = GetItem(7);
			if (item2 != null)
			{
				item2.SetUIActive(flag);
			}
			int totalScore = wheelTowerData.GetTotalScore(flag);
			UUIText? text = GetText(6);
			if (text != null)
			{
				text.SetText(totalScore.ToString(), true);
			}
			UUIText? text2 = GetText(8);
			if (text2 != null)
			{
				text2.SetText(totalScore.ToString(), true);
			}
		}
	}

	private void OnClickEnter()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (!WheelTowerModel.Instance.ActivityData.IsTowerUnlocked())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("WheelTower_TowerLocked");
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.WheelTowerMainView);
			}
		});
	}

	private void OnClickSeasonReward()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerSeasonRewardView, null, (bool success, int viewId) =>
		{
			if (success)
			{
				UiManager.Instance.GetViewByName(EUiViewName.CommonActivityView)?.AddChildViewById(viewId);
			}
		});
	}

	private void OnClickReward()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerLimitRewardView, null, (bool success, int viewId) =>
		{
			if (success)
			{
				UiManager.Instance.GetViewByName(EUiViewName.CommonActivityView)?.AddChildViewById(viewId);
			}
		});
	}
}
