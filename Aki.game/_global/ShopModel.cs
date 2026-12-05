using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;

[Model(0)]
public class ShopModel : ModelBase
{
	public ShopItemFullInfo? OpenItemInfo;

	private Dictionary<int, Shop>? ShopList;

	private string Version = "";

	public int InteractTarget;

	public long? CurrentInteractCreatureDataLongId;

	private static ShopModel? _Instance;

	public string VersionId
	{
		get
		{
			return Version;
		}
		set
		{
			Version = value;
		}
	}

	public static ShopModel Instance => _Instance;

	protected override bool OnInit()
	{
		ShopList = new Dictionary<int, Shop>();
		return true;
	}

	public Shop? GetShopInfo(int shopId)
	{
		if (ShopList == null)
		{
			return null;
		}
		if (ShopList.TryGetValue(shopId, out Shop value))
		{
			return value;
		}
		return null;
	}

	public ShopItemInfoNew? GetShopItem(int shopId, int id)
	{
		return GetShopInfo(shopId)?.GetItemInfo(id);
	}

	public Nullable GetShopConfig(int shopId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ShopConfig.Instance.GetShopInfoConfig(shopId);
	}

	public void UpdateShopListData(IEnumerable<ShopInfo> shopInfoList)
	{
		foreach (ShopInfo shopInfo in shopInfoList)
		{
			UpdateShopData(shopInfo);
		}
	}

	public void UpdateShopData(ShopInfo shopInfo)
	{
		Shop shopInfo2 = GetShopInfo(shopInfo.ShopId);
		if (shopInfo2 == null)
		{
			shopInfo2 = new Shop(shopInfo);
			ShopList.Add(shopInfo.ShopId, shopInfo2);
		}
		else
		{
			shopInfo2.UpdateRefreshTime(shopInfo.UpdateTime);
			shopInfo2.UpdateShopItemList((IEnumerable<ShopItemInfoNew>)shopInfo.ItemInfoList);
		}
		EventSystem.Instance.Emit(EEventName.ShopUpdate, (int?)shopInfo.ShopId);
	}

	public void UpdateItemData(ShopBuyResponse shopBuyResponse)
	{
		ShopItemInfoNew shopItem = GetShopItem(shopBuyResponse.ShopId, shopBuyResponse.Id);
		if (shopItem != null)
		{
			shopItem.BoughtCount = shopBuyResponse.BoughtCount;
		}
	}

	public bool IsOpen(int shopId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable shopConfig = GetShopConfig(shopId);
		if (!shopConfig.HasValue)
		{
			return false;
		}
		FunctionModel instance = FunctionModel.Instance;
		ShopInfo value = shopConfig.Value;
		return instance.IsOpen(value.OpenId);
	}

	public List<ShopItemFullInfo> GetShopItemList(int shopId)
	{
		GetShopInfo(shopId);
		Shop shopInfo = GetShopInfo(shopId);
		List<ShopItemFullInfo> list = new List<ShopItemFullInfo>();
		if (shopInfo == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, ShopItemInfoNew> item2 in shopInfo.GetItemList())
		{
			ShopItemInfoNew value = item2.Value;
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(value.ItemId);
			if (itemConfigData != null)
			{
				ShopItemFullInfo item = new ShopItemFullInfo(itemConfigData, value, shopId);
				list.Add(item);
			}
		}
		list.Sort((ShopItemFullInfo a, ShopItemFullInfo b) =>
		{
			if (a.IsOutOfStock() != b.IsOutOfStock())
			{
				if (!a.IsOutOfStock())
				{
					return -1;
				}
				return 1;
			}
			if (a.IsInteractive() != b.IsInteractive())
			{
				if (!a.IsInteractive())
				{
					return 1;
				}
				return -1;
			}
			if (a.IsUnlocked() != b.IsUnlocked())
			{
				if (!a.IsUnlocked())
				{
					return -1;
				}
				return 1;
			}
			return (a.SortIndex != b.SortIndex) ? (a.SortIndex - b.SortIndex) : a.Id.CompareTo(b.Id);
		});
		return list;
	}

	public ShopItemFullInfo? GetShopItemFullInfoByShopIdAndItemId(int shopId, int itemId)
	{
		foreach (ShopItemFullInfo shopItem in GetShopItemList(shopId))
		{
			if (shopItem.Id == itemId)
			{
				return shopItem;
			}
		}
		return null;
	}

	public static ShopModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ShopModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ShopModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
