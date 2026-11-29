using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomManageMediumItemGrid : LoopScrollMediumItemGrid<PhantomItemData>, IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateByActorAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateByActorAsync_003Ed__3>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003CCreateThenShowByActorAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateThenShowByActorAsync_003Ed__2>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	public static Func<PhantomItemData, bool>? CallbackCheckSelect;

	public static Func<PhantomItemData, bool>? CallbackCheckTips;

	public static Action<PhantomItemData>? CallbackListenerFocus;

	private const string RED_TICK_HEX = "bf5c5c";

	private const string TICK_COLOR_HEX = "663738";

	private const float RED_TICK_ALPHA = 0.9f;

	static PhantomManageMediumItemGrid()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public override void CreateThenShowByActor(AActor actor)
	{
	}

	[AsyncStateMachine(typeof(_003CCreateThenShowByActorAsync_003Ed__2))]
	public override UniTask CreateThenShowByActorAsync(AActor actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateThenShowByActorAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateThenShowByActorAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateByActorAsync_003Ed__3))]
	public override UniTask CreateByActorAsync(AActor actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateByActorAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateByActorAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void CreateStaticDefaultValue()
	{
		CallbackCheckSelect = null;
		CallbackCheckTips = null;
		CallbackListenerFocus = null;
	}

	public static void ResetStaticDefaultValue()
	{
		CallbackCheckSelect = null;
		CallbackCheckTips = null;
		CallbackListenerFocus = null;
	}

	protected override void OnStart()
	{
		base.OnStart();
		((UUISelectableComponent)GetItemGridExtendToggle()).FocusListenerDelegate.Bind((Action)OnListenerFocus);
	}

	private void OnListenerFocus()
	{
		if (Data != null && CallbackListenerFocus != null)
		{
			CallbackListenerFocus(Data as PhantomItemData);
		}
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		((FScriptDelegate)((UUISelectableComponent)GetItemGridExtendToggle()).FocusListenerDelegate).Unbind();
	}

	protected override void OnRefresh(PhantomItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshPrivate(data);
	}

	private void RefreshPrivate(PhantomItemData data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem value = data.GetConfig().As<PhantomItem>().Value;
		int uniqueId = data.GetUniqueId();
		int qualityId = value.QualityId;
		InventoryModel instance = InventoryModel.Instance;
		bool selectState = GetSelectState(data);
		bool tipsState = GetTipsState(data);
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			ItemConfigId = data.GetConfigId(),
			StarLevel = qualityId,
			IsNewVisible = instance.IsNewAttributeItem(uniqueId),
			IsLockVisible = data.GetIsLock(),
			IsDeprecate = data.GetIsDeprecated(),
			IsRedDotVisible = instance.IsAttributeItemHasRedDot(uniqueId),
			IsGreenSelected = selectState
		};
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
		List<VisionSlotData> currentSlotData = phantomBattleData.GetCurrentSlotData();
		propMediumItemGrid.Level = phantomBattleData.GetCost();
		propMediumItemGrid.IsLevelTextUseChangeColor = true;
		propMediumItemGrid.BottomText = "+" + phantomBattleData.GetPhantomLevel();
		propMediumItemGrid.IsOmitBottomText = true;
		propMediumItemGrid.StackDisplayInfo = new PhantomStackDisplay
		{
			StackCount = data.GetStackCount(),
			SelectedCount = 0,
			CanStack = PhantomStackUtil.CanStackWithSameSpec(phantomBattleData)
		};
		if (currentSlotData.Count > 0)
		{
			EVisionSlotState? eVisionSlotState = ((currentSlotData.Count <= 0) ? ((EVisionSlotState?)null) : currentSlotData[0]?.SlotState);
			EVisionSlotState? eVisionSlotState2 = ((currentSlotData.Count <= 1) ? ((EVisionSlotState?)null) : currentSlotData[1]?.SlotState);
			EVisionSlotState? eVisionSlotState3 = ((currentSlotData.Count <= 2) ? ((EVisionSlotState?)null) : currentSlotData[2]?.SlotState);
			EVisionSlotState valueOrDefault = eVisionSlotState.GetValueOrDefault();
			EVisionSlotState valueOrDefault2 = eVisionSlotState2.GetValueOrDefault();
			EVisionSlotState valueOrDefault3 = eVisionSlotState3.GetValueOrDefault();
			switch ((InventoryDefine.EQuality)qualityId)
			{
			case InventoryDefine.EQuality.Blue:
				propMediumItemGrid.VisionSlotStateList = new int[1] { (int)valueOrDefault };
				break;
			case InventoryDefine.EQuality.Purple:
				propMediumItemGrid.VisionSlotStateList = new int[2]
				{
					(int)valueOrDefault,
					(int)valueOrDefault2
				};
				break;
			case InventoryDefine.EQuality.Orange:
				propMediumItemGrid.VisionSlotStateList = new int[3]
				{
					(int)valueOrDefault,
					(int)valueOrDefault2,
					(int)valueOrDefault3
				};
				break;
			}
		}
		if (!selectState && PhantomBattleController.Instance.CheckIsEquip(uniqueId))
		{
			int uniqueId2 = phantomBattleData.GetUniqueId();
			int? equipRole = PhantomBattleController.Instance.GetEquipRole(uniqueId2);
			bool value2 = PhantomBattleModel.Instance.CheckPhantomIsMain(uniqueId2);
			propMediumItemGrid.VisionRoleHeadInfo = new VisionRoleHeadInfo
			{
				RoleConfigId = equipRole,
				VisionUniqueId = uniqueId2
			};
			propMediumItemGrid.IsMainVisionVisible = value2;
		}
		propMediumItemGrid.VisionFetterGroupId = phantomBattleData.GetFetterGroupId();
		Apply(propMediumItemGrid);
		SetCheckTickPerformance(selectState, "bf5c5c", 0.9f, "663738");
		SetSelected(tipsState, bForce: true);
	}

	public void RefreshByView(PhantomItemData data)
	{
		RefreshPrivate(data);
	}

	private bool GetTipsState(PhantomItemData data)
	{
		if (CallbackCheckTips != null)
		{
			return CallbackCheckTips(data);
		}
		return false;
	}

	private bool GetSelectState(PhantomItemData data)
	{
		if (CallbackCheckSelect != null)
		{
			return CallbackCheckSelect(data);
		}
		return false;
	}

	public override object GetKey(PhantomItemData data, int gridIndex)
	{
		return data.GetUniqueId();
	}
}
