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

public class FloroRanchPermanentRewardView : UiViewBase
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int LayoutTask = 1;

		public const int ItemTask = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchPermanentRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchPermanentRewardView floroRanchPermanentRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData();
					PopupCaptionItem popupCaptionItem = new PopupCaptionItem(floroRanchPermanentRewardView.GetItem(0));
					popupCaptionItem.SetTitle(activityData.GetTitle());
					popupCaptionItem.SetHelpBtnActive(state: false);
					popupCaptionItem.SetCloseCallBack(floroRanchPermanentRewardView.OnCloseBtnClick);
					floroRanchPermanentRewardView.TaskLayout = new GenericLayout<FloroRanchTaskItem, FloroRanchTaskData>((UUILayoutBase)(object)floroRanchPermanentRewardView.GetVerticalLayout(1), floroRanchPermanentRewardView.CreateTaskItem);
					List<FloroRanchTaskData> permanentTaskData = FloroRanchModel.Instance.GetActivityData().GetPermanentTaskData();
					UniTask val = floroRanchPermanentRewardView.TaskLayout.RefreshByDataAsync(permanentTaskData, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private GenericLayout<FloroRanchTaskItem, FloroRanchTaskData> TaskLayout;

	public FloroRanchPermanentRewardView(UiViewInfo info)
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
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshTaskLayout);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshTaskLayout));
	}

	private void OnRefreshTaskLayout(int activityId)
	{
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData();
		if (activityData.Id == activityId)
		{
			List<FloroRanchTaskData> permanentTaskData = activityData.GetPermanentTaskData();
			TaskLayout.RefreshByData(permanentTaskData, null, playGridAnim: true);
			EventSystem.Instance.Emit(EEventName.RefreshActivityTab, activityData.Id);
		}
	}

	private FloroRanchTaskItem CreateTaskItem()
	{
		return new FloroRanchTaskItem
		{
			OnGetBtnClick = OnTaskClickCallBack
		};
	}

	private void OnTaskClickCallBack()
	{
		List<int> floroRanchReceivableTaskIds = FloroRanchModel.Instance.GetActivityData().GetFloroRanchReceivableTaskIds(isLimitTask: false);
		FloroRanchController.Instance.RequestTaskReward(floroRanchReceivableTaskIds.ToArray());
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
