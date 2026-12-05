using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class SpecialItemConfig : ConfigBase
{
	private static SpecialItemConfig? _Instance;

	public static SpecialItemConfig Instance => _Instance;

	public Nullable GetConfig(int configId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigItemInfoById.GetConfig(configId, true);
		if (config.HasValue)
		{
			ItemInfo value = config.Value;
			if (value.SpecialItem)
			{
				return ConfigSpecialItemById.GetConfig(configId, true) ?? ((Nullable)null);
			}
		}
		return null;
	}

	public List<int> GetAllowTagIds(int configId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSpecialItemById.GetConfig(configId, true);
		List<int> list = new List<int>();
		SpecialItem value = config.Value;
		string[] array = value.AllowTags();
		foreach (string text in array)
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(text);
			list.Add(tagIdByName);
		}
		return list;
	}

	public List<int> GetBanTagIds(int configId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSpecialItemById.GetConfig(configId, true);
		List<int> list = new List<int>();
		SpecialItem value = config.Value;
		string[] array = value.BanTags();
		foreach (string text in array)
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(text);
			list.Add(tagIdByName);
		}
		return list;
	}

	public static SpecialItemConfig GetOrCreateInstance()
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
		_Instance = new SpecialItemConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SpecialItemConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
