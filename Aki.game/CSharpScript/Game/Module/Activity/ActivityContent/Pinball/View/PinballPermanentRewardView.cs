using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View;

public class PinballPermanentRewardView : UiTickViewBase
{
	private enum EComponents
	{
		ItemCaption,
		RewardItemScroll,
		RewardItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnTaskRewardBtnClick_003Eb__11_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballPermanentRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballPermanentRewardView pinballPermanentRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<int> claimablePermanentTaskIdList = pinballPermanentRewardView.ActivityData.GetClaimablePermanentTaskIdList();
					UniTask val = PinballController.Instance.RequestTaskRewardByTaskIds(pinballPermanentRewardView.ActivityData, claimablePermanentTaskIdList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnTaskRewardBtnClick_003Eb__11_0_003Ed>(ref val2, ref this);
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
				pinballPermanentRewardView.RefreshTaskLayout();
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
	private struct _003COnTaskRewardBtnClick_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballPermanentRewardView _003C_003E4__this;

		private void MoveNext()
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			PinballPermanentRewardView CS_0024_003C_003E8__locals2 = _003C_003E4__this;
			try
			{
				UiAsyncTask task = new UiAsyncTask("PinballPermanentRewardView.RequestTaskReward", [AsyncStateMachine(typeof(_003C_003COnTaskRewardBtnClick_003Eb__11_0_003Ed))] () =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003COnTaskRewardBtnClick_003Eb__11_0_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003COnTaskRewardBtnClick_003Eb__11_0_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				});
				UniTaskExtensions.Forget(CS_0024_003C_003E8__locals2.RunAsyncTask(task));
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

	private PinballActivityData? ActivityData;

	private GenericScrollViewNew<PinballPermanentRewardTaskItem, PinballTaskData> TaskLayout;

	public PinballPermanentRewardView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ActivityData = OpenParam as PinballActivityData;
		PopupCaptionItem popupCaptionItem = new PopupCaptionItem(GetItem(0));
		popupCaptionItem.SetCloseCallBack(OnCloseBtnClick);
		popupCaptionItem.SetHelpBtnActive(state: false);
		TaskLayout = new GenericScrollViewNew<PinballPermanentRewardTaskItem, PinballTaskData>(GetScrollViewWithScrollbar(1), CreateTaskItem);
		RefreshTaskLayout(isPlayAnim: true);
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
		if (id == ActivityData.Id)
		{
			RefreshTaskLayout();
		}
	}

	private void RefreshTaskLayout(bool isPlayAnim = false)
	{
		TaskLayout.RefreshByData(ActivityData.GetPermanentTaskList(), () =>
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
			if (scrollViewWithScrollbar != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
			}
		}, isPlayAnim);
	}

	private PinballPermanentRewardTaskItem CreateTaskItem()
	{
		return new PinballPermanentRewardTaskItem
		{
			OnTaskRewardClick = OnTaskRewardBtnClick
		};
	}

	[AsyncStateMachine(typeof(_003COnTaskRewardBtnClick_003Ed__11))]
	private UniTask OnTaskRewardBtnClick(int taskId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnTaskRewardBtnClick_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnTaskRewardBtnClick_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
