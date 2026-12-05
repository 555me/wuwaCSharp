using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;

public class VisionMediumItemGrid : LoopScrollMediumItemGrid<PhantomBattleData>
{
	private PhantomBattleData? CurrentData;

	private int CurrentIndex;

	public ERoleViewSource Source;

	public int RoleId;

	private Action<PhantomBattleData, int>? OnClickCallBack;

	private Action<VisionMediumItemGrid>? OnRefreshCallBack;

	private Action<VisionMediumItemGrid, PhantomBattleData>? OnPointDownCallBack;

	private Action<VisionMediumItemGrid, PhantomBattleData>? OnPointUpCallBack;

	protected override void OnStart()
	{
		BindOnExtendToggleStateChanged((MediumItemGridExtendCallback _) =>
		{
			OnClickEvent();
		});
		BindOnExtendTogglePress((MediumItemGridExtendCallback _) =>
		{
			OnToggleDown();
		});
		BindOnExtendToggleRelease((MediumItemGridExtendCallback _) =>
		{
			OnToggleUp();
		});
	}

	public void SetOnPointDownCallBack(Action<VisionMediumItemGrid, PhantomBattleData> call)
	{
		OnPointDownCallBack = call;
	}

	public void SetOnPointUpCallBack(Action<VisionMediumItemGrid, PhantomBattleData> call)
	{
		OnPointUpCallBack = call;
	}

	private void OnToggleDown()
	{
		if (CurrentData != null)
		{
			OnPointDownCallBack?.Invoke(this, CurrentData);
		}
	}

	private void OnToggleUp()
	{
		if (CurrentData != null)
		{
			OnPointUpCallBack?.Invoke(this, CurrentData);
		}
	}

	private void OnClickEvent()
	{
		if (CurrentData != null)
		{
			OnClickCallBack?.Invoke(CurrentData, CurrentIndex);
		}
	}

