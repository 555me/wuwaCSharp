using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class PowerConfig : ConfigBase
{
	private readonly HashSet<int> PowerShopIds = new HashSet<int>();

	private static PowerConfig? _Instance;

	public static PowerConfig Instance => _Instance;

	public Dictionary<int, int> GetConfSortRule()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		string[] array = ConfigCommonParamById.GetStringConfig("energy_sort").Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			int key = int.Parse(array2[0]);
			int value = int.Parse(array2[1]);
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public int GetPowerNaturalLimit()
	{
		return ConfigCommonParamById.GetIntConfig("renew_energy_limit").GetValueOrDefault();
	}

	public int GetPowerChargeLimit()
	{
		return ConfigCommonParamById.GetIntConfig("charge_energy_limit").GetValueOrDefault();
	}

	public int GetPowerIncreaseSpan()
	{
		return ConfigCommonParamById.GetIntConfig("renew_energy_timespan").GetValueOrDefault();
	}

	public int GetOverPowerLimit()
	{
		return ConfigCommonParamById.GetIntConfig("store_energy_limit").GetValueOrDefault();
	}

	public int GetOverPowerRecoverTimeSpan()
	{
		return ConfigCommonParamById.GetIntConfig("store_energy_timespan").GetValueOrDefault();
	}

	public int GetSingleTimeExchangePowerLimit()
	{
		return ConfigCommonParamById.GetIntConfig("single_time_get_max").GetValueOrDefault();
	}

	public IReadOnlyList<int> GetPowerCurrencyIds()
	{
		return ConfigCommonParamById.GetIntArrayConfig("PowerTipsIdArray") ?? new _003C_003Ez__ReadOnlySingleElementList<int>(0);
	}

	public HashSet<int> GetPowerShopIds()
	{
		if (PowerShopIds.Count != 0)
		{
			return PowerShopIds;
		}
		foreach (EPowerShopType value in Enum.GetValues(typeof(EPowerShopType)))
		{
			PowerShopIds.Add((int)value);
		}
		return PowerShopIds;
	}

	public static PowerConfig GetOrCreateInstance()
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
		_Instance = new PowerConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PowerConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
