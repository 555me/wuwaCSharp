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

public class WheelTowerSubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckUpdateDataAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSubView _003C_003E4__this;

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
			WheelTowerSubView wheelTowerSubView = _003C_003E4__this;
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
				if (wheelTowerSubView.ShouldUpdateData())
				{
					val = ActivityController.Instance.RequestActivityData().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckUpdateDataAsync_003Ed__15>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSubView wheelTowerSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerSubView.CommonActivityInfo = new WheelTowerSubViewGeneralInfo();
					wheelTowerSubView.CommonActivityInfo.SetData(wheelTowerSubView.ActivityBaseData);
					wheelTowerSubView.RewardButton = new ActivityCircleButtonItem();
					wheelTowerSubView.NormalProgress = new WheelTowerProgressBar();
					wheelTowerSubView.EndlessProgress = new WheelTowerProgressBar();
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						wheelTowerSubView.CommonActivityInfo.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSubView.GetItem(0)).GetOwner()),
						wheelTowerSubView.RewardButton.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSubView.GetItem(1)).GetOwner()),
						wheelTowerSubView.NormalProgress.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSubView.GetItem(2)).GetOwner()),
						wheelTowerSubView.EndlessProgress.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSubView.GetItem(3)).GetOwner()),
						wheelTowerSubView.CheckUpdateDataAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private WheelTowerSubViewGeneralInfo? CommonActivityInfo;

	private ActivityCircleButtonItem? RewardButton;

	private WheelTowerProgressBar? NormalProgress;

	private WheelTowerProgressBar? EndlessProgress;

	private bool IsUpdatingData;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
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
		(ActivityBaseData as WheelTowerData)?.ReadRedDot();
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
		bool flag = wheelTowerData.IsUnLock();
		bool flag2 = wheelTowerData.IsInCycleTime();
		bool flag3 = wheelTowerData.IsInCycle();
		if (flag & flag2)
		{
			return !flag3;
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

	[AsyncStateMachine(typeof(_003CCheckUpdateDataAsync_003Ed__15))]
	private UniTask CheckUpdateDataAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckUpdateDataAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckUpdateDataAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshUnlockState()
	{
		RewardButton?.SetUiActive(visibility: false);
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
		if (flag && wheelTowerData != null)
		{
			RewardButton?.SetSubText($"{wheelTowerData.GetCurrentRewardProgress()}/{wheelTowerData.GetTotalRewardProgress()}");
			RewardButton?.SetRedDotVisible(wheelTowerData.ShouldShowRewardRedDot());
			NormalProgress?.Refresh(wheelTowerData.GetTotalScore(isEndless: false));
			EndlessProgress?.Refresh(wheelTowerData.GetTotalScore(isEndless: true));
		}
	}

	private void RefreshFunctionButton()
	{
		if (ActivityBaseData is WheelTowerData wheelTowerData)
		{
			CommonActivityInfo?.SetFunctionRedDotVisible(wheelTowerData.HasAnyLevelRedDot());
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
				UiManager.Instance.OpenView(EUiViewName.WheelTowerModeSelectView);
			}
		});
	}

	private void OnClickReward()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerRewardView, null, (bool success, int viewId) =>
		{
			if (success)
			{
				UiManager.Instance.GetViewByName(EUiViewName.CommonActivityView)?.AddChildViewById(viewId);
			}
		});
	}
}
