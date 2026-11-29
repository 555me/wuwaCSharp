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

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorParkourRewardView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int LoopScrollLayoutTab = 1;

		public const int ItemContent = 2;

		public const int ItemTab = 3;

		public const int LoopScrollLayoutTask = 4;

		public const int ItemContent2 = 5;

		public const int ItemTask = 6;

		public const int TextRemainTime = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiMotorParkourRewardView _003C_003E4__this;

		private IMultiMotorParkourRewardViewData _003CopenParam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiMotorParkourRewardView multiMotorParkourRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CopenParam_003E5__2 = multiMotorParkourRewardView.OpenParam as IMultiMotorParkourRewardViewData;
					multiMotorParkourRewardView.ActivityData = _003CopenParam_003E5__2.ActivityData;
					new PopupCaptionItem(multiMotorParkourRewardView.GetItem(0)).SetCloseCallBack(multiMotorParkourRewardView.OnCloseBtnClick);
					UUILoopScrollViewComponent? loopScrollViewComponent = multiMotorParkourRewardView.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)multiMotorParkourRewardView.GetItem(3)).GetOwner();
					multiMotorParkourRewardView.TabScrollView = new LoopScrollView<MultiMotorParkourTaskTabItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), multiMotorParkourRewardView.CreateTabItem);
					UUILoopScrollViewComponent? loopScrollViewComponent2 = multiMotorParkourRewardView.GetLoopScrollViewComponent(4);
					AActor owner2 = ((UActorComponent)multiMotorParkourRewardView.GetItem(6)).GetOwner();
					multiMotorParkourRewardView.TaskScrollView = new LoopScrollView<MultiMotorParkourTaskItem, MultiMotorTaskData>(loopScrollViewComponent2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null), multiMotorParkourRewardView.OnCreateTaskItem);
					List<int> list = new List<int>();
					List<MultiMotorLevelData>.Enumerator enumerator = multiMotorParkourRewardView.ActivityData.GetLevelDataList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							MultiMotorLevelData current = enumerator.Current;
							list.Add(current.LevelId);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					multiMotorParkourRewardView.TabList = new List<int>(list) { 0 };
					UniTask val = multiMotorParkourRewardView.TabScrollView.RefreshByDataAsync(multiMotorParkourRewardView.TabList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				multiMotorParkourRewardView.CurTabData = _003CopenParam_003E5__2.SelectLevelData.LevelId;
				multiMotorParkourRewardView.OnTabClickCallBack(multiMotorParkourRewardView.CurTabData);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CopenParam_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CopenParam_003E5__2 = null;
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

	private MultiMotorData ActivityData;

	private List<int> TabList = new List<int>();

	private int CurTabData;

	private LoopScrollView<MultiMotorParkourTaskTabItem, int> TabScrollView;

	private LoopScrollView<MultiMotorParkourTaskItem, MultiMotorTaskData> TaskScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
		EventSystem.Instance.Add(EEventName.MultiMotorRefresh, (Action)OnMultiMotorRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
		EventSystem.Instance.Remove(EEventName.MultiMotorRefresh, (Action)OnMultiMotorRefresh);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float delta)
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityData.EndShowTime, localTextNew);
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.SetText(remainTimeText, true);
		}
	}

	private void RefreshTaskLayout()
	{
		List<MultiMotorTaskData> taskList;
		if (CurTabData == 0)
		{
			taskList = ActivityData.GetGlobalTaskList();
		}
		else
		{
			ActivityData.LevelDataMap.TryGetValue(CurTabData, out MultiMotorLevelData value);
			taskList = value?.TaskList ?? new List<MultiMotorTaskData>();
		}
		TaskScrollView.RefreshByData(SortTaskList(taskList), keepContentPosition: false, () =>
		{
			TaskScrollView.ScrollToGridIndex(0);
		}, playGridAnim: true);
	}

	private List<MultiMotorTaskData> SortTaskList(List<MultiMotorTaskData> taskList)
	{
		return NoLinq.SortToList<MultiMotorTaskData>((IEnumerable<MultiMotorTaskData>)taskList, (Comparison<MultiMotorTaskData>)((MultiMotorTaskData left, MultiMotorTaskData right) =>
		{
			int num = ((!left.IsFinished) ? ((!left.IsReceived) ? 1 : 2) : 0);
			int value = ((!right.IsFinished) ? ((!right.IsReceived) ? 1 : 2) : 0);
			int num2 = num.CompareTo(value);
			return (num2 == 0) ? left.TaskId.CompareTo(right.TaskId) : num2;
		}));
	}

	private void OnRefreshCommonActivityRedDot(int uid)
	{
		TabScrollView.RefreshAllGridProxies();
		RefreshTaskLayout();
	}

	private void OnMultiMotorRefresh()
	{
		TabScrollView.RefreshAllGridProxies();
		RefreshTaskLayout();
	}

	private void OnTabClickCallBack(int data)
	{
		CurTabData = data;
		int gridIndex = TabList.IndexOf(data);
		TabScrollView.SelectGridProxy(gridIndex);
		RefreshTaskLayout();
	}

	private MultiMotorParkourTaskTabItem CreateTabItem()
	{
		return new MultiMotorParkourTaskTabItem
		{
			ActivityData = ActivityData,
			OnToggleCallback = OnTabClickCallBack
		};
	}

	private MultiMotorParkourTaskItem OnCreateTaskItem()
	{
		return new MultiMotorParkourTaskItem();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
