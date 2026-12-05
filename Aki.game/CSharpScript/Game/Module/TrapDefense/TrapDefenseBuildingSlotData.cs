namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingSlotData
{
	private TrapDefenseBuildingDevelopItemData? SlotData;

	private TrapDefenseBuildingDevelopItemData? TmpData;

	private bool Dirty;

	public int Index { get; }

	public static TrapDefenseBuildingSlotData Create(int index)
	{
		return new TrapDefenseBuildingSlotData(index);
	}

	private TrapDefenseBuildingSlotData(int index)
	{
		Index = index;
	}

	public int GetIndex()
	{
		return Index;
	}

	public TrapDefenseBuildingDevelopItemData? GetSlotData()
	{
		return SlotData;
	}

	public void InitSlotData(TrapDefenseBuildingDevelopItemData? data = null)
	{
		Dirty = false;
		TmpData = null;
		SlotData = data;
	}

	public bool SetSlotData(TrapDefenseBuildingDevelopItemData data = null, bool fromSlot = false)
	{
		if (!CanSetSlot() && data == null && !fromSlot)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("TowerDefense_Battle_SlotLock");
			return false;
		}
		if (data != null && !fromSlot && !CheckCanSetData(data))
		{
			return false;
		}
		if (data == null)
		{
			TrapDefenseBuildingDevelopItemData? slotData = SlotData;
			if ((slotData == null || !slotData.IsBuilding) && !fromSlot && !TrapDefenseModel.Instance.ViewModelBuildingDevelop.CheckAuxiliarySlot(isAdd: false))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("TowerDefense_Battle_AuxiliaryNeed");
				return false;
			}
		}
		TmpData = data;
		Dirty = true;
		return true;
	}

	private bool CheckCanSetData(TrapDefenseBuildingDevelopItemData data)
	{
		TrapDefenseBuildingSlotData trapDefenseBuildingSlotData = TrapDefenseModel.Instance.ViewModelBuildingDevelop.IsSlotData(data);
		if (trapDefenseBuildingSlotData != null)
		{
			trapDefenseBuildingSlotData.SetSlotData(SlotData, fromSlot: true);
			return true;
		}
		bool flag = SlotData != null && !SlotData.IsBuilding;
		if (!data.IsBuilding && !flag)
		{
			if (!TrapDefenseModel.Instance.ViewModelBuildingDevelop.CheckAuxiliarySlot(isAdd: true))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("TowerDefense_Battle_AuxiliaryMax");
				return false;
			}
		}
		else if ((data.IsBuilding & flag) && !TrapDefenseModel.Instance.ViewModelBuildingDevelop.CheckAuxiliarySlot(isAdd: false))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("TowerDefense_Battle_AuxiliaryNeed");
			return false;
		}
		return true;
	}

	public TrapDefenseBuildingDevelopItemData GetUploadData()
	{
		if (!Dirty)
		{
			return SlotData;
		}
		return TmpData;
	}

	public void ApplySlotData(bool isSuccess)
	{
		if (Dirty && isSuccess)
		{
			SlotData = TmpData;
		}
		TmpData = null;
		Dirty = false;
	}

	private bool CanSetSlot()
	{
		if (SlotData == null)
		{
			return true;
		}
		return !SlotData.GetLockInBattle();
	}
}
