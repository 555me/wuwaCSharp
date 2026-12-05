using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ItemExchangeConfig : ConfigBase
{
	private static ItemExchangeConfig? _Instance;

	public static ItemExchangeConfig Instance => _Instance;

	public IReadOnlyList<ItemExchangeContent> GetExChangeConfigList(int itemId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ItemExchangeContent> configList = ConfigItemExchangeContentAll.GetConfigList(true);
		List<ItemExchangeContent> list = new List<ItemExchangeContent>();
		if (configList != null)
		{
			foreach (ItemExchangeContent item in configList)
			{
				ItemExchangeContent current = item;
				if (current.ItemId == itemId)
				{
					list.Add(current);
				}
			}
		}
		list.Sort((ItemExchangeContent a, ItemExchangeContent b) => a.Times - b.Times);
		return list;
	}

	public Nullable GetFirstExChangeConfigList(int itemId)
	{
		return ConfigItemExchangeContentByItemId.GetConfig(itemId, true);
	}

	public Nullable GetItemExchangeLimit(int itemId)
	{
		return ConfigItemExchangeLimitByItemId.GetConfig(itemId, true);
	}

	public static ItemExchangeConfig GetOrCreateInstance()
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
		_Instance = new ItemExchangeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemExchangeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
