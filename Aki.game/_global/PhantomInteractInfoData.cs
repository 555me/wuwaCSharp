using System.Collections.Generic;
using Aki.Protocol;

public class PhantomInteractInfoData
{
	public Dictionary<int, int> EquippedMonsterIdMap = new Dictionary<int, int>();

	public List<PhantomInteractItemData> EquippedVisionData = new List<PhantomInteractItemData>();

	public List<IPhantomInteractGridData> GridItemDataList = new List<IPhantomInteractGridData>();

	public Dictionary<int, PhantomInteractGridData> GridItemDataMap = new Dictionary<int, PhantomInteractGridData>();

	private int GridSortFunc(IPhantomInteractGridData a, IPhantomInteractGridData b)
	{
		return a.SortId - b.SortId;
	}

	public void LoadFromProto(PhantomInteractionUnlockNotify proto)
	{
		EquippedMonsterIdMap.Clear();
		GridItemDataMap.Clear();
		EquippedVisionData.Clear();
		GridItemDataList.Clear();
		List<int> list = new List<int>();
		foreach (int equipedMonsterId in proto.EquipedMonsterIds)
		{
			list.Add(equipedMonsterId);
		}
		if (list.Count <= 0)
		{
			list = new List<int> { 0, 0, 0, 0, 0, 0, 0, 0 };
		}
		foreach (int item in list)
		{
			if (item <= 0)
			{
				PhantomInteractItemData phantomInteractItemData = new PhantomInteractItemData();
				phantomInteractItemData.LoadEmpty(EquippedVisionData.Count);
				EquippedVisionData.Add(phantomInteractItemData);
			}
			else
			{
				PhantomInteractItemData phantomInteractItemData2 = new PhantomInteractItemData();
				int count = EquippedVisionData.Count;
				phantomInteractItemData2.LoadData(count, item);
				EquippedVisionData.Add(phantomInteractItemData2);
				EquippedMonsterIdMap[item] = count;
			}
		}
		foreach (UnlockIllustratedPhantom unlockIllustratedPhantom in proto.UnlockIllustratedPhantoms)
		{
			PhantomInteractGridData phantomInteractGridData = new PhantomInteractGridData();
			int monsterId = unlockIllustratedPhantom.MonsterId;
			int inSlotIndex = (EquippedMonsterIdMap.TryGetValue(monsterId, out var value) ? value : (-1));
			phantomInteractGridData.LoadData(unlockIllustratedPhantom);
			phantomInteractGridData.InSlotIndex = inSlotIndex;
			GridItemDataList.Add(phantomInteractGridData);
			GridItemDataMap[monsterId] = phantomInteractGridData;
		}
	}

	public bool UpdateFromProto(PhantomInteractionInfoUpdateNotify proto)
	{
		UnlockIllustratedPhantom unlockIllustratedPhantom = proto.UnlockIllustratedPhantom;
		if (unlockIllustratedPhantom == null)
		{
			return false;
		}
		int monsterId = unlockIllustratedPhantom.MonsterId;
		if (GridItemDataMap.TryGetValue(monsterId, out PhantomInteractGridData value) && value != null)
		{
			value.LoadData(unlockIllustratedPhantom);
			return false;
		}
		PhantomInteractGridData phantomInteractGridData = new PhantomInteractGridData();
		phantomInteractGridData.LoadData(unlockIllustratedPhantom);
		GridItemDataMap[monsterId] = phantomInteractGridData;
		GridItemDataList.Add(phantomInteractGridData);
		GridItemDataList.Sort(GridSortFunc);
		return true;
	}
}
