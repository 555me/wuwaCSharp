using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class PropertyIndexConfig : ConfigBase
{
	private static PropertyIndexConfig? _Instance;

	public static PropertyIndexConfig Instance => _Instance;

	public Nullable GetPropertyIndexInfo(int id)
	{
		return ConfigPropertyIndexById.GetConfig(id, true);
	}

	public string GetPropertyIndexIcon(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		PropertyIndex value = GetPropertyIndexInfo(id).Value;
		return value.Icon;
	}

	public string GetPropertyIndexLocalName(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		PropertyIndex value = GetPropertyIndexInfo(id).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) ?? "";
	}

	public string GetPropertyIndexName(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		PropertyIndex value = GetPropertyIndexInfo(id).Value;
		return value.Name;
	}

	public IReadOnlyList<PropertyIndex>? GetPropertyIndexList()
	{
		return ConfigPropertyIndexAll.GetConfigList(true);
	}

	public static PropertyIndexConfig GetOrCreateInstance()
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
		_Instance = new PropertyIndexConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PropertyIndexConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
