using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;

[Config(0)]
public class PayItemConfig : ConfigBase
{
	private static PayItemConfig? _Instance;

	public static PayItemConfig Instance => _Instance;

	public IReadOnlyList<PayItem>? GetPayItemList()
	{
		return ConfigPayItemAll.GetConfigList(true);
	}

	public string? GetProductIdByPayId(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPayById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return null;
		}
		Pay valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.ProductId;
	}

	public string? GetProductIdByPayItemId(int payItemId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPayItemById.GetConfig(payItemId, true);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			PayItem valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.PayId;
		}
		int? num2 = num;
		if (!num2.HasValue)
		{
			return null;
		}
		Nullable config2 = ConfigPayById.GetConfig(num2.Value, true);
		if (!config2.HasValue)
		{
			return null;
		}
		Pay valueOrDefault2 = config2.GetValueOrDefault();
		return valueOrDefault2.ProductId;
	}

	public Nullable GetPayConf(int payId)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		string currentSelectPayServerName = LoginServerModel.Instance.GetCurrentSelectPayServerName();
		if (KuroSdkController.Instance.CanUseSdk())
		{
			IReadOnlyList<Pay> configList = ConfigPayByPayIdAndRegion.GetConfigList(payId, currentSelectPayServerName, true);
			if (configList != null && configList.Count > 0)
			{
				return configList[0];
			}
		}
		IReadOnlyList<Pay> configList2 = ConfigPayByPayIdAndRegion.GetConfigList(payId, currentSelectPayServerName, true);
		if (configList2 != null && configList2.Count > 0)
		{
			return configList2[0];
		}
		return null;
	}

	public IReadOnlyList<Pay>? GetCurrentRegionPayConfigList()
	{
		return ConfigPayByRegion.GetConfigList(LoginServerModel.Instance.GetCurrentSelectPayServerName(), true);
	}

	public string GetPayShowCurrency()
	{
		if (KuroSdkController.Instance.GetIfGlobalSdk())
		{
			return GetGlobalCurrencyChar();
		}
		return GetMainlandCurrencyChar();
	}

	public string GetPayShow(int payId)
	{
		string text = KuroSdkModel.Instance?.GetQueryProductShowPrice(payId.ToString());
		if (text != null)
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string payShowCurrency = GetPayShowCurrency();
		stringBuilder.Append(payShowCurrency);
		string payIdAmount = RechargeModel.Instance.GetPayIdAmount(payId);
		stringBuilder.Append(payIdAmount);
		return stringBuilder.ToString();
	}

	public int? GetPayIdByPayItemId(int payItemId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPayItemById.GetConfig(payItemId, true);
		if (!config.HasValue)
		{
			return null;
		}
		PayItem valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.PayId;
	}

	public Nullable GetPayItem(int payItemId)
	{
		return ConfigPayItemById.GetConfig(payItemId, true);
	}

	public int? GetWaitPaySuccessTime()
	{
		return ConfigCommonParamById.GetIntConfig("MaxWaitSuccessTime");
	}

	public string? GetMainlandCurrencyChar()
	{
		return ConfigCommonParamById.GetStringConfig("MainlandCurrencyChar");
	}

	public string? GetGlobalCurrencyChar()
	{
		return ConfigCommonParamById.GetStringConfig("GlobalCurrencyChar");
	}

	public Nullable GetRechargeGiftConfig(int id)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (PayGift config in ConfigPayGiftAll.GetConfigList(true))
		{
			PayGift current = config;
			if (current.Id == id)
			{
				return current;
			}
		}
		return null;
	}

	public int GetRechargeItemRate()
	{
		return ConfigCommonParamById.GetIntConfig("RechargeItemRate").GetValueOrDefault();
	}

	public string GetRegionMainCurrency()
	{
		IReadOnlyList<string> readOnlyList = ConfigCommonParamById.GetStringArrayConfig("RegionMainCurrency") ?? Array.Empty<string>();
		string currentSelectPayServerName = LoginServerModel.Instance.GetCurrentSelectPayServerName();
		int count = readOnlyList.Count;
		for (int i = 0; i < count; i++)
		{
			string[] array = readOnlyList[i].Split(":");
			if (array.Length == 2 && array[0] == currentSelectPayServerName)
			{
				return array[1];
			}
		}
		return "";
	}

	public static PayItemConfig GetOrCreateInstance()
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
		_Instance = new PayItemConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PayItemConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
