using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrLimitTaskMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int TextTitle = 1;

		public const int TextDesc = 2;

		public const int LoopScrollViewReward = 3;

		public const int PanelReward = 4;

		public const int TextTime = 5;

		public const int PanelTime = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateTaskScroll_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrLimitTaskMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrLimitTaskMainView infrLimitTaskMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILoopScrollViewComponent? loopScrollViewComponent = infrLimitTaskMainView.GetLoopScrollViewComponent(3);
					AActor owner = ((UActorComponent)infrLimitTaskMainView.GetItem(4)).GetOwner();
					infrLimitTaskMainView.TaskScroll = new LoopScrollView<InfrLimitTaskItem, InfrastructureLimitTaskData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), infrLimitTaskMainView.CreateTaskItem);
					List<InfrastructureLimitTaskData> data = InfrastructureModel.Instance.GetActivityData()?.GetActivityTaskDataList() ?? new List<InfrastructureLimitTaskData>();
					UniTask val = infrLimitTaskMainView.TaskScroll.RefreshByDataAsync(data, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTaskScroll_003Ed__8>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrLimitTaskMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrLimitTaskMainView infrLimitTaskMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						infrLimitTaskMainView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)infrLimitTaskMainView.GetItem(0)).GetOwner()),
						infrLimitTaskMainView.CreateTaskScroll()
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

	private readonly PopupCaptionItem CaptionItem = new PopupCaptionItem();

	private LoopScrollView<InfrLimitTaskItem, InfrastructureLimitTaskData> TaskScroll;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.InfrastructureActivityTaskDataUpdate, (Action)OnInfrastructureActivityTaskDataUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.InfrastructureActivityTaskDataUpdate, (Action)OnInfrastructureActivityTaskDataUpdate);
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

	private InfrLimitTaskItem CreateTaskItem()
	{
		InfrLimitTaskItem infrLimitTaskItem = new InfrLimitTaskItem();
		infrLimitTaskItem.SetOnClickRewardCb(OnClickGetTaskReward);
		return infrLimitTaskItem;
	}

	[AsyncStateMachine(typeof(_003CCreateTaskScroll_003Ed__8))]
	private UniTask CreateTaskScroll()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTaskScroll_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTaskScroll_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CaptionItem.SetHelpCallBack(OnClickHelpBtn);
		CaptionItem.SetCloseCallBack(OnClickCloseBtn);
		RefreshTime();
	}

	private void RefreshTime()
	{
		InfrastructureActivityData activityData = InfrastructureModel.Instance.GetActivityData();
		if (activityData != null)
		{
			ICountDown activityCountDownData = activityData.GetActivityCountDownData();
			GetText(5).SetText(activityCountDownData.CountDownText ?? "", true);
			if (activityData.EndOpenTime <= 0)
			{
				GetItem(6).SetUIActive(false);
			}
		}
	}

	private void OnInfrastructureActivityTaskDataUpdate()
	{
		InfrastructureActivityData activityData = InfrastructureModel.Instance.GetActivityData();
		if (activityData != null)
		{
			TaskScroll.RefreshByData(activityData.GetActivityTaskDataList());
		}
	}

	private void OnClickGetTaskReward()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		InfrastructureActivityData activityData = InfrastructureModel.Instance.GetActivityData();
		if (activityData == null)
		{
			return;
		}
		List<InfrastructureLimitTaskData> activityTaskDataListByStatus = activityData.GetActivityTaskDataListByStatus((ActivityTaskState)1);
		if (activityTaskDataListByStatus.Count != 0)
		{
			UniTaskExtensions.Forget<bool>(InfrastructureController.Instance.RequestInfrLimitTaskRewardRequest(activityData.Id, activityTaskDataListByStatus.ConvertAll((InfrastructureLimitTaskData task) => task.ConfigId).ToArray()));
		}
	}

	private void OnClickHelpBtn()
	{
		int helpIdActivity = InfrastructureConfig.Instance.GetHelpIdActivity();
		HelpController.Instance.OpenHelpById(helpIdActivity);
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
