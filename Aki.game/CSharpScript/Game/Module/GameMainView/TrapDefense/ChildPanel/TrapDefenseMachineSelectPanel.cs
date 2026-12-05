using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.TrapDefense.ChildPanel;

public class TrapDefenseMachineSelectPanel : BattleChildViewPanel
{
	private static class EComponentDefine
	{
		public const int LayoutRootItem = 0;

		public const int MoneyText = 1;

		public const int BuildText = 2;

		public const int MoneyIcon = 3;

		public const int TouchSliderItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateMachineItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMachineSelectPanel _003C_003E4__this;

		public UUIItem uiItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMachineSelectPanel trapDefenseMachineSelectPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					TrapDefenseMachineSelectItem trapDefenseMachineSelectItem = new TrapDefenseMachineSelectItem
					{
						ToggleClick = trapDefenseMachineSelectPanel.OnToggleClick,
						Index = trapDefenseMachineSelectPanel.ItemList.Count
					};
					trapDefenseMachineSelectPanel.ItemList.Add(trapDefenseMachineSelectItem);
					UniTask val = trapDefenseMachineSelectItem.CreateThenShowByActorAsync(((UActorComponent)uiItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMachineItem_003Ed__16>(ref val2, ref this);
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
	private struct _003CInitMachineItemList_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMachineSelectPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMachineSelectPanel trapDefenseMachineSelectPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					TArray<UUIItem> attachUIChildren = trapDefenseMachineSelectPanel.GetItem(0).GetAttachUIChildren();
					List<UniTask> list = new List<UniTask>();
					int i = 0;
					for (int num2 = attachUIChildren.Num(); i < num2; i++)
					{
						UUIItem uiItem = attachUIChildren.Get(i);
						list.Add(trapDefenseMachineSelectPanel.CreateMachineItem(uiItem));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMachineItemList_003Ed__17>(ref val2, ref this);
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
	private struct _003CInitMoneyIcon_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMachineSelectPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMachineSelectPanel trapDefenseMachineSelectPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int battleGoldToItemId = TrapDefenseConfig.Instance.GetBattleGoldToItemId();
					Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(battleGoldToItemId);
					ItemInfo value = itemConfig.Value;
					UniTask val = trapDefenseMachineSelectPanel.SetTextureAsync(value.IconSmall, trapDefenseMachineSelectPanel.GetTexture(3));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMoneyIcon_003Ed__18>(ref val2, ref this);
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
	private struct _003CInitTouchSlider_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMachineSelectPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMachineSelectPanel trapDefenseMachineSelectPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
				}
				if (Info.Instance.IsInTouch())
				{
					trapDefenseMachineSelectPanel.TouchSlider = new TrapDefenseMachineSelectSlider();
					trapDefenseMachineSelectPanel.TouchSlider.SliderPointerDownNotify = trapDefenseMachineSelectPanel.OnSliderPointerDown;
					trapDefenseMachineSelectPanel.TouchSlider.SliderValueChangeNotify = trapDefenseMachineSelectPanel.OnSliderValueChange;
					trapDefenseMachineSelectPanel.TouchSlider.SliderEndDragNotify = trapDefenseMachineSelectPanel.OnSliderEndDrag;
					UniTask val2 = trapDefenseMachineSelectPanel.TouchSlider.CreateThenShowByActorAsync(((UActorComponent)trapDefenseMachineSelectPanel.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTouchSlider_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00da;
				}
				UUIItem? item = trapDefenseMachineSelectPanel.GetItem(4);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_00da:
				val.GetResult();
				trapDefenseMachineSelectPanel.RefreshTouchSlider();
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
	private struct _003CInitializeAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMachineSelectPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMachineSelectPanel trapDefenseMachineSelectPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						trapDefenseMachineSelectPanel.InitMachineItemList(),
						trapDefenseMachineSelectPanel.InitMoneyIcon(),
						trapDefenseMachineSelectPanel.InitTouchSlider()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__21>(ref val2, ref this);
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

	private const float TWEEN_NUM_INTERVAL = 0.01f;

	private const float TWEEN_MAX_TIME = 0.5f;

	protected List<TrapDefenseMachineSelectItem> ItemList = new List<TrapDefenseMachineSelectItem>();

	protected TrapDefenseMachineSelectItem? CurrentSelectItem;

	protected ITrapDefenseMachineSelectInterface? MachineSelectInterface;

	protected TrapDefenseMachineSelectSlider? TouchSlider;

	protected LguiIntTween MoneyTween;

	protected UUIText MoneyText;

	protected long LastMoneyNum;

	protected TrapDefenseMachineSelectItem? SliderRecordLastSelectItem;

	protected TrapDefenseMachineSelectItem? SliderRecordDragSelectItem;

	protected UiSequencePlayer Sequence;

	protected bool IsInPlotHud;

	protected bool IsInitialized;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003CCreateMachineItem_003Ed__16))]
	private UniTask CreateMachineItem(UUIItem uiItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMachineItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMachineItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitMachineItemList_003Ed__17))]
	private UniTask InitMachineItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMachineItemList_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMachineItemList_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitMoneyIcon_003Ed__18))]
	private UniTask InitMoneyIcon()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMoneyIcon_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMoneyIcon_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTouchSlider_003Ed__19))]
	private UniTask InitTouchSlider()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTouchSlider_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTouchSlider_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void InitializeTemp()
	{
		Sequence = new UiSequencePlayer(RootItem);
		LastMoneyNum = TrapDefenseModel.Instance.BattleData.GetGoldNum();
		MoneyText = GetText(1);
		MoneyTween = new LguiIntTween();
		MoneyTween.BindUpdateTween(OnMoneyTweenUpdate);
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__21))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.TrapDefenseOnSystemInfoNotify, (Action)OnTrapDefenseSystemInfoNotify);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.TrapDefenseOnSystemInfoNotify, (Action)OnTrapDefenseSystemInfoNotify);
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		RefreshMachineState();
		RegisterBehaviorTreeVar();
		RefreshMachineSelectCollapse();
	}

	protected override void OnHideBattleChildViewPanel()
	{
		UnregisterBehaviorTreeVar();
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		foreach (TrapDefenseMachineSelectItem item in ItemList)
		{
			item.Tick(delta);
		}
	}

	protected override void OnBeforeDestroy()
	{
		MoneyTween.Destroy();
		Sequence.Clear();
	}

	private void OnTrapDefenseSystemInfoNotify()
	{
		RefreshTouchSlider();
	}

	private void RegisterBehaviorTreeVar()
	{
		TrapDefenseModel.Instance.BattleData.AddTreeVarUpdateDelegate((ETrapDefenseSystemVarType)1, EventRefreshMoneyText);
		TrapDefenseModel.Instance.BattleData.AddTreeVarUpdateDelegate((ETrapDefenseSystemVarType)4, EventRefreshBuildText);
		TrapDefenseModel.Instance.BattleData.AddTreeVarUpdateDelegate((ETrapDefenseSystemVarType)5, EventRefreshBuildText);
	}

	private void UnregisterBehaviorTreeVar()
	{
		TrapDefenseModel.Instance.BattleData.RemoveTreeVarUpdateDelegate((ETrapDefenseSystemVarType)1, EventRefreshMoneyText);
		TrapDefenseModel.Instance.BattleData.RemoveTreeVarUpdateDelegate((ETrapDefenseSystemVarType)4, EventRefreshBuildText);
		TrapDefenseModel.Instance.BattleData.RemoveTreeVarUpdateDelegate((ETrapDefenseSystemVarType)5, EventRefreshBuildText);
	}

	private void HandleMachineSelect(TrapDefenseMachineSelectItem selectItem)
	{
		SetCurrentSelectItem(selectItem);
		HandleCurrentSelectItem();
	}

	private void SetCurrentSelectItem(TrapDefenseMachineSelectItem selectItem)
	{
		if (selectItem.Data != null && CurrentSelectItem != selectItem)
		{
			if (CurrentSelectItem != null)
			{
				CurrentSelectItem.SetToggleState((EToggleState)0);
			}
			CurrentSelectItem = selectItem;
		}
	}

	private void HandleCurrentSelectItem()
	{
		if (CurrentSelectItem != null && CurrentSelectItem.Data != null)
		{
			if (CurrentSelectItem.Data.IsBuilding)
			{
				TowerDefenseEventController.Instance.HandleTowerDefenseSelect(CurrentSelectItem.Index);
				EventSystem.Instance.Emit(EEventName.OnPlayerFollowerEnableChange, p1: false);
			}
			else
			{
				TowerDefensePlayerController.HandleTowerFollowerSelect(CurrentSelectItem.Data.Id);
				EventSystem.Instance.Emit(EEventName.OnPlayerFollowerEnableChange, p1: true);
			}
			MachineSelectInterface?.SelectMachine(CurrentSelectItem.Data);
		}
	}

	private void OpenOrganDevelop(TrapDefenseMachineSelectItem selectItem)
	{
		TrapDefenseController.Instance.OpenOrganDevelop(isInDungeon: true, null, selectItem.Index);
	}

	private void RefreshMachineSelectCollapse()
	{
		bool machineSelectCollapse = UiManager.Instance.IsViewShow(EUiViewName.PlotViewHUD);
		SetMachineSelectCollapse(machineSelectCollapse);
	}

	private void RefreshTouchSlider()
	{
		if (TouchSlider != null)
		{
			List<TrapDefenseBuildingSlotData> slotData = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetSlotData();
			if (slotData.Count > 0)
			{
				TouchSlider.RefreshSliderMaxValue(slotData.Count - 1);
			}
		}
	}

	protected void EventRefreshMoneyText(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		RefreshMoneyText();
	}

	protected void RefreshMoneyText()
	{
		long goldNum = TrapDefenseModel.Instance.BattleData.GetGoldNum();
		long num = Math.Abs(goldNum - LastMoneyNum);
		if (num > 0)
		{
			float time = Math.Min((float)num * 0.01f, 0.5f);
			MoneyTween.PlayTween((int)LastMoneyNum, (int)goldNum, time);
		}
		else
		{
			MoneyTween.KillTween();
			MoneyText.SetText(goldNum.ToString(), true);
		}
		foreach (TrapDefenseMachineSelectItem item in ItemList)
		{
			item.RefreshCoin();
		}
	}

	protected void EventRefreshBuildText(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		RefreshBuildText();
	}

	protected void RefreshBuildText()
	{
		long trapCount = TrapDefenseModel.Instance.BattleData.GetTrapCount();
		long maxTrapCount = TrapDefenseModel.Instance.BattleData.GetMaxTrapCount();
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(trapCount + "/" + maxTrapCount, true);
		}
	}

	private void OnToggleClick(TrapDefenseMachineSelectItem selectItem)
	{
		if (selectItem.Data == null && TrapDefenseModel.Instance.BattleData.IsCanBuildMachine)
		{
			selectItem.SetToggleState((EToggleState)0);
			OpenOrganDevelop(selectItem);
		}
		else
		{
			HandleMachineSelect(selectItem);
			int num = ItemList.IndexOf(selectItem);
			TouchSlider?.SetSliderValue(num, bFireEvent: false);
		}
	}

	private void OnSliderPointerDown()
	{
		SliderRecordLastSelectItem = CurrentSelectItem;
		SliderRecordDragSelectItem = CurrentSelectItem;
		MachineSelectInterface?.SliderPointerDown();
	}

	private void OnSliderValueChange(float value)
	{
		TrapDefenseMachineSelectItem trapDefenseMachineSelectItem = ItemList[(int)value];
		trapDefenseMachineSelectItem.SetToggleState((EToggleState)1);
		SliderRecordDragSelectItem?.SetToggleState((EToggleState)0);
		SliderRecordDragSelectItem = trapDefenseMachineSelectItem;
		MachineSelectInterface?.SliderValueChange(trapDefenseMachineSelectItem.Data);
	}

	private void OnSliderEndDrag()
	{
		if (SliderRecordDragSelectItem != null)
		{
			if (SliderRecordDragSelectItem.Data == null)
			{
				SliderRecordDragSelectItem.SetToggleState((EToggleState)0);
				if (TrapDefenseModel.Instance.BattleData.IsCanBuildMachine)
				{
					OpenOrganDevelop(SliderRecordDragSelectItem);
				}
			}
			else
			{
				SliderRecordLastSelectItem = SliderRecordDragSelectItem;
			}
		}
		if (SliderRecordLastSelectItem != null)
		{
			if (SliderRecordLastSelectItem != CurrentSelectItem)
			{
				HandleMachineSelect(SliderRecordLastSelectItem);
			}
			else
			{
				SliderRecordLastSelectItem.SetToggleState((EToggleState)1, bFire: true);
				int num = ItemList.IndexOf(SliderRecordLastSelectItem);
				TouchSlider?.SetSliderValue(num, bFireEvent: false);
			}
		}
		SliderRecordDragSelectItem = null;
		SliderRecordLastSelectItem = null;
		MachineSelectInterface?.SliderDragEnd();
	}

	private void OnMoneyTweenUpdate(int value)
	{
		MoneyText.SetText(value.ToString(), true);
		LastMoneyNum = value;
	}

	public void SetInterface(ITrapDefenseMachineSelectInterface machineSelectInterface)
	{
		MachineSelectInterface = machineSelectInterface;
	}

	public void OnTowerDefenseStepUpdate(ETowerDefenseEventProcessStatus status)
	{
		switch (status)
		{
		case ETowerDefenseEventProcessStatus.Fighting:
			TryResetToFirstAuxiliary();
			return;
		case ETowerDefenseEventProcessStatus.Ready:
			if (!IsInitialized)
			{
				IsInitialized = true;
				TryResetToFirstAuxiliary();
				return;
			}
			break;
		}
		if (CurrentSelectItem == null)
		{
			RefreshMachineState();
		}
		else
		{
			RefreshSlotState();
		}
	}

	public void RefreshMachineState()
	{
		RefreshSlotState();
		int valueOrDefault = (CurrentSelectItem?.Data?.Id).GetValueOrDefault();
		List<TrapDefenseBuildingSlotData> slotData = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetSlotData();
		if (slotData.Count > 0)
		{
			int num = -1;
			int num2 = -1;
			foreach (TrapDefenseBuildingSlotData item in slotData)
			{
				TrapDefenseBuildingDevelopItemData slotData2 = item.GetSlotData();
				if (slotData2 != null)
				{
					if (!slotData2.IsBuilding && num == -1)
					{
						num = item.GetIndex();
					}
					if (slotData2.Id == valueOrDefault)
					{
						num2 = item.GetIndex();
						break;
					}
				}
			}
			if (num2 != -1)
			{
				ItemList[num2].SetToggleState((EToggleState)1, bFire: true);
			}
			else if (num != -1)
			{
				ItemList[num].SetToggleState((EToggleState)1, bFire: true);
			}
		}
		RefreshMoneyText();
		RefreshBuildText();
	}

	private void TryResetToFirstAuxiliary()
	{
		RefreshSlotState();
		int valueOrDefault = (CurrentSelectItem?.Data?.Id).GetValueOrDefault();
		List<TrapDefenseBuildingSlotData> slotData = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetSlotData();
		if (slotData.Count <= 0)
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		foreach (TrapDefenseBuildingSlotData item in slotData)
		{
			TrapDefenseBuildingDevelopItemData slotData2 = item.GetSlotData();
			if (slotData2 != null && !slotData2.IsBuilding)
			{
				if (!slotData2.IsBuilding && num == -1)
				{
					num = item.GetIndex();
				}
				if (slotData2.Id == valueOrDefault)
				{
					num2 = item.GetIndex();
					break;
				}
			}
		}
		if (num2 != -1)
		{
			ItemList[num2].SetToggleState((EToggleState)1, bFire: true);
		}
		else if (num != -1)
		{
			ItemList[num].SetToggleState((EToggleState)1, bFire: true);
		}
	}

	public void RefreshMachineCdState(int proxyId)
	{
		foreach (TrapDefenseMachineSelectItem item in ItemList)
		{
			TrapDefenseBuildingDevelopItemData? data = item.Data;
			if (data != null && data.Id == proxyId)
			{
				item.RefreshCd();
			}
		}
	}

	public void RefreshSlotState()
	{
		List<TrapDefenseBuildingSlotData> slotData = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetSlotData();
		int i = 0;
		for (int count = ItemList.Count; i < count; i++)
		{
			TrapDefenseMachineSelectItem trapDefenseMachineSelectItem = ItemList[i];
			if (i < slotData.Count)
			{
				TrapDefenseBuildingSlotData trapDefenseBuildingSlotData = slotData[i];
				trapDefenseMachineSelectItem.Refresh(trapDefenseBuildingSlotData.GetSlotData());
				trapDefenseMachineSelectItem.SetActive(visibility: true);
			}
			else
			{
				trapDefenseMachineSelectItem.SetActive(visibility: false);
				trapDefenseMachineSelectItem.Refresh(null);
			}
		}
	}

	public void SetMachineSelectCollapse(bool isInPlotHud)
	{
		if (IsInPlotHud != isInPlotHud)
		{
			IsInPlotHud = isInPlotHud;
			if (isInPlotHud)
			{
				Sequence.StopSequenceByKey("Normal", needEvent: false, toLastFrame: true);
				Sequence.PlaySequence("Collapse");
			}
			else
			{
				Sequence.StopSequenceByKey("Collapse", needEvent: false, toLastFrame: true);
				Sequence.PlaySequence("Normal");
			}
		}
	}
}