	public void SetClickToggleEvent(Action<PhantomBattleData, int> call)
	{
		OnClickCallBack = call;
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)GetItemGridExtendToggle().ToggleState != 1)
		{
			SetSelected(bSelected: true);
		}
		SetNewVisible(false);
		if (CurrentData != null)
		{
			SetRedDotVisible(PhantomBattleModel.Instance.GetMonsterSkinListHasNew(CurrentData.GetConfigId()));
			InventoryModel.Instance.RemoveNewAttributeItem(CurrentData.GetUniqueId());
			InventoryModel.Instance.SaveNewAttributeItemUniqueIdList();
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GetItemGridExtendToggle().ToggleState != 0)
		{
			SetSelected(bSelected: false, bForce: true);
		}
	}

	public void SetOnRefreshEvent(Action<VisionMediumItemGrid> call)
	{
		OnRefreshCallBack = call;
	}

	public bool CheckSelectedState(PhantomBattleData currentSelectData)
	{
		if (currentSelectData == CurrentData)
		{
			return true;
		}
		return false;
	}

	protected override void OnRefresh(PhantomBattleData data, bool isSelected, int gridIndex)
	{
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		CurrentIndex = gridIndex;
		InventoryModel instance = InventoryModel.Instance;
		int uniqueId = data.GetUniqueId();
		bool flag = instance.IsNewAttributeItem(uniqueId);
		PhantomItemData phantomItemData = instance.GetPhantomItemData(uniqueId);
		if (phantomItemData == null)
		{
			return;
		}
		List<VisionSlotData> currentSlotData = data.GetCurrentSlotData();
		int quality = data.GetQuality();
		bool value = !flag && PhantomBattleModel.Instance.GetMonsterSkinListHasNew(data.GetConfigId());
		MediumWarningPanelInfo warningPanelInfo = GetWarningPanelInfo(data);
		PhantomMediumItemGrid phantomMediumItemGrid = new PhantomMediumItemGrid
		{
			Data = data,
			ItemConfigId = data.GetConfigId(useSkin: true),
			BottomText = "+" + data.GetPhantomLevel(),
			StarLevel = quality,
			QualityId = quality,
			IsLockVisible = phantomItemData.GetIsLock(),
			IsDeprecate = phantomItemData.GetIsDeprecated(),
			IsRedDotVisible = value,
			IsNewVisible = flag,
			Level = data.GetCost(),
			IsLevelTextUseChangeColor = true,
			FetterGroupId = data.GetFetterGroupId(),
			WarningPanelInfo = warningPanelInfo
		};
		phantomMediumItemGrid.StackDisplayInfo = new PhantomStackDisplay
		{
			StackCount = phantomItemData.GetStackCount(),
			SelectedCount = 0,
			CanStack = PhantomStackUtil.CanStackWithSameSpec(data)
		};
		if (currentSlotData.Count > 0)
		{
			EVisionSlotState eVisionSlotState = currentSlotData[0]?.SlotState ?? EVisionSlotState.UnlockAndNoProp;
			EVisionSlotState eVisionSlotState2 = ((currentSlotData.Count <= 1) ? EVisionSlotState.UnlockAndNoProp : (currentSlotData[1]?.SlotState ?? EVisionSlotState.UnlockAndNoProp));
			EVisionSlotState eVisionSlotState3 = ((currentSlotData.Count <= 2) ? EVisionSlotState.UnlockAndNoProp : (currentSlotData[2]?.SlotState ?? EVisionSlotState.UnlockAndNoProp));
			switch (quality)
			{
			case 3:
				phantomMediumItemGrid.VisionSlotStateList = new int[1] { (int)eVisionSlotState };
				break;
			case 4:
				phantomMediumItemGrid.VisionSlotStateList = new int[2]
				{
					(int)eVisionSlotState,
					(int)eVisionSlotState2
				};
				break;
			case 5:
				phantomMediumItemGrid.VisionSlotStateList = new int[3]
				{
					(int)eVisionSlotState,
					(int)eVisionSlotState2,
					(int)eVisionSlotState3
				};
				break;
			}
		}
		if (PhantomBattleController.Instance.CheckIsEquip(uniqueId))
		{
			int? equipRole = PhantomBattleController.Instance.GetEquipRole(uniqueId);
			bool value2 = PhantomBattleModel.Instance.CheckPhantomIsMain(uniqueId);
			phantomMediumItemGrid.VisionRoleHeadInfo = new VisionRoleHeadInfo
			{
				RoleConfigId = equipRole,
				VisionUniqueId = uniqueId
			};
			phantomMediumItemGrid.IsMainVisionVisible = value2;
		}
		Apply(phantomMediumItemGrid);
		if ((int)GetItemGridExtendToggle().ToggleState != 0)
		{
			SetSelected(bSelected: false, bForce: true);
		}
		OnRefreshCallBack?.Invoke(this);
	}

	private MediumWarningPanelInfo? GetWarningPanelInfo(PhantomBattleData data)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (Source == ERoleViewSource.WheelTower)
		{
			int incrId = data.GetIncrId();
			EnergyInfo selectedEnergyInfo = WheelTowerModel.Instance.SelectedEnergyInfo;
			if (!selectedEnergyInfo.GetPhantomCanUse(incrId, RoleId))
			{
				int phantomOccupyRoleId = selectedEnergyInfo.GetPhantomOccupyRoleId(incrId, RoleId);
				Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(phantomOccupyRoleId);
				string multiText = TextConfig.Instance.GetMultiText("WheelTower_Occupy_Tip");
				MediumWarningPanelInfo mediumWarningPanelInfo = new MediumWarningPanelInfo
				{
					TipText = multiText
				};
				RoleInfo value = roleConfig.Value;
				mediumWarningPanelInfo.IconPath = value.Card;
				return mediumWarningPanelInfo;
			}
		}
		return null;
	}
}
