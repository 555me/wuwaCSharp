using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.Module.ItemDeliver;

public class DeliverSlotData
{
	private List<int> ItemRangeList = new List<int>();

	private HashSet<int> ItemRangeSet = new HashSet<int>();

	private int NeedCount;

	public EHandInItemType HandInType;

	private int CurrentItemConfigId;

	private int CurrentCount;

	public void Initialize(List<int> itemIdList, int needCount, EHandInItemType handInType)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ItemRangeList = itemIdList;
		ItemRangeSet = new HashSet<int>(itemIdList);
		NeedCount = needCount;
		HandInType = handInType;
		CurrentItemConfigId = 0;
		CurrentCount = 0;
	}

	public bool SetItem(int itemConfigId, int count)
	{
		if (!CanSet(itemConfigId))
		{
			return false;
		}
		CurrentItemConfigId = itemConfigId;
		CurrentCount = count;
		return true;
	}

	public void ClearItem()
	{
		CurrentItemConfigId = 0;
		CurrentCount = 0;
	}

	public bool CanSet(int itemConfigId)
	{
		if (CurrentItemConfigId > 0 && CurrentItemConfigId != itemConfigId)
		{
			return false;
		}
		if (!ItemRangeSet.Contains(itemConfigId))
		{
			return false;
		}
		return true;
	}

	public bool IsEnough()
	{
		return CurrentCount >= NeedCount;
	}

	public bool HasItem()
	{
		return CurrentItemConfigId > 0;
	}

	public IReadOnlySet<int> GetItemRangeSet()
	{
		return ItemRangeSet;
	}

	public IReadOnlyList<int> GetItemRangeList()
	{
		return ItemRangeList;
	}

	public int GetNeedCount()
	{
		return NeedCount;
	}

	public int GetCurrentItemConfigId()
	{
		return CurrentItemConfigId;
	}

	public int GetCurrentCount()
	{
		return CurrentCount;
	}

	public void SetCurrentCount(int count)
	{
		CurrentCount = count;
	}
}
