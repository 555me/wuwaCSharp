using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InventoryMediumItemGrid : LoopScrollMediumItemGrid<ItemViewData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateByActorAsync_003Ed__2 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateByActorAsync_003Ed__2>(ref val, ref this);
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
	private struct _003CCreateThenShowByActorAsync_003Ed__1 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateThenShowByActorAsync_003Ed__1>(ref val, ref this);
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

	private ItemViewData? ItemViewData;

	private Action<ItemViewData>? OnItemButtonClickedCallback;

	private const string RED_TICK_HEX = "bf5c5c";

	private const string TICK_COLOR_HEX = "663738";

	private const float RED_TICK_ALPHA = 0.9f;

	public override void CreateThenShowByActor(AActor actor)
	{
	}

	[AsyncStateMachine(typeof(_003CCreateThenShowByActorAsync_003Ed__1))]
	public override UniTask CreateThenShowByActorAsync(AActor actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateThenShowByActorAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateThenShowByActorAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateByActorAsync_003Ed__2))]
	public override UniTask CreateByActorAsync(AActor actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateByActorAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateByActorAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SetUseFixedAsync(bUseFixedAsync: true);
	}

	protected override void OnRefresh(ItemViewData data, bool isSelected, int gridIndex)
	{
		ItemViewData = data;
		InventoryDefine.IItemViewDataInfo itemViewInfo = data.GetItemViewInfo();
		InventoryDefine.EItemDataType itemDataType = itemViewInfo.ItemDataType;
		int qualityId = itemViewInfo.QualityId;
		bool flag = data.GetItemOperationType() == ItemViewDefine.EItemOperationMode.Destruction;
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			ItemConfigId = data.GetConfigId(),
			StarLevel = qualityId,
			IsNewVisible = itemViewInfo.IsNewItem,
			IsLockVisible = itemViewInfo.IsLock,
			IsDeprecate = itemViewInfo.IsDeprecate,
			CoolDown = GetRemainingCoolDownTime(),
			TotalCoolDown = GetTotalCoolDownTime(),
			IsRedDotVisible = itemViewInfo.HasRedDot,
			IsDisable = (flag && !data.IsItemCanDestroy()),
			IsCheckTick = itemViewInfo.IsSelectOn
		};
		switch (itemDataType)
		{
		case InventoryDefine.EItemDataType.CommonItem:
			ApplyCommonItemView(propMediumItemGrid, data, itemViewInfo);
			break;
		case InventoryDefine.EItemDataType.WeaponItem:
			ApplyWeaponItemView(propMediumItemGrid);
			break;
		case InventoryDefine.EItemDataType.PhantomItem:
			ApplyPhantomItemView(propMediumItemGrid, qualityId);
			break;
		default:
			propMediumItemGrid.BottomText = data.GetCount().ToString();
			break;
		}
		Apply(propMediumItemGrid);
		SetCheckTickPerformance(itemViewInfo.IsSelectOn, "bf5c5c", 0.9f, "663738");
		SetSelected(isSelected);
	}

	private void ApplyCommonItemView(PropMediumItemGrid propMediumItemGrid, ItemViewData data, InventoryDefine.IItemViewDataInfo itemViewInfo)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		CommonItemData commonItemData = (CommonItemData)ItemViewData.GetItemDataBase();
		if (itemViewInfo.SelectOnNum != 0)
		{
			string bottomText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_ItemRecycleChosen_text", (string)null), new string[2]
			{
				itemViewInfo.SelectOnNum.ToString(),
				data.GetCount().ToString()
			});
			propMediumItemGrid.BottomText = bottomText;
		}
		else
		{
			propMediumItemGrid.BottomText = data.GetCount().ToString();
		}
		propMediumItemGrid.IsTimeFlagVisible = commonItemData.IsLimitTimeItem();
		propMediumItemGrid.EndTime = commonItemData.GetEndTime();
		ItemInfo value = commonItemData.GetConfig().As<ItemInfo>().Value;
		propMediumItemGrid.BuffIconType = (EMediumItemGridBuffType)value.ItemBuffType;
		propMediumItemGrid.IsOmitBottomText = false;
		RoleDevelopModel instance = RoleDevelopModel.Instance;
		if (instance.DevTargetRoleId == 0)
		{
			return;
		}
		int configId = data.GetConfigId();
		InventoryModel instance2 = InventoryModel.Instance;
		bool flag = instance2.GetCurrentMainTypeId() == InventoryDefine.EItemMainTypeId.Weapon && commonItemData.GetShowTypeList().Contains(12);
		if ((instance2.IsResourceOrMaterialTab() || flag) && instance.IsDevelopRoleNeedItem(configId))
		{
			int devTargetRoleId = instance.DevTargetRoleId;
			string roleIconPath = "";
			if (RoleDevelopUtil.IsAnyProspectRole(devTargetRoleId))
			{
				roleIconPath = instance.GetRoleDevelopData(devTargetRoleId).GetDevelopRoleData().GetRoleSmallIconPath();
			}
			else if (RoleModel.Instance.GetRoleDataById(devTargetRoleId) == null)
			{
				roleIconPath = RoleConfig.Instance.GetRoleHeadIcon(devTargetRoleId);
			}
			propMediumItemGrid.RoleHeadInfo = new RoleHeadInfo
			{
				RoleConfigId = devTargetRoleId,
				RoleIconPath = roleIconPath
			};
		}
	}

	private void ApplyWeaponItemView(PropMediumItemGrid propMediumItemGrid)
	{
		int uniqueId = (ItemViewData.GetItemDataBase() as WeaponItemData).GetUniqueId();
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(uniqueId);
		propMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		propMediumItemGrid.BottomTextParameter = new object[1] { weaponDataByIncId.GetLevel() };
		propMediumItemGrid.Level = weaponDataByIncId.GetResonanceLevel();
		propMediumItemGrid.RoleHeadInfo = new RoleHeadInfo
		{
			RoleConfigId = weaponDataByIncId.GetRoleId()
		};
	}

	private void ApplyPhantomItemView(PropMediumItemGrid propMediumItemGrid, int qualityId)
	{
		PhantomItemData phantomItemData = ItemViewData.GetItemDataBase() as PhantomItemData;
		int uniqueId = phantomItemData.GetUniqueId();
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
		List<VisionSlotData> currentSlotData = phantomBattleData.GetCurrentSlotData();
		propMediumItemGrid.ItemConfigId = phantomBattleData.GetConfigId(useSkin: true);
		propMediumItemGrid.QualityId = qualityId;
		propMediumItemGrid.Level = phantomBattleData.GetCost();
		propMediumItemGrid.IsLevelTextUseChangeColor = true;
		propMediumItemGrid.BottomText = "+" + phantomBattleData.GetPhantomLevel();
		propMediumItemGrid.IsOmitBottomText = true;
		int selectedCount = (ItemViewData.GetSelectOn() ? ItemViewData.GetSelectNum() : 0);
		propMediumItemGrid.StackDisplayInfo = new PhantomStackDisplay
		{
			StackCount = phantomItemData.GetStackCount(),
			SelectedCount = selectedCount,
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
			propMediumItemGrid.VisionSlotStateList = BuildVisionSlotStateList((InventoryDefine.EQuality)qualityId, valueOrDefault, valueOrDefault2, valueOrDefault3);
		}
		if (PhantomBattleController.Instance.CheckIsEquip(uniqueId))
		{
			int uniqueId2 = phantomBattleData.GetUniqueId();
			int? equipRole = PhantomBattleController.Instance.GetEquipRole(uniqueId2);
			bool value = PhantomBattleModel.Instance.CheckPhantomIsMain(uniqueId2);
			propMediumItemGrid.VisionRoleHeadInfo = new VisionRoleHeadInfo
			{
				RoleConfigId = equipRole,
				VisionUniqueId = uniqueId2
			};
			propMediumItemGrid.IsMainVisionVisible = value;
		}
		propMediumItemGrid.VisionFetterGroupId = phantomBattleData.GetFetterGroupId();
	}

	private int[]? BuildVisionSlotStateList(InventoryDefine.EQuality qualityId, EVisionSlotState visionSlotState1, EVisionSlotState visionSlotState2, EVisionSlotState visionSlotState3)
	{
		return qualityId switch
		{
			InventoryDefine.EQuality.Blue => new int[1] { (int)visionSlotState1 }, 
			InventoryDefine.EQuality.Purple => new int[2]
			{
				(int)visionSlotState1,
				(int)visionSlotState2
			}, 
			InventoryDefine.EQuality.Orange => new int[3]
			{
				(int)visionSlotState1,
				(int)visionSlotState2,
				(int)visionSlotState3
			}, 
			_ => null, 
		};
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	public float GetRemainingCoolDownTime()
	{
		int configId = ItemViewData.GetConfigId();
		return (float)BuffItemModel.Instance.GetBuffItemRemainCdTime(configId);
	}

	public float GetTotalCoolDownTime()
	{
		int configId = ItemViewData.GetConfigId();
		return (float)BuffItemModel.Instance.GetBuffItemTotalCdTime(configId);
	}

	public void RefreshCoolDown()
	{
		float remainingCoolDownTime = GetRemainingCoolDownTime();
		float totalCoolDownTime = GetTotalCoolDownTime();
		SetCoolDown(remainingCoolDownTime, totalCoolDownTime);
	}

	public void BindOnItemButtonClickedCallback(Action<ItemViewData> onItemButtonClicked)
	{
		OnItemButtonClickedCallback = onItemButtonClicked;
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		if (OnItemButtonClickedCallback != null)
		{
			OnItemButtonClickedCallback(ItemViewData);
		}
	}
}
