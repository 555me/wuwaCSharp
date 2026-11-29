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

public class BattlePassTaskView : UiTabViewBase
{
	private enum EComponents
	{
		BattlePassBackground,
		TypeLayout,
		TaskLoop,
		TaskItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBattlePassBackgroundPanel_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattlePassTaskView battlePassTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					battlePassTaskView.BackgroundPanel = new BattlePassBackgroundPanel();
					BattlePassBackgroundPanelParam parameters = new BattlePassBackgroundPanelParam(isRewardPanel: false, (WeaponSkeletalObserverHandles)battlePassTaskView.ExtraParams);
					UniTask val = battlePassTaskView.BackgroundPanel.OnlyCreateByActorAsync(((UActorComponent)battlePassTaskView.GetItem(0)).GetOwner(), parameters);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBattlePassBackgroundPanel_003Ed__8>(ref val2, ref this);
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
				battlePassTaskView.AddChild(battlePassTaskView.BackgroundPanel);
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
	private struct _003CInitTaskLoopView_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Expected Obj, but got Unknown
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattlePassTaskView battlePassTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					battlePassTaskView.CurrentIndex = -1;
					battlePassTaskView.TypeLayout = new GenericLayout<BattlePassTaskTabItem, EBattlePassTaskUpdateState>((UUILayoutBase)(object)battlePassTaskView.GetVerticalLayout(1), battlePassTaskView.InitDetail);
					UniTask val = battlePassTaskView.TypeLayout.RefreshByDataAsync(battlePassTaskView.TypeList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTaskLoopView_003Ed__9>(ref val2, ref this);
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
				battlePassTaskView.TaskLoopView = new LoopScrollView<BattlePassTaskLoopItem, BattlePassTaskData>(battlePassTaskView.GetLoopScrollViewComponent(2), (AUIBaseActor)((UActorComponent)battlePassTaskView.GetItem(3)).GetOwner(), battlePassTaskView.CreateLoopItem);
				battlePassTaskView.SelectToggleByIndex(0, bIgnored: true);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattlePassTaskView battlePassTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						battlePassTaskView.InitBattlePassBackgroundPanel(),
						battlePassTaskView.InitTaskLoopView()
					});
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

	private int CurrentIndex = -1;

	private BattlePassBackgroundPanel? BackgroundPanel;

	private GenericLayout<BattlePassTaskTabItem, EBattlePassTaskUpdateState>? TypeLayout;

	private LoopScrollView<BattlePassTaskLoopItem, BattlePassTaskData>? TaskLoopView;

	private List<BattlePassTaskData> TaskList = new List<BattlePassTaskData>();

	private readonly List<EBattlePassTaskUpdateState> TypeList = new List<EBattlePassTaskUpdateState>
	{
		EBattlePassTaskUpdateState.EveryDay,
		EBattlePassTaskUpdateState.EveryWeek,
		EBattlePassTaskUpdateState.Always
	};

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CInitBattlePassBackgroundPanel_003Ed__8))]
	private UniTask InitBattlePassBackgroundPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBattlePassBackgroundPanel_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBattlePassBackgroundPanel_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTaskLoopView_003Ed__9))]
	private UniTask InitTaskLoopView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTaskLoopView_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTaskLoopView_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	protected override void OnAfterShow()
	{
		UiViewSequence?.PlaySequence("Switch");
		RefreshTaskData();
	}

	public void SelectToggleByIndex(int index, bool bIgnored = false)
	{
		if (bIgnored)
		{
			TypeLayout.GetLayoutItemByIndex(CurrentIndex)?.SetForceSwitch((EToggleState)0);
			CurrentIndex = -1;
		}
		TypeLayout.GetLayoutItemByIndex(index)?.SetForceSwitch((EToggleState)1, bFire: true);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpdateBattlePassTaskEvent, (Action)OnReceiveBattlePassTaskUpdate);
		EventSystem.Instance.Add(EEventName.ReceiveBattlePassTaskEvent, (Delegate)new Action<bool>(OnReceiveBattlePassTaskData));
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateBattlePassTaskEvent, (Action)OnReceiveBattlePassTaskUpdate);
		EventSystem.Instance.Remove(EEventName.ReceiveBattlePassTaskEvent, (Delegate)new Action<bool>(OnReceiveBattlePassTaskData));
	}

	private void OnReceiveBattlePassTaskUpdate()
	{
		RefreshTaskData();
	}

	private void OnReceiveBattlePassTaskData(bool isWeekUpdate)
	{
		if (CurrentIndex != -1)
		{
			if (TypeList[CurrentIndex] == EBattlePassTaskUpdateState.EveryDay || ((TypeList[CurrentIndex] == EBattlePassTaskUpdateState.EveryWeek) & isWeekUpdate))
			{
				ConfirmBoxController.Instance.ShowConfirmBoxNew(new ConfirmBoxDataNew(EConfirmBoxConfigId.BattlePassTaskExpire));
			}
			RefreshTaskData();
		}
	}

	private BattlePassTaskLoopItem CreateLoopItem()
	{
		return new BattlePassTaskLoopItem();
	}

	private BattlePassTaskTabItem InitDetail()
	{
		BattlePassTaskTabItem battlePassTaskTabItem = new BattlePassTaskTabItem();
		battlePassTaskTabItem.SetSelectedCallBack(OnClickTypeToggle);
		battlePassTaskTabItem.SetCanExecuteChange(OnCanExecuteChange);
		return battlePassTaskTabItem;
	}

	private void OnClickTypeToggle(int index)
	{
		if (index != CurrentIndex)
		{
			int currentIndex = CurrentIndex;
			CurrentIndex = index;
			if (currentIndex != -1)
			{
				TypeLayout.GetLayoutItemByIndex(currentIndex)?.SetForceSwitch((EToggleState)0);
			}
			RefreshTaskData();
		}
	}

	private bool OnCanExecuteChange(int index)
	{
		return CurrentIndex != index;
	}

	private void RefreshTaskData()
	{
		if (CurrentIndex != -1)
		{
			BattlePassModel.Instance.GetTaskList(TypeList[CurrentIndex], TaskList);
			TaskLoopView.RefreshByData(TaskList, keepContentPosition: false, null, playGridAnim: true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TaskLoopView != null)
		{
			TaskLoopView.ClearGridProxies();
			TaskLoopView = null;
		}
		TaskList = new List<BattlePassTaskData>();
	}
}
