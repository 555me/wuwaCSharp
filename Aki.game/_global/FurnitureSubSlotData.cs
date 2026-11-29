using System.Collections.Generic;

public class FurnitureSubSlotData : FurnitureSlotDataBase
{
	protected int RootFurnitureEntityId;

	protected int RootFurnitureConfigId;

	protected int SlotIndex;

	public override EFurnitureSlotType GetSlotType()
	{
		return EFurnitureSlotType.SubSlot;
	}

	public void DeepCopy(FurnitureSubSlotData other)
	{
		DeepCopy((FurnitureSlotDataBase)other);
		RootFurnitureEntityId = other.RootFurnitureEntityId;
		RootFurnitureConfigId = other.RootFurnitureConfigId;
		SlotIndex = other.SlotIndex;
	}

	public bool Compare(FurnitureSubSlotData other)
	{
		if (!Compare((FurnitureSlotDataBase)other))
		{
			return false;
		}
		if (RootFurnitureEntityId != other.RootFurnitureEntityId)
		{
			return false;
		}
		if (RootFurnitureConfigId != other.RootFurnitureConfigId)
		{
			return false;
		}
		if (SlotIndex != other.SlotIndex)
		{
			return false;
		}
		return true;
	}

	public void SetSlotData(int rootFurnitureEntityId, int rootFurnitureConfigId, int slotIndex, int slotTagId, List<int> excludedFurnitureIds)
	{
		RootFurnitureEntityId = rootFurnitureEntityId;
		RootFurnitureConfigId = rootFurnitureConfigId;
		SlotIndex = slotIndex;
		SlotTagId = slotTagId;
		ExcludedFurnitureIds = excludedFurnitureIds;
	}

	public override void PlaceFurniture(int furnitureConfigId)
	{
		PlacedFurnitureConfigId = furnitureConfigId;
	}

	public override void UnPlaceFurniture()
	{
		PlacedFurnitureConfigId = 0;
	}

	public int GetRootFurnitureEntityId()
	{
		return RootFurnitureEntityId;
	}

	public int GetRootFurnitureConfigId()
	{
		return RootFurnitureConfigId;
	}

	public int GetSlotIndex()
	{
		return SlotIndex;
	}
}
