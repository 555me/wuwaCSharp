using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;

public class MailAttachmentData : ScrollViewDataBase
{
	private readonly int ItemId;

	private readonly int Count;

	private readonly bool WasPicked;

	private readonly ItemConfig Config;

	public MailAttachmentData(int id, int count, bool picked)
	{
		ItemId = id;
		Count = count;
		WasPicked = picked;
		Config = InventoryConfig.Instance.GetItemConfigData(ItemId);
	}

	public int GetItemId()
	{
		return ItemId;
	}

	public int GetCount()
	{
		return Count;
	}

	public bool GetPicked()
	{
		return WasPicked;
	}

	public ItemConfig GetItemConfig()
	{
		return Config;
	}
}
