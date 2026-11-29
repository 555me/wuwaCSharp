using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public sealed class DiceGameTaskRewardView : UiTabViewBase
{
	private class EComponents
	{
		public const int TaskGroups = 0;

		public const int TaskScroll = 1;

		public const int TaskItem = 2;

		public const int ClaimButton = 3;

		public const int ExperienceTips = 4;

		public const int ExperienceText = 5;

		public const int ClaimButtonContainer = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClaimAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameTaskRewardView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTaskRewardView diceGameTaskRewardView = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0057;
				}
				ActivityBpData bpData = ActivityModel.Instance.GetBpData(diceGameTaskRewardView.ActivityId);
				List<int> claimableBpTaskIds = ActivityModel.Instance.GetClaimableBpTaskIds(diceGameTaskRewardView.ActivityId);
				if (!diceGameTaskRewardView.Pending && claimableBpTaskIds.Count != 0)
				{
					diceGameTaskRewardView.Pending = true;
					diceGameTaskRewardView.Refresh(bpData);
					goto IL_0057;
				}
				goto end_IL_000e;
				IL_0057:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = ActivityController.Instance.ClaimBpTaskRewardsAsync(diceGameTaskRewardView.ActivityId, claimableBpTaskIds).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CClaimAsync_003Ed__26>(ref val, ref this);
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
				}
				finally
				{
					if (num < 0)
					{
						diceGameTaskRewardView.Pending = false;
						if (!diceGameTaskRewardView.IsDestroyOrDestroying)
						{
							diceGameTaskRewardView.RefreshCurrent();
						}
					}
				}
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
	private struct _003COnBeforeHideAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameTaskRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTaskRewardView diceGameTaskRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				if (diceGameTaskRewardView.HideForTabSwitch)
				{
					diceGameTaskRewardView.HideForTabSwitch = false;
					if (diceGameTaskRewardView.UiViewSequence != null)
					{
						UniTask val2 = diceGameTaskRewardView.UiViewSequence.PlaySequenceAsync("HideView", new CustomPromise<bool>());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_009c;
					}
				}
				goto end_IL_000e;
				IL_009c:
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameTaskRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTaskRewardView CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = CS_0024_003C_003E8__locals13.GetScrollViewWithScrollbar(1);
					Func<DiceGameTaskRewardItem> gridProxyCreateFunction = () => new DiceGameTaskRewardItem();
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(2)).GetOwner();
					CS_0024_003C_003E8__locals13.Items = new GenericScrollViewNew<DiceGameTaskRewardItem, DiceGameTaskRewardData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					CS_0024_003C_003E8__locals13.TaskGroupTabs = new DiceGameTaskGroupTabs();
					CS_0024_003C_003E8__locals13.ClaimButton = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals13.TaskGroupTabs.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals13.ClaimButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals13.ClaimButton.SetLocalTextNew("PrefabTextItem_3220783542_Text");
				CS_0024_003C_003E8__locals13.ClaimButton.SetRedDotVisible(bVisible: false);
				CS_0024_003C_003E8__locals13.ClaimButton.SetFunction((int _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(CS_0024_003C_003E8__locals13.ClaimAsync());
				});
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

	private const string ClaimAllTextId = "PrefabTextItem_3220783542_Text";

	private const string ExperienceTipsTextId = "FateDice_Reward_Quest_NeedExp";

	private ButtonItem? ClaimButton;

	private DiceGameTaskGroupTabs? TaskGroupTabs;

	private GenericScrollViewNew<DiceGameTaskRewardItem, DiceGameTaskRewardData>? Items;

	private int ActivityId;

	private int SelectedGroupId;

	private bool Pending;

	private bool HasShown;

	private bool HideForTabSwitch;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnAfterShow()
	{
		ActivityId = ((ExtraParams is int num) ? num : 0);
		RefreshCurrent();
		UiViewSequence?.PlaySequence(HasShown ? "ShowView" : "Start");
		HasShown = true;
	}

	internal void PrepareHideForTabSwitch()
	{
		HideForTabSwitch = true;
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__15))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void AddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnSnapshotChanged;
	}

	protected override void RemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnSnapshotChanged;
	}

	protected override void OnBeforeDestroy()
	{
		Items?.GetGenericLayout()?.ClearChildren();
		Items = null;
		TaskGroupTabs = null;
		ClaimButton = null;
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (activityId == ActivityId && IsShowOrShowing)
		{
			RefreshCurrent();
		}
	}

	private void RefreshCurrent()
	{
		Refresh(ActivityModel.Instance.GetBpData(ActivityId));
	}

	private void Refresh(ActivityBpData? bpData)
	{
		List<DiceGameTaskRewardData> list = new List<DiceGameTaskRewardData>();
		ActivityBpRewardConfig activity = ActivityBpConfig.Instance.GetActivity(ActivityId);
		RefreshTaskGroups(activity, bpData);
		if (bpData != null)
		{
			Dictionary<int, ActivityBpTaskSnapshot> dictionary = new Dictionary<int, ActivityBpTaskSnapshot>();
			foreach (ActivityBpTaskSnapshot task in bpData.Tasks)
			{
				dictionary[task.Id] = task;
			}
			HashSet<int> hashSet = new HashSet<int>();
			if (activity != null)
			{
				for (int i = 0; i < activity.Tasks.Count; i++)
				{
					ActivityBpTaskConfig value = activity.Tasks[i];
					if ((SelectedGroupId <= 0 || value.GroupId == SelectedGroupId) && dictionary.TryGetValue(value.Id, out var value2))
					{
						list.Add(new DiceGameTaskRewardData(ActivityId, value2, value, i));
						hashSet.Add(value2.Id);
					}
				}
			}
			for (int j = 0; j < bpData.Tasks.Count; j++)
			{
				ActivityBpTaskSnapshot activityBpTaskSnapshot = bpData.Tasks[j];
				if (SelectedGroupId <= 0 && !hashSet.Contains(activityBpTaskSnapshot.Id))
				{
					list.Add(new DiceGameTaskRewardData(ActivityId, activityBpTaskSnapshot, null, int.MaxValue - bpData.Tasks.Count + j));
				}
			}
		}
		list.Sort((DiceGameTaskRewardData left, DiceGameTaskRewardData right) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			int num = GetTaskSortOrder(left.Task.Status).CompareTo(GetTaskSortOrder(right.Task.Status));
			return (num == 0) ? left.ConfigOrder.CompareTo(right.ConfigOrder) : num;
		});
		Items?.RefreshByData(list, () =>
		{
			Items.ScrollToTopByIndex(0);
		}, playGridAnim: true);
		RefreshClaimButton();
		RefreshExperienceTips(bpData, activity);
	}

	private void RefreshExperienceTips(ActivityBpData? bpData, ActivityBpRewardConfig? rewardConfig)
	{
		ActivityBpSnapshot activityBpSnapshot = bpData?.Bp;
		int item = DiceGameRewardEntryPanel.GetLevelProgress(activityBpSnapshot?.BpLevel ?? 0, rewardConfig?.BpLevels).MaxLevel;
		bool flag = activityBpSnapshot != null && activityBpSnapshot.BpLevel < item && activityBpSnapshot.NextNeedExp > 0;
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (flag)
		{
			long num = Math.Max(0L, activityBpSnapshot.NextNeedExp - activityBpSnapshot.BpExp);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "FateDice_Reward_Quest_NeedExp", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				num,
				activityBpSnapshot.BpLevel + 1
			}));
		}
	}

	private void RefreshClaimButton()
	{
		bool flag = ActivityModel.Instance.HasClaimableBpTask(ActivityId);
		bool flag2 = Pending | flag;
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		ClaimButton?.SetUiActive(flag2);
		bool enableClick = (!Pending && !ActivityController.Instance.IsBpTaskRewardPending()) & flag;
		ClaimButton?.SetEnableClick(enableClick);
	}

	private void RefreshTaskGroups(ActivityBpRewardConfig? rewardConfig, ActivityBpData? bpData)
	{
		IReadOnlyList<ActivityBpTaskGroupConfig> readOnlyList = rewardConfig?.TaskGroups;
		if (rewardConfig == null || readOnlyList == null || readOnlyList.Count == 0)
		{
			SelectedGroupId = 0;
			TaskGroupTabs?.SetUiActive(visibility: false);
			return;
		}
		bool flag = false;
		foreach (ActivityBpTaskGroupConfig item in readOnlyList)
		{
			if (item.Id == SelectedGroupId)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			SelectedGroupId = readOnlyList[0].Id;
		}
		TaskGroupTabs?.SetUiActive(visibility: true);
		TaskGroupTabs?.Refresh(readOnlyList, SelectedGroupId, bpData, rewardConfig.Tasks, SelectTaskGroup);
	}

	private void SelectTaskGroup(int groupId)
	{
		if (SelectedGroupId != groupId)
		{
			SelectedGroupId = groupId;
			RefreshCurrent();
		}
	}

	[AsyncStateMachine(typeof(_003CClaimAsync_003Ed__26))]
	private UniTask ClaimAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClaimAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClaimAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static EDiceGameTaskSortOrder GetTaskSortOrder(ConditionTaskState status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)status != 1)
		{
			if ((int)status == 2)
			{
				return EDiceGameTaskSortOrder.Claimed;
			}
			return EDiceGameTaskSortOrder.InProgress;
		}
		return EDiceGameTaskSortOrder.Claimable;
	}
}
