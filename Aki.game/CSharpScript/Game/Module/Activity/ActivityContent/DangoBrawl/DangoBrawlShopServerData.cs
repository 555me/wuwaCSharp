using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlShopServerData
{
	private DangoBrawlShopInfo? ShopInfo;

	private readonly Dictionary<int, DangoBrawlShopSlotInfo> SlotMap = new Dictionary<int, DangoBrawlShopSlotInfo>();

	public DangoBrawlShopInfo? MyShopInfo => ShopInfo;

	public void Init(DangoBrawlShopInfo val)
	{
		UpdateShopInfo(val);
	}

	public void UpdateShopInfo(DangoBrawlShopInfo val)
	{
		ShopInfo = val;
		SlotMap.Clear();
		foreach (DangoBrawlShopSlotInfo slot in val.Slots)
		{
			SlotMap[slot.Item.Uid] = slot;
		}
	}

	public DangoBrawlShopSlotInfo? GetSlotInfo(int uid)
	{
		if (!SlotMap.TryGetValue(uid, out DangoBrawlShopSlotInfo value))
		{
			return null;
		}
		return value;
	}

	public int GetSlotIndex(int uid)
	{
		if (!SlotMap.TryGetValue(uid, out DangoBrawlShopSlotInfo value))
		{
			return -1;
		}
		DangoBrawlShopInfo? shopInfo = ShopInfo;
		if (((shopInfo != null) ? shopInfo.Slots : null) == null)
		{
			return -1;
		}
		return ShopInfo.Slots.IndexOf(value);
	}

	public bool SetSlotLocked(int uid, bool locked)
	{
		if (!SlotMap.TryGetValue(uid, out DangoBrawlShopSlotInfo value))
		{
			return false;
		}
		value.Locked = locked;
		return true;
	}

	public int RemoveSlot(int uid)
	{
		if (!SlotMap.TryGetValue(uid, out DangoBrawlShopSlotInfo value))
		{
			return -1;
		}
		int slotIndex = GetSlotIndex(uid);
		value.Item = null;
		SlotMap.Remove(uid);
		return slotIndex;
	}
}
