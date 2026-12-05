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

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourRewardView(UiViewInfo info) : UiTickViewBase(info)
{
	public interface IMotorParkourRewardViewData
	{
		MotorParkourActivityData ActivityData { get; set; }

		MotorParkourLevelData SelectLevelData { get; set; }
	}

	public class MotorParkourRewardViewData : IMotorParkourRewardViewData
	{
		public MotorParkourActivityData ActivityData { get; set; }

		public MotorParkourLevelData SelectLevelData { get; set; }
	}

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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorParkourRewardView _003C_003E4__this;

		private IMotorParkourRewardViewData _003CopenParam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorParkourRewardView motorParkourRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CopenParam_003E5__2 = motorParkourRewardView.OpenParam as IMotorParkourRewardViewData;
					motorParkourRewardView.ActivityData = _003CopenParam_003E5__2.ActivityData;
					new PopupCaptionItem(motorParkourRewardView.GetItem(0)).SetCloseCallBack(motorParkourRewardView.OnCloseBtnClick);
					UUILoopScrollViewComponent? loopScrollViewComponent = motorParkourRewardView.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)motorParkourRewardView.GetItem(3)).GetOwner();
					motorParkourRewardView.TabScrollView = new LoopScrollView<MotorParkourTaskTabItem, MotorParkourLevelData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), motorParkourRewardView.CreateTabItem);
					UUILoopScrollViewComponent? loopScrollViewComponent2 = motorParkourRewardView.GetLoopScrollViewComponent(4);
					AActor owner2 = ((UActorComponent)motorParkourRewardView.GetItem(6)).GetOwner();
					motorParkourRewardView.TaskScrollView = new LoopScrollView<MotorParkourTaskItem, MotorParkourTaskData>(loopScrollViewComponent2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null), motorParkourRewardView.OnCreateTaskItem);
					List<UniTask> list = new List<UniTask>();
					motorParkourRewardView.TabList = motorParkourRewardView.ActivityData.GetLevelDataList();
					list.Add(motorParkourRewardView.TabScrollView.RefreshByDataAsync(motorParkourRewardView.TabList));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				motorParkourRewardView.CurLevelData = _003CopenParam_003E5__2.SelectLevelData;
				motorParkourRewardView.OnTabClickCallBack(motorParkourRewardView.CurLevelData);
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

	private MotorParkourActivityData ActivityData;

	private List<MotorParkourLevelData> TabList = new List<MotorParkourLevelData>();

	private MotorParkourLevelData CurLevelData;

	private LoopScrollView<MotorParkourTaskTabItem, MotorParkourLevelData> TabScrollView;

	private LoopScrollView<MotorParkourTaskItem, MotorParkourTaskData> TaskScrollView;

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
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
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
		List<MotorParkourTaskData> taskList = CurLevelData.TaskList;
		TaskScrollView.RefreshByData(taskList, keepContentPosition: false, () =>
		{
			TaskScrollView.ScrollToGridIndex(0);
		}, playGridAnim: true);
	}

	private void OnRefreshCommonActivityRedDot(int _)
	{
		TabScrollView.RefreshAllGridProxies();
		RefreshTaskLayout();
	}

	private void OnTabClickCallBack(MotorParkourLevelData tab)
	{
		CurLevelData = tab;
		int gridIndex = TabList.FindIndex((MotorParkourLevelData motorParkourLevelData) => motorParkourLevelData.Id == CurLevelData.Id);
		TabScrollView.SelectGridProxy(gridIndex);
		RefreshTaskLayout();
	}

	private MotorParkourTaskTabItem CreateTabItem()
	{
		return new MotorParkourTaskTabItem
		{
			OnToggleCallback = OnTabClickCallBack
		};
	}

	private MotorParkourTaskItem OnCreateTaskItem()
	{
		return new MotorParkourTaskItem();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
