using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryPermanentTaskView : UiViewBase
{
	private enum EComponent
	{
		CaptionItem,
		RewardItemScroll,
		PnlQuestItem,
		PnlEnterProfit,
		TxtBozaiTitle,
		TxtBozaiDesc
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CRefreshTaskScroll_003Eb__9_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPermanentTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryPermanentTaskView honamiStoryPermanentTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = honamiStoryPermanentTaskView.RefreshTaskScrollAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshTaskScroll_003Eb__9_0_003Ed>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPermanentTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryPermanentTaskView honamiStoryPermanentTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryPermanentTaskView.ActivityData = HonamiStoryModel.Instance.GetActivityData();
					honamiStoryPermanentTaskView.CaptionItem = new PopupCaptionItem();
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = honamiStoryPermanentTaskView.GetScrollViewWithScrollbar(1);
					Func<HonamiStoryPermanentTaskItem> gridProxyCreateFunction = honamiStoryPermanentTaskView.CreateTaskItem;
					AActor owner = ((UActorComponent)honamiStoryPermanentTaskView.GetItem(2)).GetOwner();
					honamiStoryPermanentTaskView.RewardScroll = new GenericScrollViewNew<HonamiStoryPermanentTaskItem, HonamiStoryPermanentTaskData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					honamiStoryPermanentTaskView.ProfitPanel = new HonamiStoryProfitPanel();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						honamiStoryPermanentTaskView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryPermanentTaskView.GetItem(0)).GetOwner()),
						honamiStoryPermanentTaskView.ProfitPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryPermanentTaskView.GetItem(3)).GetOwner()),
						honamiStoryPermanentTaskView.RefreshTaskScrollAsync()
					});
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
				honamiStoryPermanentTaskView.CaptionItem.SetHelpCallBack(honamiStoryPermanentTaskView.OnClickHelpBtn);
				honamiStoryPermanentTaskView.CaptionItem.SetCloseCallBack(honamiStoryPermanentTaskView.OnClickCloseBtn);
				honamiStoryPermanentTaskView.ProfitPanel.RefreshNormal(isBtnActive: false);
				bool uIActive = honamiStoryPermanentTaskView.ActivityData.IsUnLock();
				honamiStoryPermanentTaskView.GetItem(3).SetUIActive(uIActive);
				UUIText text = honamiStoryPermanentTaskView.GetText(4);
				UUIText text2 = honamiStoryPermanentTaskView.GetText(5);
				LguiUtil.Instance.SetLocalTextNew(text, "HonamiStory_ProfilePictureName");
				LguiUtil.Instance.SetLocalTextNew(text2, "HonamiStory_RewardPrompt");
				((UUIItem)text2).SetUIActive(uIActive);
				UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)honamiStoryPermanentTaskView.GetScrollViewWithScrollbar(1)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
				UActorComponent obj = ((componentByClass is UUIInturnAnimController) ? componentByClass : null);
				if (obj != null)
				{
					((UUIInturnAnimController)obj).Play("", -1, false);
				}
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
	private struct _003CRefreshTaskScrollAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPermanentTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryPermanentTaskView honamiStoryPermanentTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<HonamiStoryPermanentTaskData> permanentTaskDataList = honamiStoryPermanentTaskView.ActivityData.GetPermanentTaskDataList();
					UniTask val = honamiStoryPermanentTaskView.RewardScroll.RefreshByDataAsync(permanentTaskDataList, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTaskScrollAsync_003Ed__10>(ref val2, ref this);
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

	private HonamiStoryActivityData? ActivityData;

	private PopupCaptionItem CaptionItem;

	private GenericScrollViewNew<HonamiStoryPermanentTaskItem, HonamiStoryPermanentTaskData> RewardScroll;

	private HonamiStoryProfitPanel ProfitPanel;

	public HonamiStoryPermanentTaskView(UiViewInfo viewInfo)
		: base(viewInfo)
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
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

	private HonamiStoryPermanentTaskItem CreateTaskItem()
	{
		return new HonamiStoryPermanentTaskItem
		{
			OnClickToGet = OnClickGetTaskReward
		};
	}

	private void RefreshTaskScroll()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		new UiAsyncTask("RefreshProgress", [AsyncStateMachine(typeof(_003C_003CRefreshTaskScroll_003Eb__9_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshTaskScroll_003Eb__9_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshTaskScroll_003Eb__9_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}).Run();
		EventSystem.Instance.Emit(EEventName.RefreshActivityTab, ActivityData.Id);
	}

	[AsyncStateMachine(typeof(_003CRefreshTaskScrollAsync_003Ed__10))]
	private UniTask RefreshTaskScrollAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTaskScrollAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTaskScrollAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickGetTaskReward(int taskId)
	{
		List<int> permanentTaskIdsByState = ActivityData.GetPermanentTaskIdsByState(EActivityTaskState.FinishedAndUnclaimed);
		HonamiStoryController.Instance.SendHonamiStoryPermanentTaskRewardRequest(permanentTaskIdsByState, RefreshTaskScroll);
	}

	private void OnClickHelpBtn()
	{
		HelpController.Instance.OpenHelpById(431);
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
