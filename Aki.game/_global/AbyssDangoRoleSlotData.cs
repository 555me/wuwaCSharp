public class AbyssDangoRoleSlotData
{
	private int SlotIndex = -1;

	private int UniqueId;

	private int ItemId;

	private int DangoRoleId;

	public int GetSlotIndex()
	{
		return SlotIndex;
	}

	public int GetDangoId()
	{
		return DangoRoleId;
	}

	public int GetIncId()
	{
		return UniqueId;
	}

	public int GetEquipId()
	{
		return ItemId;
	}

	public string GetPassiveSkillDesc()
	{
		if (ItemId > 0)
		{
			return DangoAbyssModel.Instance.GetPluginItemInfoById(UniqueId).GetPassiveSkillDesc();
		}
		return "";
	}

	public void SetDangoRoleId(int id)
	{
		DangoRoleId = id;
	}

	public void Refresh(int slotIndex, int uniqueId, int itemId)
	{
		SlotIndex = slotIndex;
		UniqueId = uniqueId;
		ItemId = itemId;
	}
}
