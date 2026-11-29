using System;
using System.Collections.Generic;
using Aki.Config;

public abstract class FurnitureSlotDataBase
{
	protected int PlacedFurnitureConfigId;

	protected int SlotTagId;

	protected List<int> ExcludedFurnitureIds = new List<int>();

	public abstract EFurnitureSlotType GetSlotType();

	public abstract void PlaceFurniture(int furnitureConfigId);

	public abstract void UnPlaceFurniture();

	public void DeepCopy(FurnitureSlotDataBase other)
	{
		PlacedFurnitureConfigId = other.PlacedFurnitureConfigId;
		SlotTagId = other.SlotTagId;
		ExcludedFurnitureIds = new List<int>(other.ExcludedFurnitureIds);
	}

	public bool Compare(FurnitureSlotDataBase other)
	{
		if (PlacedFurnitureConfigId != other.PlacedFurnitureConfigId)
		{
			return false;
		}
		if (SlotTagId != other.SlotTagId)
		{
			return false;
		}
		if (ExcludedFurnitureIds.Count != other.ExcludedFurnitureIds.Count)
		{
			return false;
		}
		for (int i = 0; i < ExcludedFurnitureIds.Count; i++)
		{
			if (ExcludedFurnitureIds[i] != other.ExcludedFurnitureIds[i])
			{
				return false;
			}
		}
		return true;
	}

	public int GetPlacedFurnitureConfigId()
	{
		return PlacedFurnitureConfigId;
	}

	public int GetSlotTagId()
	{
		return SlotTagId;
	}

	public List<int> GetExcludedFurnitureIds()
	{
		return ExcludedFurnitureIds;
	}

	public bool CheckCanPlace(int furnitureConfigId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable furnitureConfig = FurnitureConfig.Instance.GetFurnitureConfig(furnitureConfigId);
		if (!furnitureConfig.HasValue)
		{
			return false;
		}
		return CheckCanPlaceByConfig(furnitureConfig.Value);
	}

	public bool CheckCanPlaceByConfig(Furniture config)
	{
		int id = config.Id;
		int num = -1;
		for (int i = 0; i < ExcludedFurnitureIds.Count; i++)
		{
			if (ExcludedFurnitureIds[i] == id)
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			return false;
		}
		if (config.TagId != SlotTagId)
		{
			return false;
		}
		return true;
	}

	public bool IsPlaced()
	{
		return PlacedFurnitureConfigId != 0;
	}
}
