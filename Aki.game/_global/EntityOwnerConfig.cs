using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class EntityOwnerConfig : ConfigBase
{
	private static EntityOwnerConfig? _Instance;

	public static EntityOwnerConfig Instance => _Instance;

	public Nullable GetEntityOwnerConfig(string guid)
	{
		return ConfigEntityOwnerDataByGuid.GetConfig(guid, true) ?? ((Nullable)null);
	}

	public Nullable CheckEntityOwnerConfig(string guid)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<EntityOwnerData> configList = ConfigEntityOwnerDataById.GetConfigList(guid, true);
		if (configList == null || configList.Count == 0)
		{
			return null;
		}
		return configList[0];
	}

	public static EntityOwnerConfig GetOrCreateInstance()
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
		_Instance = new EntityOwnerConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EntityOwnerConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
