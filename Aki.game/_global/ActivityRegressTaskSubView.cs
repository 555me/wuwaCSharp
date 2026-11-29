using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityRegressTaskSubView : ActivityRegressTaskSubViewBase
{
	private class EComponents
	{
		public const int DynScrollView = 0;

		public const int RewardScrollView = 1;

		public const int PnlItem = 2;

		public const int TxtNum = 3;

		public const int PnlNor = 4;

		public const int PnlSenior = 5;

		public const int TexSeniorBg = 6;

		public const int LeftRedPoint = 7;

		public const int RightRedPoint = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressTaskSubView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressTaskSubView activityRegressTaskSubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010e;
					}
					activityRegressTaskSubView.TaskDynamicScrollItemList = new List<ActivityRegressTaskDynamicScrollItem>();
					activityRegressTaskSubView.ContentGenericLayout = new DynamicScrollView<ActivityRegressTaskDynamicScrollItem, ActivityRegressTaskDynamicItem, ActivityRegressTaskDynamicData>(activityRegressTaskSubView.GetUIDynScrollViewComponent(0), activityRegressTaskSubView.GetItem(2), new ActivityRegressTaskDynamicItem(), activityRegressTaskSubView.CreateItemFunc);
					val2 = ExploreProgressController.Instance.AllExploreProgressAsyncRequest().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				UniTask val3 = activityRegressTaskSubView.ContentGenericLayout.Init();
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_010e;
				IL_010e:
				val.GetResult();
				((UUIScrollViewComponent)activityRegressTaskSubView.GetUIDynScrollViewComponent(0)).OnScrollValueChange.Bind((Action<FVector2D>)activityRegressTaskSubView.OnScrollUpdateRedDot);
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

	private DynamicScrollView<ActivityRegressTaskDynamicScrollItem, ActivityRegressTaskDynamicItem, ActivityRegressTaskDynamicData>? ContentGenericLayout;

	private List<ActivityRegressTaskDynamicScrollItem>? TaskDynamicScrollItemList;

	private TimerHandle? RefreshTimerHandle;

	private GenericScrollViewNew<ActivityRegressTaskLayoutItemPanel, ActivityRegressTaskScoreRewardGridData>? RecallTaskScoreRewardLayout;

	private (int?, int?) MinAndMaxScoreRewardIndexTuple = (null, null);

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIDynScrollViewComponent)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>();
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

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		RefreshView();
	}

	protected override void OnUpdate()
	{
		RefreshView();
	}

	protected override void OnAfterHide()
	{
		base.OnAfterHide();
		ClearTimer();
	}

	protected override void OnBeforeDestroy()
	{
		if (ContentGenericLayout != null)
		{
			ContentGenericLayout.ClearChildren();
			ContentGenericLayout = null;
		}
		TaskDynamicScrollItemList = null;
	}

	private void ClearTimer()
	{
		if (TimerSystem.Instance.Has(RefreshTimerHandle))
		{
			TimerSystem.Instance.Remove(RefreshTimerHandle);
			RefreshTimerHandle = null;
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		RecallTaskScoreRewardLayout = new GenericScrollViewNew<ActivityRegressTaskLayoutItemPanel, ActivityRegressTaskScoreRewardGridData>(GetScrollViewWithScrollbar(1), InitScoreRewardGridItem);
	}

	private ActivityRegressTaskDynamicScrollItem CreateItemFunc(ActivityRegressTaskDynamicData data, UUIItem uiItem, int index)
	{
		ActivityRegressTaskDynamicScrollItem activityRegressTaskDynamicScrollItem = new ActivityRegressTaskDynamicScrollItem();
		TaskDynamicScrollItemList.Add(activityRegressTaskDynamicScrollItem);
		return activityRegressTaskDynamicScrollItem;
	}

	private ActivityRegressTaskLayoutItemPanel InitScoreRewardGridItem()
	{
		return new ActivityRegressTaskLayoutItemPanel();
	}

	private void RefreshScoreRewards()
	{
		UUIText? text = GetText(3);
		int regressTaskScore = ActivityRegressModel.Instance.ActivityData.GetRegressTaskScore();
		text.SetText($"x{regressTaskScore}", true);
		List<ActivityRegressTaskScoreRewardGridData> regressMainTaskScoreRewardGridDataArr = ActivityRegressModel.Instance.GetRegressMainTaskScoreRewardGridDataArr();
		int index = -1;
		for (int i = 0; i < regressMainTaskScoreRewardGridDataArr.Count; i++)
		{
			if (regressMainTaskScoreRewardGridDataArr[i].RewardState == ERegressRewardState.Reached)
			{
				index = i;
				break;
			}
		}
		if (index == -1)
		{
			for (int j = 0; j < regressMainTaskScoreRewardGridDataArr.Count; j++)
			{
				if (regressMainTaskScoreRewardGridDataArr[j].RewardState == ERegressRewardState.UnReach)
				{
					index = j;
					break;
				}
			}
		}
		index = ((index != -1) ? index : 0);
		RecallTaskScoreRewardLayout.RefreshByData(regressMainTaskScoreRewardGridDataArr, () =>
		{
			UUIItem itemByIndex = RecallTaskScoreRewardLayout.GetItemByIndex(index);
			RecallTaskScoreRewardLayout.LateScrollTo(itemByIndex);
		});
		RefreshMainTaskScoreRewardRedDotIndexes(regressMainTaskScoreRewardGridDataArr);
	}

	private void RefreshRegressTasks()
	{
		List<ActivityRegressTaskDynamicData> regressMainTaskGridDataGroupByTypeAndSortedArr = ActivityRegressModel.Instance.GetRegressMainTaskGridDataGroupByTypeAndSortedArr();
		ContentGenericLayout.RefreshByData(regressMainTaskGridDataGroupByTypeAndSortedArr.ToArray());
	}

	private void RefreshView()
	{
		RefreshScoreRewards();
		RefreshRegressTasks();
		GetItem(4).SetUIActive(ActivityRegressModel.Instance.Grade == ERegressGrade.Normal);
		GetItem(5).SetUIActive(ActivityRegressModel.Instance.Grade == ERegressGrade.Hyper);
		((UUIItem)GetTexture(6)).SetUIActive(ActivityRegressModel.Instance.Grade == ERegressGrade.Hyper);
	}

	private void RefreshMainTaskScoreRewardRedDotIndexes(List<ActivityRegressTaskScoreRewardGridData> gridDataList)
	{
		if (!ActivityRegressModel.Instance.ActivityData.CheckRegressScoreRewardReached())
		{
			MinAndMaxScoreRewardIndexTuple = (null, null);
			return;
		}
		int num = gridDataList.Count;
		int num2 = -1;
		for (int i = 0; i < gridDataList.Count; i++)
		{
			if (gridDataList[i].RewardState == ERegressRewardState.Reached)
			{
				if (i < num)
				{
					num = i;
				}
				if (i > num2)
				{
					num2 = i;
				}
			}
		}
		MinAndMaxScoreRewardIndexTuple = (num, num2);
	}

	private void OnScrollUpdateRedDot(FVector2D _)
	{
		if (!MinAndMaxScoreRewardIndexTuple.Item1.HasValue && !MinAndMaxScoreRewardIndexTuple.Item2.HasValue)
		{
			GetItem(7).SetUIActive(false);
			GetItem(8).SetUIActive(false);
			return;
		}
		int displayGridStartIndex = ContentGenericLayout.GetDisplayGridStartIndex();
		int displayGridEndIndex = ContentGenericLayout.GetDisplayGridEndIndex();
		int num = MinAndMaxScoreRewardIndexTuple.Item1 ?? displayGridStartIndex;
		int num2 = MinAndMaxScoreRewardIndexTuple.Item2 ?? displayGridEndIndex;
		GetItem(7).SetUIActive(num < displayGridStartIndex);
		GetItem(8).SetUIActive(num2 > displayGridEndIndex);
	}
}
