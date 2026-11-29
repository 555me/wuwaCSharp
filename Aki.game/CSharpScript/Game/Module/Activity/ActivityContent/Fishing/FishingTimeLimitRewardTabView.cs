using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingTimeLimitRewardTabView : UiTabViewBase
{
	private class EComponent
	{
		public const int WeaponPreview = 0;

		public const int TabLayout = 1;

		public const int TabItem = 2;

		public const int TaskLayout = 3;

		public const int TaskItem = 4;

		public const int ProgressItem = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingTimeLimitRewardTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingTimeLimitRewardTabView fishingTimeLimitRewardTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0175;
				}
				fishingTimeLimitRewardTabView.ActivityDataBase = fishingTimeLimitRewardTabView.ExtraParams as ActivityFishingData;
				if (fishingTimeLimitRewardTabView.ActivityDataBase != null)
				{
					List<UniTask> list = new List<UniTask>();
					fishingTimeLimitRewardTabView.TabLayout = new GenericLayout<FishingRewardTargetTabItem, FishingRewardTargetTabData>((UUILayoutBase)(object)fishingTimeLimitRewardTabView.GetHorizontalLayout(1), fishingTimeLimitRewardTabView.TabItemProxyCreate);
					fishingTimeLimitRewardTabView.TaskLayout = new GenericScrollViewNew<FishingRewardTaskItem, FishingTaskData>(fishingTimeLimitRewardTabView.GetScrollViewWithScrollbar(3), fishingTimeLimitRewardTabView.TaskItemProxyCreate);
					IReadOnlyList<FishingActivityGroup> rewardTargetTabList = fishingTimeLimitRewardTabView.ActivityDataBase.GetRewardTargetTabList();
					list.Add(fishingTimeLimitRewardTabView.TabLayout.RefreshByDataAsync(fishingTimeLimitRewardTabView.CreateTabItemDataList(rewardTargetTabList)));
					fishingTimeLimitRewardTabView.ProgressItem = new FishingRewardProgressPanel();
					list.Add(fishingTimeLimitRewardTabView.ProgressItem.CreateByActorAsync(((UActorComponent)fishingTimeLimitRewardTabView.GetItem(5)).GetOwner()));
					fishingTimeLimitRewardTabView.ProgressItem.OnClickToGet = fishingTimeLimitRewardTabView.OnClickGetProgressReward;
					fishingTimeLimitRewardTabView.AddChild(fishingTimeLimitRewardTabView.ProgressItem);
					fishingTimeLimitRewardTabView.WeaponItem = new ActivityWeaponDescribeComponent();
					list.Add(fishingTimeLimitRewardTabView.WeaponItem.CreateThenShowByActorAsync(((UActorComponent)fishingTimeLimitRewardTabView.GetItem(0)).GetOwner()));
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0175;
				}
				goto end_IL_000e;
				IL_0175:
				val.GetResult();
				fishingTimeLimitRewardTabView.TabLayout.GetLayoutItemByIndex(0)?.SetToggleState(bSelect: true, bFire: true);
				fishingTimeLimitRewardTabView.RefreshProgressItem();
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

	private GenericLayout<FishingRewardTargetTabItem, FishingRewardTargetTabData> TabLayout;

	private GenericScrollViewNew<FishingRewardTaskItem, FishingTaskData> TaskLayout;

	private ActivityWeaponDescribeComponent WeaponItem;

	private FishingRewardProgressPanel ProgressItem;

	private ActivityFishingData ActivityDataBase;

	private int CurrentTabIndex = -1;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		FishingActivity activityConfig = ActivityDataBase.GetActivityConfig();
		WeaponTrialData weaponTrialData = new WeaponTrialData();
		weaponTrialData.SetTrialId(activityConfig.PreviewWeaponId);
		WeaponItem.Refresh(weaponTrialData.GetItemId());
		WeaponItem.SetLookButtonVisible(bVisible: true);
		WeaponItem.BindWeaponPreviewFunction(new int[1] { activityConfig.PreviewWeaponId });
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.FishingTimeLimitRewardListRefresh, (Action)RefreshCurrentTaskLayout);
		EventSystem.Instance.Add(EEventName.FishingTimeLimitRewardProgressRefresh, (Action)RefreshProgressItem);
	}

	protected override void OnBeforeShow()
	{
		(GetTabBehavior<UiTabSequence>()?.GetLevelSequencePlayer())?.PlayLevelSequenceByName("Start");
	}

	protected override void OnBeforeHide()
	{
		(GetTabBehavior<UiTabSequence>()?.GetLevelSequencePlayer())?.PlayLevelSequenceByName("Close");
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FishingTimeLimitRewardListRefresh, (Action)RefreshCurrentTaskLayout);
		EventSystem.Instance.Remove(EEventName.FishingTimeLimitRewardProgressRefresh, (Action)RefreshProgressItem);
	}

	private FishingRewardTargetTabItem TabItemProxyCreate()
	{
		return new FishingRewardTargetTabItem();
	}

	private List<FishingRewardTargetTabData> CreateTabItemDataList(IEnumerable<FishingActivityGroup> tabList)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		List<FishingRewardTargetTabData> list = new List<FishingRewardTargetTabData>();
		int num = 0;
		foreach (FishingActivityGroup tab in tabList)
		{
			FishingActivityGroup current = tab;
			FishingRewardTargetTabData fishingRewardTargetTabData = new FishingRewardTargetTabData();
			fishingRewardTargetTabData.NameTextId = current.GroupName;
			fishingRewardTargetTabData.Index = num;
			fishingRewardTargetTabData.ClickedCallback = TabCallBack;
			fishingRewardTargetTabData.RefreshRedDot = (int tabIndex) => ActivityDataBase.GetTimeLimitTasksRedDotStateByGroupId(tabIndex);
			list.Add(fishingRewardTargetTabData);
			num++;
		}
		return list;
	}

	private void TabCallBack(int index)
	{
		if (CurrentTabIndex != index && CurrentTabIndex != -1)
		{
			TabLayout.GetLayoutItemByIndex(CurrentTabIndex)?.SetToggleState(bSelect: false, bFire: false);
		}
		CurrentTabIndex = index;
		RefreshTaskLayout(CurrentTabIndex, reset: true);
	}

	private FishingRewardTaskItem TaskItemProxyCreate()
	{
		return new FishingRewardTaskItem();
	}

	private void RefreshCurrentTaskLayout()
	{
		foreach (FishingRewardTargetTabItem layoutItem in TabLayout.GetLayoutItemList())
		{
			layoutItem.RefreshRedDot();
		}
		RefreshTaskLayout(CurrentTabIndex, reset: false);
	}

	private void RefreshTaskLayout(int tabIndex, bool reset)
	{
		ActivityTaskData[] timeLimitTasksByGroupId = ActivityDataBase.GetTimeLimitTasksByGroupId(tabIndex + 1);
		TaskLayout.RefreshByData(CreateTaskDataList(timeLimitTasksByGroupId), () =>
		{
			if (reset)
			{
				TaskLayout.ScrollToTop(0);
			}
		}, playGridAnim: true);
	}

	private List<FishingTaskData> CreateTaskDataList(IEnumerable<ActivityTaskData> taskDataList)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		List<FishingTaskData> list = new List<FishingTaskData>();
		foreach (ActivityTaskData taskData in taskDataList)
		{
			Nullable fishingActivityLimitTask = FishingConfig.Instance.GetFishingActivityLimitTask(taskData.Id);
			FishingTaskData fishingTaskData = new FishingTaskData();
			fishingTaskData.TaskId = taskData.Id;
			fishingTaskData.Status = taskData.Status;
			fishingTaskData.Current = taskData.Current;
			fishingTaskData.Target = taskData.Target;
			FishingActivityLimitTask value = fishingActivityLimitTask.Value;
			fishingTaskData.JumpId = value.JumpId;
			value = fishingActivityLimitTask.Value;
			fishingTaskData.TitleTextId = value.TaskName;
			RewardConfig instance = RewardConfig.Instance;
			value = fishingActivityLimitTask.Value;
			fishingTaskData.RewardList = instance.GetDropPackagePreviewItemList(value.DropId);
			fishingTaskData.ReceiveDelegate = TaskReceiveFunc;
			list.Add(fishingTaskData);
		}
		return list;
	}

	private void TaskReceiveFunc(int taskId)
	{
		ActivityFishingController.FishingActivityLimitRewardRequest(taskId);
	}

	private void RefreshProgressItem()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		FishingRewardProgressData[] allMilestoneReward = ActivityDataBase.GetAllMilestoneReward();
		int milestoneRewardMaxCount = ActivityDataBase.MilestoneRewardMaxCount;
		int milestoneRewardItemAccumulate = ActivityDataBase.MilestoneRewardItemAccumulate;
		UniTaskExtensions.Forget(ProgressItem.RefreshProgressItem(milestoneRewardItemAccumulate, milestoneRewardMaxCount, allMilestoneReward));
	}

	private void OnClickGetProgressReward()
	{
		int[] allAvailableGetMilestoneRewardIds = ActivityDataBase.GetAllAvailableGetMilestoneRewardIds();
		if (allAvailableGetMilestoneRewardIds.Length != 0)
		{
			ActivityFishingController.FishingActivityMilestoneRewardRequest(allAvailableGetMilestoneRewardIds);
		}
	}
}
