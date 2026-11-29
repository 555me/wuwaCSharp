using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;

[Config(0)]
public class ExchangeRewardConfig : ConfigBase
{
	private static ExchangeRewardConfig? _Instance;

	public static ExchangeRewardConfig Instance => _Instance;

	public Nullable GetExchangeRewardConfig(int? id)
	{
		if (!id.HasValue || id.Value == 0)
		{
			return null;
		}
		return ConfigExchangeRewardById.GetConfig(id.Value, true);
	}

	public Nullable GetExchangeShareConfig(int? id)
	{
		if (!id.HasValue || id.Value == 0)
		{
			return null;
		}
		return ConfigExchangeSharedById.GetConfig(id.Value, true);
	}

	public List<TItem> GetExchangeRewardPreviewRewardList(int exchangeId, int? worldLevel = null)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		if (exchangeId == 0)
		{
			return new List<TItem>();
		}
		Nullable exchangeRewardConfig = GetExchangeRewardConfig(exchangeId);
		List<TItem> list = new List<TItem>();
		if (!exchangeRewardConfig.HasValue)
		{
			return list;
		}
		ExchangeReward value = exchangeRewardConfig.Value;
		Dictionary<int, IntIntMap> dictionary = value.PreviewReward();
		int num = ((worldLevel.GetValueOrDefault() != 0) ? worldLevel.Value : WorldLevelModel.Instance.CurWorldLevel);
		Dictionary<int, int> dictionary2 = null;
		IntIntMap val;
		if (dictionary.ContainsKey(num))
		{
			val = dictionary[num];
			int mapIntIntLength = val.MapIntIntLength;
			for (int i = 0; i < mapIntIntLength; i++)
			{
				val = dictionary[num];
				DicIntInt value2 = val.MapIntInt(i).Value;
				if (dictionary2 == null)
				{
					dictionary2 = new Dictionary<int, int>();
				}
				dictionary2.Add(value2.Key, value2.Value);
			}
		}
		else
		{
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				if (dictionary.ContainsKey(num2))
				{
					val = dictionary[num2];
					int mapIntIntLength2 = val.MapIntIntLength;
					for (int j = 0; j < mapIntIntLength2; j++)
					{
						val = dictionary[num2];
						DicIntInt value3 = val.MapIntInt(j).Value;
						if (dictionary2 == null)
						{
							dictionary2 = new Dictionary<int, int>();
						}
						dictionary2.Add(value3.Key, value3.Value);
					}
					break;
				}
			}
		}
		if (dictionary2 == null)
		{
			value = exchangeRewardConfig.Value;
			Dictionary<int, int> dictionary3 = value.RewardId();
			int num3 = 0;
			if (dictionary3.ContainsKey(num))
			{
				num3 = dictionary3[num];
			}
			else
			{
				for (int num4 = num - 1; num4 >= 0; num4--)
				{
					if (dictionary3.ContainsKey(num4))
					{
						num3 = dictionary3[num4];
						break;
					}
				}
			}
			if (num3 > 0)
			{
				Nullable config = ConfigDropPackageById.GetConfig(num3, true);
				if (config.HasValue)
				{
					DropPackage value4 = config.Value;
					dictionary2 = value4.DropPreview();
				}
			}
		}
		if (dictionary2 != null)
		{
			foreach (KeyValuePair<int, int> item2 in dictionary2)
			{
				int key = item2.Key;
				int value5 = item2.Value;
				TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value5);
				list.Add(item);
			}
		}
		return list;
	}

	public int GetExchangeRewardMaxCount(int id)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable exchangeRewardConfig = GetExchangeRewardConfig(id);
		if (!exchangeRewardConfig.HasValue)
		{
			return 0;
		}
		ExchangeReward valueOrDefault = exchangeRewardConfig.GetValueOrDefault();
		return valueOrDefault.MaxCount;
	}

	public int GetShareMaxCount(int id)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable exchangeShareConfig = GetExchangeShareConfig(id);
		if (!exchangeShareConfig.HasValue)
		{
			return 0;
		}
		ExchangeShared valueOrDefault = exchangeShareConfig.GetValueOrDefault();
		return valueOrDefault.MaxCount;
	}

	public Dictionary<int, int> GetShareCost(int id)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable exchangeShareConfig = GetExchangeShareConfig(id);
		object obj;
		if (!exchangeShareConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			ExchangeShared valueOrDefault = exchangeShareConfig.GetValueOrDefault();
			obj = valueOrDefault.Cost();
		}
		if (obj == null)
		{
			obj = new Dictionary<int, int>();
		}
		return (Dictionary<int, int>)obj;
	}

	public Dictionary<int, int>? GetExchangeCost(int id)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable exchangeRewardConfig = GetExchangeRewardConfig(id);
		if (!exchangeRewardConfig.HasValue)
		{
			return null;
		}
		ExchangeReward value = exchangeRewardConfig.Value;
		return value.Cost();
	}

	public int? GetExchangeShareId(int id)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable exchangeRewardConfig = GetExchangeRewardConfig(id);
		if (!exchangeRewardConfig.HasValue)
		{
			return null;
		}
		ExchangeReward value = exchangeRewardConfig.Value;
		return value.SharedId;
	}

	public static ExchangeRewardConfig GetOrCreateInstance()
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
		_Instance = new ExchangeRewardConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ExchangeRewardConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
