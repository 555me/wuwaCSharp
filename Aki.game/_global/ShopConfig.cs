using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ShopConfig : ConfigBase
{
	private static ShopConfig? _Instance;

	public static ShopConfig Instance => _Instance;

	public string? GetTextConfig(string key)
	{
		return TextConfig.Instance.GetTextById(key);
	}

	public string? GetShopName(string shopNameId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(shopNameId, (string)null);
	}

	public ShopInfo GetShopInfoConfig(int shopId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigShopInfoById.GetConfig(shopId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)67, (ELogAuthor)19, "查表ShopInfo错误", new ReadOnlySpan<(string, object)>(("Id", (object)shopId)));
		}
		return config.Value;
	}

	public IReadOnlyList<ShopFixed> GetFixedShopList(int shopId)
	{
		IReadOnlyList<ShopFixed> configList = ConfigShopFixedByShopId.GetConfigList(shopId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)67, (ELogAuthor)19, "表ShopFixed配置找不到", new ReadOnlySpan<(string, object)>(("ShopId", (object)shopId)));
		}
		return configList;
	}

	public Nullable GetShopFixedInfoByItemId(int shopId, int id)
	{
		Nullable config = ConfigShopFixedByShopIdAndId.GetConfig(shopId, id, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ShopId", shopId);
			buffer[1] = ("Id", id);
			instance.Error((ELogModule)67, (ELogAuthor)19, "表ShopFixed配置找不到", (ReadOnlySpan<(string, object)>)buffer);
		}
		return config;
	}

	public static ShopConfig GetOrCreateInstance()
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
		_Instance = new ShopConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ShopConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
