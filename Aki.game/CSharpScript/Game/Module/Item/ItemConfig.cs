using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.Item;

[Config(0)]
public class ItemConfig : ConfigBase
{
	private static ItemConfig? _Instance;

	public static ItemConfig Instance => _Instance;

	public Nullable GetConfig(int itemConfigId)
	{
		Nullable config = ConfigItemInfoById.GetConfig(itemConfigId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)54, (ELogAuthor)16, "获取物品配置错误", new ReadOnlySpan<(string, object)>(("itemConfigId", (object)itemConfigId)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<ItemInfo>? GetConfigListByItemType(int itemType)
	{
		return ConfigItemInfoByItemType.GetConfigList(itemType, true);
	}

	public Nullable GetSpecialItemConfig(int specialItemId)
	{
		Nullable config = ConfigSpecialItemById.GetConfig(specialItemId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)54, (ELogAuthor)38, "获取特殊物品配置错误", new ReadOnlySpan<(string, object)>(("specialItemId", (object)specialItemId)));
			return null;
		}
		return config;
	}

	public Nullable GetMainTypeConfig(int mainType)
	{
		Nullable config = ConfigItemMainTypeById.GetConfig(mainType, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)54, (ELogAuthor)16, "获取物品主类型配置错误", new ReadOnlySpan<(string, object)>(("mainType", (object)mainType)));
			return null;
		}
		return config;
	}

	public Nullable GetQualityConfig(int qualityId)
	{
		Nullable config = ConfigQualityInfoById.GetConfig(qualityId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)54, (ELogAuthor)16, "获取获取物品品质配置错误", new ReadOnlySpan<(string, object)>(("qualityId", (object)qualityId)));
			return null;
		}
		return config;
	}

	public int GetItemListMaxSize()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("item_list_max_size");
		if (!intConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)8, "外入包列表最大数量无法找到, 请检测c.参数字段\"item_list_max_size\"", default(ReadOnlySpan<(string, object)>));
		}
		return intConfig.Value;
	}

	public int GetPriorItemListMaxSize()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("item_prior_list_max_size");
		if (!intConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)5, "外入包列表最大数量无法找到, 请检测c.参数字段\"item_prior_list_max_size\"", default(ReadOnlySpan<(string, object)>));
		}
		return intConfig.Value;
	}

	public string GetItemName(int itemId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(itemId);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			ItemInfo valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		string text = (string)obj;
		if (text != null)
		{
			return ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? string.Empty;
		}
		return string.Empty;
	}

	public string? GetItemDesc(int itemId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(itemId);
		if (!config.HasValue)
		{
			return null;
		}
		ItemInfo value = config.Value;
		Span<int> showTypesBytes = value.GetShowTypesBytes();
		int num = ((showTypesBytes.Length > 0) ? showTypesBytes[0] : 0);
		if (num == 0)
		{
			return null;
		}
		Nullable itemShowTypeConfig = InventoryConfig.Instance.GetItemShowTypeConfig(num);
		if (!itemShowTypeConfig.HasValue)
		{
			return null;
		}
		ItemShowType value2 = itemShowTypeConfig.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null);
	}

	public string? GetItemAttributeDesc(int itemId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(itemId);
		if (!config.HasValue)
		{
			return null;
		}
		ItemInfo value = config.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.AttributesDescription, (string)null);
	}

	public static ItemConfig GetOrCreateInstance()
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
		_Instance = new ItemConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
