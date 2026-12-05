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

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightRewardView : UiTickViewBase
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int ScrollLayoutTab = 1;

		public const int ItemTab = 2;

		public const int ScrollReward = 3;

		public const int ItemReward = 4;

		public const int TextRemainTime = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightRewardView _003C_003E4__this;

		private List<MotorFightTaskTab> _003CtabList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightRewardView motorFightRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorFightRewardView.ActivityData = (MotorFightActivityData)motorFightRewardView.OpenParam;
					new PopupCaptionItem(motorFightRewardView.GetItem(0)).SetCloseCallBack(motorFightRewardView.OnCloseBtnClick);
					motorFightRewardView.TabLayout = new GenericScrollViewNew<MotorFightTaskTabItem, MotorFightTaskTab>(motorFightRewardView.GetScrollViewWithScrollbar(1), motorFightRewardView.CreateTabItem);
					motorFightRewardView.TaskLayout = new GenericScrollViewNew<MotorFightTaskItem, MotorFightTaskData>(motorFightRewardView.GetScrollViewWithScrollbar(3), motorFightRewardView.CreateTaskItem);
					_003CtabList_003E5__2 = motorFightRewardView.ActivityData.GetMotorFightTaskTabList();
					UniTask val = motorFightRewardView.TabLayout.RefreshByDataAsync(_003CtabList_003E5__2, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				MotorFightTaskTab val3 = _003CtabList_003E5__2[0];
				motorFightRewardView.OnTabClickCallBack(val3.Id);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtabList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtabList_003E5__2 = null;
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

	private MotorFightActivityData? ActivityData;

	private int CurrentTabId;

	private GenericScrollViewNew<MotorFightTaskTabItem, MotorFightTaskTab> TabLayout;

	private GenericScrollViewNew<MotorFightTaskItem, MotorFightTaskData> TaskLayout;

	public MotorFightRewardView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	protected override void OnTick(float delta)
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityData.EndShowTime, localTextNew);
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(remainTimeText, true);
		}
	}

	private void OnRefreshCommonActivityRedDot(int activityId)
	{
		if (activityId == ActivityData.Id)
		{
			TabLayout.RefreshByData(ActivityData.GetMotorFightTaskTabList(), () =>
			{
				OnTabClickCallBack(CurrentTabId);
			});
		}
	}

	private void RefreshTaskLayout(bool isPlayAnim = false)
	{
		TaskLayout.RefreshByData(ActivityData.GetTaskDataList(CurrentTabId), () =>
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
			if (scrollViewWithScrollbar != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
			}
		}, isPlayAnim);
	}

	private MotorFightTaskTabItem CreateTabItem()
	{
		return new MotorFightTaskTabItem
		{
			ActivityData = ActivityData,
			OnToggleClickCallBack = OnTabClickCallBack
		};
	}

	private void OnTabClickCallBack(int tabId)
	{
		CurrentTabId = tabId;
		TabLayout.SelectGridProxy(TabLayout.GetScrollItemByKey(tabId).GridIndex);
		RefreshTaskLayout(isPlayAnim: true);
	}

	private MotorFightTaskItem CreateTaskItem()
	{
		return new MotorFightTaskItem
		{
			OnRewardBtnClick = OnRewardBtnClick
		};
	}

	private void OnRewardBtnClick()
	{
		ActivityData.RequestTaskReward(CurrentTabId);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
