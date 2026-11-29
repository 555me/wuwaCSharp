using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class InfluenceConfig : ConfigBase
{
	private static InfluenceConfig? _Instance;

	public static InfluenceConfig Instance => _Instance;

	public List<Country> GetCountriesByIds(int[] ids)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (ids.Length != 0)
		{
			List<Country> list = new List<Country>();
			for (int i = 0; i < ids.Length; i++)
			{
				list.Add(ConfigCountryById.GetConfig(ids[i], true).Value);
			}
			list.Sort((Country a, Country b) => a.Id - b.Id);
			return list;
		}
		return new List<Country>();
	}

	public List<Country> GetCountryList()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Country> configList = ConfigCountryAll.GetConfigList(true);
		List<Country> list = new List<Country>();
		foreach (Country item in configList)
		{
			Country current = item;
			if (current.Id != 0 && current.Id != 9999)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public Nullable GetCountryConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCountryById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public Nullable GetStateConfig(int stateId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigStateByStateId.GetConfig(stateId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public List<Influence> GetCountryInfluence(int id)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		List<Influence> list = new List<Influence>();
		if (id == 0)
		{
			Nullable influenceConfig = GetInfluenceConfig(0);
			if (influenceConfig.HasValue)
			{
				list.Add(influenceConfig.Value);
			}
		}
		else
		{
			Nullable countryConfig = GetCountryConfig(id);
			if (!countryConfig.HasValue)
			{
				return list;
			}
			Country value = countryConfig.Value;
			if (value.Influences().Length == 0)
			{
				IReadOnlyList<Influence> configList = ConfigInfluenceAll.GetConfigList(true);
				for (int i = 0; i < configList.Count; i++)
				{
					list.Add(configList[i]);
				}
			}
			else
			{
				int num = 0;
				while (true)
				{
					int num2 = num;
					value = countryConfig.Value;
					if (num2 >= value.Influences().Length)
					{
						break;
					}
					value = countryConfig.Value;
					Nullable influenceConfig2 = GetInfluenceConfig(value.Influences()[num]);
					if (influenceConfig2.HasValue)
					{
						list.Add(influenceConfig2.Value);
					}
					num++;
				}
			}
		}
		return list;
	}

	public string GetCountryTitle(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable countryConfig = GetCountryConfig(id);
		if (countryConfig.HasValue)
		{
			Country value = countryConfig.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null);
		}
		return "";
	}

	public Nullable GetInfluenceConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigInfluenceById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public string GetInfluenceTitle(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable influenceConfig = GetInfluenceConfig(id);
		if (influenceConfig.HasValue)
		{
			Influence value = influenceConfig.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null);
		}
		return "";
	}

	public bool GetInfluenceIfShowInDailyTask(int influenceId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable influenceConfig = GetInfluenceConfig(influenceId);
		if (influenceConfig.HasValue)
		{
			Influence value = influenceConfig.Value;
			return value.DailyTaskShow == 1;
		}
		return false;
	}

	public bool GetCountryIfShowInDailyTask(int countryId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable countryConfig = GetCountryConfig(countryId);
		if (countryConfig.HasValue)
		{
			Country value = countryConfig.Value;
			return value.DailyTaskShow == 1;
		}
		return false;
	}

	public static InfluenceConfig GetOrCreateInstance()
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
		_Instance = new InfluenceConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InfluenceConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
