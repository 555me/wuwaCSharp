using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RewardTargetTabView : UiTabViewBase
{
	private class EComponentDefine
	{
		public const int TabRootItem = 0;

		public const int TabItem = 1;

		public const int Scroll = 2;

		public const int TargetItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardTargetTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardTargetTabView rewardTargetTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<TrackMoonTargetType> rewardTargetTabList = MoonChasingRewardModel.Instance.GetRewardTargetTabList();
					UniTask val = rewardTargetTabView.TabLayout.RefreshByDataAsync(rewardTargetTabView.CreateTabItemDataList(rewardTargetTabList));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__8>(ref val2, ref this);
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
				rewardTargetTabView.TabLayout.GetLayoutItemByIndex(0).SetToggleState(bSelect: true, bFire: true);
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

	protected GenericLayout<RewardTargetTabItem, RewardTabData> TabLayout;

	private int CurrentTabIndex = -1;

	protected LoopScrollView<TaskItem, TaskData> LoopScroll;

	private List<TaskData> DataList = new List<TaskData>();

	private bool CanAccomplishTask = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		CanAccomplishTask = !(ExtraParams is bool flag) || flag;
		TabLayout = new GenericLayout<RewardTargetTabItem, RewardTabData>((UUILayoutBase)(object)GetHorizontalLayout(0), TabItemProxyCreate);
		LoopScroll = new LoopScrollView<TaskItem, TaskData>(GetLoopScrollViewComponent(2), (AUIBaseActor)((UActorComponent)GetItem(3)).GetOwner(), InitTargetItem);
	}

	private List<RewardTabData> CreateTabItemDataList(IReadOnlyList<TrackMoonTargetType> tabList)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		List<RewardTabData> list = new List<RewardTabData>();
		for (int i = 0; i < tabList.Count; i++)
		{
			RewardTabData rewardTabData = new RewardTabData();
			TrackMoonTargetType val = tabList[i];
			rewardTabData.NameTextId = val.Name;
			rewardTabData.Index = i;
			rewardTabData.ClickedCallback = TabCallBack;
			rewardTabData.RefreshRedDot = (int tabIndex) => MoonChasingRewardModel.Instance.GetTaskDataRedDotStateByTabId(tabIndex);
			list.Add(rewardTabData);
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__8))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		(GetTabBehavior<UiTabSequence>()?.GetLevelSequencePlayer())?.PlayLevelSequenceByName("Start");
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.TakenRewardTargetData, (Delegate)new Action<int>(TakenRewardTargetData));
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TakenRewardTargetData, (Delegate)new Action<int>(TakenRewardTargetData));
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIItem grid = LoopScroll.GetGrid(0);
		if (grid == null)
		{
			return null;
		}
		return new UUIItem[2] { grid, grid };
	}

	private void TakenRewardTargetData(int id)
	{
		if (MoonChasingRewardModel.Instance.GetTaskDataById(id) != null)
		{
			TabLayout.GetLayoutItemByIndex(CurrentTabIndex).RefreshRedDot();
			RefreshLoopScrollView(CurrentTabIndex);
		}
	}

	private TaskItem InitTargetItem()
	{
		return new TaskItem();
	}

	private RewardTargetTabItem TabItemProxyCreate()
	{
		return new RewardTargetTabItem();
	}

	private void TabCallBack(int index)
	{
		if (CurrentTabIndex != index && CurrentTabIndex != -1)
		{
			TabLayout.GetLayoutItemByIndex(CurrentTabIndex)?.SetToggleState(bSelect: false, bFire: false);
		}
		CurrentTabIndex = index;
		RefreshLoopScrollView(CurrentTabIndex);
	}

	private void RefreshLoopScrollView(int tabIndex)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		DataList.Clear();
		List<TaskData> taskDataByTabId = MoonChasingRewardModel.Instance.GetTaskDataByTabId(tabIndex + 1);
		taskDataByTabId.Sort(MoonChasingRewardModel.Instance.SortTaskData);
		if (!CanAccomplishTask)
		{
			foreach (TaskData item in taskDataByTabId)
			{
				TaskData taskData = item.DeepCopy(item);
				taskData.JumpId = 0;
				taskData.DoingTextId = "Moonfiesta_TargetDone";
				DataList.Add(taskData);
			}
		}
		else
		{
			DataList = taskDataByTabId;
		}
		UniTaskExtensions.Forget(LoopScroll.RefreshByDataAsync(DataList, keepContentPosition: false, playGridAnim: true));
	}
}
