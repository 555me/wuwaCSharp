using System;
using System.Buffers;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

[Model(0)]
public class PowerModel : ModelBase
{
	public enum EOverPowerRecoveryMode
	{
		Update,
		Stop,
		Full
	}

	private const int OVERPOWERSHOPID = 17;

	private readonly Dictionary<int, int> PowerItemMap = new Dictionary<int, int>();

	public int CurrentNeedPower;

	public int[] PowerItemKeyArray = new int[2] { 5, 6 };

	private readonly Dictionary<int, PowerData> PowerMap = new Dictionary<int, PowerData>();

	private List<PowerItemInfo>? PowerItemInfos;

	private bool CanShowPowerTip = true;

	private static PowerModel? _Instance;

	public List<PowerItemInfo> PowerItemInfoList
	{
		get
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			if (PowerItemInfos == null)
			{
				Dictionary<int, int> confSortRule = PowerConfig.Instance.GetConfSortRule();
				Nullable[] array = ArrayPool<Nullable>.Shared.Rent(confSortRule.Keys.Count);
				try
				{
					int num = 0;
					foreach (int key in confSortRule.Keys)
					{
						Nullable config = ConfigItemInfoById.GetConfig(key, true);
						array[num++] = config;
					}
					PowerItemInfos = new List<PowerItemInfo>(confSortRule.Keys.Count);
					Span<Nullable> span = array.AsSpan(0, confSortRule.Keys.Count);
					for (int i = 0; i < span.Length; i++)
					{
						Nullable val = span[i];
						if (val.HasValue)
						{
							ItemInfo value = val.Value;
							PowerItemInfo powerItemInfo = new PowerItemInfo(value.Id);
							value = val.Value;
							powerItemInfo.ItemName = value.Name;
							PowerItemInfo powerItemInfo2 = powerItemInfo;
							if (confSortRule.TryGetValue(powerItemInfo2.ItemId, out var value2))
							{
								powerItemInfo2.IsHideWhenZero = value2 != 0;
							}
							PowerItemInfos.Add(powerItemInfo2);
						}
					}
				}
				finally
				{
					ArrayPool<Nullable>.Shared.Return(array);
				}
				List<int> confSortList = new List<int>(confSortRule.Keys);
				PowerItemInfos.Sort((PowerItemInfo info1, PowerItemInfo info2) =>
				{
					int num6 = confSortList.IndexOf(info1.ItemId);
					int num7 = confSortList.IndexOf(info2.ItemId);
					return num6 - num7;
				});
			}
			foreach (PowerItemInfo powerItemInfo3 in PowerItemInfos)
			{
				int? num2 = 0;
				powerItemInfo3.StackValue = new int?(InventoryModel.Instance.GetItemCountByConfigId(powerItemInfo3.ItemId)).GetValueOrDefault();
				List<ShopItemFullInfo> shopItemInfoByShopId = GetShopItemInfoByShopId(powerItemInfo3.ShopId);
				int num3 = -1;
				for (int num4 = 0; num4 < shopItemInfoByShopId.Count; num4++)
				{
					ShopItemFullInfo shopItemFullInfo = shopItemInfoByShopId[num4];
					if (!shopItemFullInfo.IsSoldOut() && shopItemFullInfo.Price.ContainsKey(powerItemInfo3.ItemId))
					{
						num3 = num4;
						break;
					}
				}
				if (num3 == -1)
				{
					ShopItemFullInfo shopItemFullInfo2 = shopItemInfoByShopId[shopItemInfoByShopId.Count - 1];
					powerItemInfo3.RenewValue = ((powerItemInfo3.ItemId != 6) ? shopItemFullInfo2.StackSize : 0);
					powerItemInfo3.CostValue = shopItemFullInfo2.GetPrice(powerItemInfo3.ItemId);
					powerItemInfo3.GoodsId = shopItemFullInfo2.Id;
					powerItemInfo3.RemainCount = ((powerItemInfo3.ItemId == 6) ? powerItemInfo3.StackValue : 0);
				}
				num3 = -1;
				for (int num5 = 0; num5 < shopItemInfoByShopId.Count; num5++)
				{
					ShopItemFullInfo shopItemFullInfo3 = shopItemInfoByShopId[num5];
					if (shopItemFullInfo3.IsUnlocked() && !shopItemFullInfo3.IsSoldOut() && shopItemFullInfo3.Price.ContainsKey(powerItemInfo3.ItemId))
					{
						num3 = num5;
						break;
					}
				}
				if (num3 >= 0)
				{
					ShopItemFullInfo shopItemFullInfo4 = shopItemInfoByShopId[num3];
					powerItemInfo3.RenewValue = ((powerItemInfo3.ItemId != 6) ? shopItemFullInfo4.StackSize : 0);
					powerItemInfo3.CostValue = shopItemFullInfo4.GetPrice(powerItemInfo3.ItemId);
					powerItemInfo3.GoodsId = shopItemFullInfo4.Id;
					int remainCount = ((shopItemFullInfo4.BuyLimit < 0) ? shopItemFullInfo4.BuyLimit : (shopItemInfoByShopId.Count - num3));
					powerItemInfo3.RemainCount = remainCount;
				}
			}
			return PowerItemInfos;
		}
	}

	public bool NeedUpdateCountDown => GetPowerDataById(5).GetNeedUpdateFlag();

	public int PowerCount => GetPowerDataById(5).GetCurrentPower();

	public int PowerWithConvertedCount
	{
		get
		{
			PowerData powerDataById = GetPowerDataById(5);
			PowerData powerDataById2 = GetPowerDataById(6);
			return powerDataById.GetCurrentPower() + powerDataById2.GetCurrentPower();
		}
	}

	public static PowerModel Instance => _Instance;

	public PowerItemInfo? GetPowerItemInfos(int itemId)
	{
		foreach (PowerItemInfo powerItemInfo in PowerItemInfoList)
		{
			if (powerItemInfo.ItemId == itemId)
			{
				return powerItemInfo;
			}
		}
		return null;
	}

	protected override bool OnInit()
	{
		PowerItemMap[10800] = 5;
		PowerItemMap[6] = 6;
		CanShowPowerTip = true;
		return true;
	}

	protected override bool OnClear()
	{
		CanShowPowerTip = false;
		return true;
	}

	public void UpdatePowerRenewTimer()
	{
		foreach (KeyValuePair<int, PowerData> item in PowerMap)
		{
			item.Value.CheckPowerUpdate();
		}
	}

	public void UpdatePowerData(EnergyInfo[]? data)
	{
		if (data != null)
		{
			Log.Instance.Info((ELogModule)97, (ELogAuthor)28, "当前体力数据", new ReadOnlySpan<(string, object)>(("data", (object)data)));
			foreach (EnergyInfo data2 in data)
			{
				RefreshPowerInfos(data2);
			}
		}
	}

	public void RefreshPowerInfos(EnergyInfo? data)
	{
		if (data != null)
		{
			int id = data.Id;
			GetPowerDataById(id).Phrase(id, data.EnergyCount, data.LastRenewEnergyTime);
		}
	}

	public bool CheckItemIfPowerItem(int itemId)
	{
		return Array.IndexOf(PowerItemKeyArray, itemId) >= 0;
	}

	public PowerData GetPowerDataById(int itemId)
	{
		int key = itemId;
		if (PowerItemMap.TryGetValue(itemId, out var value))
		{
			key = value;
		}
		if (!PowerMap.TryGetValue(key, out PowerData value2))
		{
			value2 = ((itemId != 6) ? new PowerData() : new OverPowerData());
			PowerMap.Add(key, value2);
		}
		return value2;
	}

	private List<ShopItemFullInfo> GetShopItemInfoByShopId(int shopId)
	{
		List<ShopItemFullInfo> shopItemList = ShopModel.Instance.GetShopItemList(shopId);
		if (shopItemList.Count == 0)
		{
			Log.Instance.Error((ELogModule)97, (ELogAuthor)50, "体力系统获取商店数据失败", default(ReadOnlySpan<(string, object)>));
			return shopItemList;
		}
		shopItemList.Sort((ShopItemFullInfo info1, ShopItemFullInfo info2) => info1.Id - info2.Id);
		return shopItemList;
	}

	public bool IsPowerEnough(int? neededPower)
	{
		if ((neededPower.HasValue && neededPower.GetValueOrDefault() != 0) || 1 == 0)
		{
			return PowerCount >= neededPower.Value;
		}
		return true;
	}

	public bool IsPowerWithConvertedEnough(int? neededPower)
	{
		if ((neededPower.HasValue && neededPower.GetValueOrDefault() != 0) || 1 == 0)
		{
			return PowerWithConvertedCount >= neededPower.Value;
		}
		return true;
	}

	public int GetCurrentNeedPower(int? neededPower)
	{
		if (IsPowerEnough(neededPower))
		{
			return 0;
		}
		if (!neededPower.HasValue)
		{
			return 0;
		}
		return neededPower.Value - PowerCount;
	}

	public Nullable GetOverPowerShopConfig()
	{
		return ShopConfig.Instance.GetShopFixedInfoByItemId(7, 17);
	}

	public bool GetCanShowPowerTip()
	{
		return CanShowPowerTip;
	}

	public void SetCanShowPowerTip(bool state)
	{
		CanShowPowerTip = state;
	}

	public static PowerModel GetOrCreateInstance()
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
		_Instance = new PowerModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PowerModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
