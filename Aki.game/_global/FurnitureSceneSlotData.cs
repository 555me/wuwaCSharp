using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

public class FurnitureSceneSlotData : FurnitureSlotDataBase
{
	protected int SlotEntityId;

	protected List<FurnitureSubSlotData> SubSlotDataList = new List<FurnitureSubSlotData>();

	protected int MapId;

	public override EFurnitureSlotType GetSlotType()
	{
		return EFurnitureSlotType.SceneSlot;
	}

	public void SetSceneSlotData(int mapId, int slotEntityId)
	{
		MapId = mapId;
		SlotEntityId = slotEntityId;
		IFurnitureSlot sceneSlotEntitySlotInfo = FurnitureModel.Instance.GetSceneSlotEntitySlotInfo(mapId, slotEntityId);
		if (sceneSlotEntitySlotInfo != null)
		{
			SlotTagId = sceneSlotEntitySlotInfo.FurnitureTag;
			ExcludedFurnitureIds = sceneSlotEntitySlotInfo.ExcludedFurnitureIds ?? new List<int>();
		}
	}

	public void DeepCopy(FurnitureSceneSlotData other)
	{
		DeepCopy((FurnitureSlotDataBase)other);
		SlotEntityId = other.SlotEntityId;
		SubSlotDataList = new List<FurnitureSubSlotData>();
		for (int i = 0; i < other.SubSlotDataList.Count; i++)
		{
			FurnitureSubSlotData other2 = other.SubSlotDataList[i];
			FurnitureSubSlotData furnitureSubSlotData = new FurnitureSubSlotData();
			furnitureSubSlotData.DeepCopy(other2);
			SubSlotDataList.Add(furnitureSubSlotData);
		}
		MapId = other.MapId;
	}

	public bool Compare(FurnitureSceneSlotData other)
	{
		if (!Compare((FurnitureSlotDataBase)other))
		{
			return false;
		}
		if (MapId != other.MapId)
		{
			return false;
		}
		if (SlotEntityId != other.SlotEntityId)
		{
			return false;
		}
		if (SubSlotDataList.Count != other.SubSlotDataList.Count)
		{
			return false;
		}
		for (int i = 0; i < SubSlotDataList.Count; i++)
		{
			if (!SubSlotDataList[i].Compare(other.SubSlotDataList[i]))
			{
				return false;
			}
		}
		return true;
	}

	public IFurnitureSceneSlotDiff GetSceneSlotDiff(FurnitureSceneSlotData other)
	{
		int rootFurnitureToUnPlace = 0;
		int rootFurnitureToPlace = 0;
		if (PlacedFurnitureConfigId != other.PlacedFurnitureConfigId)
		{
			rootFurnitureToUnPlace = PlacedFurnitureConfigId;
			rootFurnitureToPlace = other.PlacedFurnitureConfigId;
		}
		List<FurnitureSubSlotData> subSlotDataList = GetSubSlotDataList();
		List<FurnitureSubSlotData> subSlotDataList2 = other.GetSubSlotDataList();
		int[] array = new int[subSlotDataList.Count];
		int[] array2 = new int[subSlotDataList2.Count];
		for (int i = 0; i < SubSlotDataList.Count; i++)
		{
			int placedFurnitureConfigId = SubSlotDataList[i].GetPlacedFurnitureConfigId();
			if (placedFurnitureConfigId <= 0)
			{
				array[i] = 0;
				continue;
			}
			if (i >= subSlotDataList2.Count)
			{
				array[i] = placedFurnitureConfigId;
				continue;
			}
			int placedFurnitureConfigId2 = subSlotDataList2[i].GetPlacedFurnitureConfigId();
			if (placedFurnitureConfigId != placedFurnitureConfigId2)
			{
				array[i] = placedFurnitureConfigId;
			}
			else
			{
				array[i] = 0;
			}
		}
		for (int j = 0; j < subSlotDataList2.Count; j++)
		{
			int placedFurnitureConfigId3 = subSlotDataList2[j].GetPlacedFurnitureConfigId();
			if (placedFurnitureConfigId3 <= 0)
			{
				array2[j] = 0;
			}
			else if (j >= subSlotDataList.Count)
			{
				array2[j] = placedFurnitureConfigId3;
			}
			else if (subSlotDataList[j].GetPlacedFurnitureConfigId() != placedFurnitureConfigId3)
			{
				array2[j] = placedFurnitureConfigId3;
			}
			else
			{
				array2[j] = 0;
			}
		}
		return new FurnitureSceneSlotDiff
		{
			RootFurnitureToUnPlace = rootFurnitureToUnPlace,
			RootFurnitureToPlace = rootFurnitureToPlace,
			SubFurnitureListToUnPlace = array,
			SubFurnitureListToPlace = array2
		};
	}

	public override void PlaceFurniture(int furnitureConfigId)
	{
		PlacedFurnitureConfigId = furnitureConfigId;
		ClearSubSlotDataList();
		IReadOnlyList<IFurnitureSlot> subSlotInfos = FurnitureModel.Instance.GetSubSlotInfos(furnitureConfigId);
		if (subSlotInfos != null)
		{
			for (int i = 0; i < subSlotInfos.Count; i++)
			{
				IFurnitureSlot val = subSlotInfos[i];
				FurnitureSubSlotData furnitureSubSlotData = new FurnitureSubSlotData();
				furnitureSubSlotData.SetSlotData(SlotEntityId, furnitureConfigId, i, val.FurnitureTag, val.ExcludedFurnitureIds ?? new List<int>());
				SubSlotDataList.Add(furnitureSubSlotData);
			}
		}
	}

	public override void UnPlaceFurniture()
	{
		PlacedFurnitureConfigId = 0;
		ClearSubSlotDataList();
	}

	public void ClearSubSlotDataList()
	{
		SubSlotDataList.Clear();
	}

	public FurnitureSubSlotData GetSubSlotData(int index)
	{
		return SubSlotDataList[index];
	}

	public int GetSubSlotDataListLength()
	{
		return SubSlotDataList.Count;
	}

	public List<FurnitureSubSlotData> GetSubSlotDataList()
	{
		return SubSlotDataList;
	}

	public int GetSlotEntityId()
	{
		return SlotEntityId;
	}
}
