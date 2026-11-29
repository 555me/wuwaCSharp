using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncReward : UiViewBase
{
	private enum EComponents
	{
		ItemCaption,
		ItemLevelReward,
		ItemFinalLevelReward,
		ScrollReward,
		ItemScrollReward
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCaptionAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncReward _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncReward mechaSyncReward = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009b;
				}
				UUIItem item = mechaSyncReward.GetItem(0);
				if (item != null)
				{
					mechaSyncReward.CaptionItem = new PopupCaptionItem();
					mechaSyncReward.AddChild(mechaSyncReward.CaptionItem);
					UniTask val2 = mechaSyncReward.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaptionAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_009b;
				}
				goto end_IL_000e;
				IL_009b:
				val.GetResult();
				mechaSyncReward.CaptionItem.SetCloseCallBack(mechaSyncReward.OnClickClose);
				mechaSyncReward.CaptionItem.SetHelpBtnActive(state: false);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateTabAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncRewardTabItem tab;

		public AActor owner;

		public MechaSyncReward _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncReward mechaSyncReward = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0093;
				}
				if (tab != null && owner != null)
				{
					mechaSyncReward.AddChild(tab);
					UniTask val2 = tab.CreateThenShowByActorAsync(owner);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTabAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0093;
				}
				goto end_IL_000e;
				IL_0093:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateTabsAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncReward _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncReward mechaSyncReward = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				}
				UUIItem item = mechaSyncReward.GetItem(1);
				UUIItem item2 = mechaSyncReward.GetItem(2);
				if (item != null && item2 != null)
				{
					mechaSyncReward.LevelRewardTab = new MechaSyncRewardTabItem();
					mechaSyncReward.LevelRewardTab.SetData(0, "MechaSync_NormalLevel", mechaSyncReward.OnTabSelected);
					mechaSyncReward.FinalLevelRewardTab = new MechaSyncRewardTabItem();
					mechaSyncReward.FinalLevelRewardTab.SetData(1, "MechaSync_LastLevel", mechaSyncReward.OnTabSelected);
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						mechaSyncReward.CreateTabAsync(mechaSyncReward.LevelRewardTab, ((UActorComponent)item).GetOwner()),
						mechaSyncReward.CreateTabAsync(mechaSyncReward.FinalLevelRewardTab, ((UActorComponent)item2).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTabsAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_010e;
				}
				goto end_IL_000e;
				IL_010e:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncReward _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncReward mechaSyncReward = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaSyncReward.CreateScrollView();
					mechaSyncReward.CreateTaskScrollAnimController();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						mechaSyncReward.CreateCaptionAsync(),
						mechaSyncReward.CreateTabsAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private EMechaSyncRewardTogType CurrentTab;

	private PopupCaptionItem? CaptionItem;

	private MechaSyncRewardTabItem? LevelRewardTab;

	private MechaSyncRewardTabItem? FinalLevelRewardTab;

	private GenericScrollViewNew<MechaSyncRewardTaskItem, ConditionTask>? TaskScroll;

	private UUIInturnAnimController? TaskScrollAnimController;

	private static ActivityMechaSyncData? ActivityData => ActivityMechaSyncController.Instance.MyActivityData;

	public MechaSyncReward(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SelectTab(EMechaSyncRewardTogType.LevelReward, fireEvent: false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MechaSyncTaskInfoUpdate, (Action)OnTaskInfoUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MechaSyncTaskInfoUpdate, (Action)OnTaskInfoUpdate);
	}

	private void CreateScrollView()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		if (scrollViewWithScrollbar != null)
		{
			Func<MechaSyncRewardTaskItem> gridProxyCreateFunction = () => new MechaSyncRewardTaskItem();
			UUIItem? item = GetItem(4);
			AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
			TaskScroll = new GenericScrollViewNew<MechaSyncRewardTaskItem, ConditionTask>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
		}
	}

	private void CreateTaskScrollAnimController()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		object obj;
		if (scrollViewWithScrollbar == null)
		{
			obj = null;
		}
		else
		{
			AUIBaseActor content = ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent();
			obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		}
		TaskScrollAnimController = (UUIInturnAnimController?)((obj is UUIInturnAnimController) ? obj : null);
	}

	[AsyncStateMachine(typeof(_003CCreateCaptionAsync_003Ed__17))]
	private UniTask CreateCaptionAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaptionAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaptionAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTabsAsync_003Ed__18))]
	private UniTask CreateTabsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTabsAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTabsAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTabAsync_003Ed__19))]
	private UniTask CreateTabAsync(MechaSyncRewardTabItem? tab, AActor? owner)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTabAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tab = tab;
		obj.owner = owner;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTabAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTabSelected(int tabIndex)
	{
		if (tabIndex != (int)CurrentTab)
		{
			SelectTab((EMechaSyncRewardTogType)tabIndex, fireEvent: true);
			UUIInturnAnimController? taskScrollAnimController = TaskScrollAnimController;
			if (taskScrollAnimController != null)
			{
				taskScrollAnimController.Play("", -1, false);
			}
		}
	}

	private void SelectTab(EMechaSyncRewardTogType tab, bool fireEvent)
	{
		CurrentTab = tab;
		LevelRewardTab?.SetSelected(tab == EMechaSyncRewardTogType.LevelReward, fireEvent);
		FinalLevelRewardTab?.SetSelected(tab == EMechaSyncRewardTogType.FinalLevelReward, fireEvent);
		RefreshTaskList();
		RefreshTabRedDot();
	}

	private void OnTaskInfoUpdate()
	{
		RefreshTaskList();
		RefreshTabRedDot();
	}

	private void RefreshTabRedDot()
	{
		LevelRewardTab?.SetRedDotVisible(MechaSyncUtil.HasClaimableTaskReward(GetTabTasks(EMechaSyncRewardTogType.LevelReward)));
		FinalLevelRewardTab?.SetRedDotVisible(MechaSyncUtil.HasClaimableTaskReward(GetTabTasks(EMechaSyncRewardTogType.FinalLevelReward)));
	}

	private void RefreshTaskList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		List<ConditionTask> tabTasks = GetTabTasks(CurrentTab);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(tabTasks.Count > 0);
			}
		}
		TaskScroll?.RefreshByData(tabTasks);
	}

	private static List<ConditionTask> GetTabTasks(EMechaSyncRewardTogType togType)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		List<ConditionTask> list = new List<ConditionTask>();
		IReadOnlyList<ConditionTask> readOnlyList = ActivityData?.GetConditionTasks();
		if (readOnlyList == null)
		{
			return list;
		}
		foreach (ConditionTask item in readOnlyList)
		{
			Nullable config = ConfigMechaSyncTaskById.GetConfig(item.Id, true);
			if (config.HasValue)
			{
				MechaSyncTask value = config.Value;
				if (value.TogType == (int)togType)
				{
					list.Add(item);
				}
			}
		}
		MechaSyncUtil.SortTasksByState(list);
		return list;
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
