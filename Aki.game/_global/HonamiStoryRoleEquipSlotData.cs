public class HonamiStoryRoleEquipSlotData
{
	private bool IsUnlock;

	private HonamiStoryEquipItemData? ItemData;

	private readonly int SlotId;

	public HonamiStoryRoleEquipSlotData(int slotId)
	{
		SlotId = slotId;
	}

	public int GetSlotId()
	{
		return SlotId;
	}

	public bool GetIsUnlock()
	{
		return IsUnlock;
	}

	public void SetIsUnlock(bool value)
	{
		IsUnlock = value;
	}

	public void SetItemData(HonamiStoryEquipItemData? itemData)
	{
		ItemData = itemData;
	}

	public HonamiStoryEquipItemData? GetItemData()
	{
		return ItemData;
	}
}
