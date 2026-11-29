using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Item;
using CSharpScript.Launcher.Platform.PlatformSdk;

[Model(0)]
public class PayItemModel : ModelBase
{
	private List<PayItemData>? CurrentPayItemDataList = new List<PayItemData>();

	private readonly Dictionary<int, PayItemData> CurrencyPayItemMap = new Dictionary<int, PayItemData>();

	public string Version = "";

	private string? PayingItemName;

	private readonly Dictionary<string, DisplayProductInfo> ProductInfoMap = new Dictionary<string, DisplayProductInfo>();

	private static PayItemModel? _Instance;

	public static PayItemModel Instance => _Instance;

	public void UpdateProductInfoMap(IEnumerable<DisplayProductInfo> data)
	{
		foreach (DisplayProductInfo datum in data)
		{
			ProductInfoMap[datum.GoodId] = datum;
		}
	}

	public string? GetProductLabelByGoodsId(string goodsId)
	{
		if (!ProductInfoMap.TryGetValue(goodsId, out DisplayProductInfo value))
		{
			return null;
		}
		return value.GoodLabel;
	}

	public string? GetProductChannelGoodsIdByGoodsId(string goodsId)
	{
		if (!ProductInfoMap.TryGetValue(goodsId, out DisplayProductInfo value))
		{
			return null;
		}
		return value.ChannelGoodId;
	}

	public DisplayProductInfo? GetProductInfoByGoodsId(string goodsId)
	{
		if (!ProductInfoMap.TryGetValue(goodsId, out DisplayProductInfo value))
		{
			return null;
		}
		return value;
	}

	public string? GetProductCurrencyByGoodsId(string goodsId)
	{
		DisplayProductInfo val = (ProductInfoMap.TryGetValue(goodsId, out DisplayProductInfo value) ? value : null);
		string text = ((val != null && val.Price != null) ? val.Price : null);
		if (text != null)
		{
			Match match = Regex.Match(text, "[a-zA-Z]+$");
			if (!match.Success)
			{
				return null;
			}
			return match.Value;
		}
		return null;
	}

	public string? GetProductPriceByGoodsId(string goodsId)
	{
		DisplayProductInfo val = (ProductInfoMap.TryGetValue(goodsId, out DisplayProductInfo value) ? value : null);
		string text = ((val != null && val.Price != null) ? val.Price : null);
		if (text != null)
		{
			Match match = Regex.Match(text, "^[\\d,.]+");
			if (!match.Success)
			{
				return null;
			}
			return match.Value;
		}
		return null;
	}

	public List<PayItemData>? GetDataList()
	{
		return CurrentPayItemDataList;
	}

	public string? GetPayingItemName()
	{
		return PayingItemName;
	}

	public void CleanPayingItemName()
	{
		PayingItemName = null;
	}

	public PayShopItemBaseSt ConvertPayItemDataToPayShopItemBaseSt(PayItemData source)
	{
		return source.ConvertPayItemDataToPayShopItemBaseSt();
	}

	public void UpdatePayingItemName(int payItemId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable payItem = PayItemConfig.Instance.GetPayItem(payItemId);
		ItemConfig instance = ItemConfig.Instance;
		PayItem value = payItem.Value;
		string itemName = instance.GetItemName(value.ItemId);
		PayingItemName = itemName;
	}

	public void ResetSpecialBonus(IReadOnlyList<int> ids)
	{
		foreach (int id in ids)
		{
			if (CurrencyPayItemMap.TryGetValue(id, out PayItemData value))
			{
				value.CanSpecialBonus = true;
			}
		}
	}

	public void InitDataListByServer(IReadOnlyList<PayItemInfo> infos)
	{
		if (CurrentPayItemDataList.Count != 0 && infos.Count != 0)
		{
			CurrentPayItemDataList.Clear();
		}
		foreach (PayItemInfo info in infos)
		{
			PayItemData payItemData = new PayItemData();
			payItemData.Phrase(info);
			CurrentPayItemDataList.Add(payItemData);
			CurrencyPayItemMap[info.Id] = payItemData;
		}
	}

	protected override bool OnClear()
	{
		CurrentPayItemDataList.Clear();
		CurrentPayItemDataList = null;
		CurrencyPayItemMap.Clear();
		Version = "";
		PayingItemName = null;
		return true;
	}

	public ISDKPayment CreateSdkPayment(int payItemId, string orderId, string callBackUrl)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		Nullable payItem = PayItemConfig.Instance.GetPayItem(payItemId);
		ItemConfig instance = ItemConfig.Instance;
		PayItem value = payItem.Value;
		string itemName = instance.GetItemName(value.ItemId);
		ItemConfig instance2 = ItemConfig.Instance;
		value = payItem.Value;
		string itemDesc = instance2.GetItemDesc(value.ItemId);
		value = payItem.Value;
		int payId = value.PayId;
		string payIdAmount = RechargeModel.Instance.GetPayIdAmount(payId);
		string payIdProductId = RechargeModel.Instance.GetPayIdProductId(payId);
		SDKPayment sDKPayment = new SDKPayment
		{
			product_id = payIdProductId,
			cpOrderId = orderId,
			price = payIdAmount
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 2);
		defaultInterpolatedStringHandler.AppendFormatted(itemName);
		value = payItem.Value;
		defaultInterpolatedStringHandler.AppendFormatted(value.ItemCount);
		sDKPayment.goodsName = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 2);
		defaultInterpolatedStringHandler.AppendFormatted(itemDesc);
		value = payItem.Value;
		defaultInterpolatedStringHandler.AppendFormatted(value.ItemCount);
		sDKPayment.goodsDesc = defaultInterpolatedStringHandler.ToStringAndClear();
		sDKPayment.extraParams = " ";
		sDKPayment.callbackUrl = callBackUrl;
		sDKPayment.currency = "";
		return sDKPayment;
	}

	public bool HasBonusData()
	{
		if (CurrentPayItemDataList.Count == 0)
		{
			return false;
		}
		foreach (PayItemData currentPayItemData in CurrentPayItemDataList)
		{
			if (currentPayItemData.CanSpecialBonus)
			{
				return true;
			}
		}
		return false;
	}

	public static PayItemModel GetOrCreateInstance()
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
		_Instance = new PayItemModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PayItemModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
