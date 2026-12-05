using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class WuWuLogisticsConfig : ConfigBase
{
	private static WuWuLogisticsConfig? _Instance;

	public static WuWuLogisticsConfig Instance => _Instance;

	public IReadOnlyList<WuWuLogisticsDesc>? GetDescListByGroupId(int groupId)
	{
		return ConfigWuWuLogisticsDescByGroupId.GetConfigList(groupId, true);
	}

	public Nullable GetDescById(int id)
	{
		return ConfigWuWuLogisticsDescById.GetConfig(id, true);
	}

	public Nullable GetTaskPackageById(int id)
	{
		return ConfigWuWuTaskPackageById.GetConfig(id, true);
	}

	public IReadOnlyList<WuWuTaskPackage>? GetAllTaskPackage()
	{
		return ConfigWuWuTaskPackageAll.GetConfigList(true);
	}

	public Nullable GetWeekTaskById(int id)
	{
		return ConfigWuWuWeekTaskById.GetConfig(id, true);
	}

	public IReadOnlyList<WuWuWeekTask>? GetWeekTaskByWrapId(int wrapId)
	{
		return ConfigWuWuWeekTaskByWrapId.GetConfigList(wrapId, true);
	}

	public static WuWuLogisticsConfig GetOrCreateInstance()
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
		_Instance = new WuWuLogisticsConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WuWuLogisticsConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
