using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Module.ItemDeliver;

public class DeliverData
{
	public GeneralContext? Context;

	public ItemDeliverExtraParam? ExtraParam;

	private readonly List<DeliverSlotData> SlotDataList = new List<DeliverSlotData>();

	public string NpcName = "";

	public string? TitleTextId;

	public string? DescriptionTextId;

	public DeliverData(string npcName, string? titleTextId = null, string? descriptionTextId = null, GeneralContext? content = null, ItemDeliverExtraParam? extraParam = null)
	{
		Context = content;
		ExtraParam = extraParam;
		NpcName = npcName;
		TitleTextId = titleTextId;
		DescriptionTextId = descriptionTextId;
	}

	public void Clear()
	{
		Context = null;
		ExtraParam = null;
		SlotDataList.Clear();
		NpcName = "";
		DescriptionTextId = "";
	}

	public DeliverSlotData? AddSlotData(List<int> itemIdList, int needCount, EHandInItemType handInType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (itemIdList == null || itemIdList.Count == 0)
		{
			return null;
		}
		DeliverSlotData deliverSlotData = new DeliverSlotData();
		deliverSlotData.Initialize(itemIdList, needCount, handInType);
		SlotDataList.Add(deliverSlotData);
		return deliverSlotData;
	}

	public List<DeliverSlotData> GetSlotDataList()
	{
		return SlotDataList;
	}

	public bool IsSlotEnough(int itemConfigId)
	{
		foreach (DeliverSlotData slotData in SlotDataList)
		{
			if (slotData.HasItem() && slotData.GetCurrentItemConfigId() == itemConfigId && slotData.IsEnough())
			{
				return true;
			}
		}
		return false;
	}

	public bool HasEmptySlot()
	{
		foreach (DeliverSlotData slotData in SlotDataList)
		{
			if (!slotData.HasItem())
			{
				return true;
			}
		}
		return false;
	}
}
