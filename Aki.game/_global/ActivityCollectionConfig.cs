using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityCollectionConfig : ConfigBase
{
	private static ActivityCollectionConfig? _Instance;

	public static ActivityCollectionConfig Instance => _Instance;

	public GatherActivity GetActivityCollectionConfig(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigGatherActivityById.GetConfig(id, true).Value;
	}

	public IReadOnlyList<GatherActivity> GetAllActivityCollectionConfig()
	{
		return ConfigGatherActivityAll.GetConfigList(true);
	}

	public static ActivityCollectionConfig GetOrCreateInstance()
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
		_Instance = new ActivityCollectionConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityCollectionConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
