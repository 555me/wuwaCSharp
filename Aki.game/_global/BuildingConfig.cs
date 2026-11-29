using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class BuildingConfig : ConfigBase
{
	private static BuildingConfig? _Instance;

	public static BuildingConfig Instance => _Instance;

	public IReadOnlyList<Building> GetBuildingAll()
	{
		IReadOnlyList<Building> configList = ConfigBuildingAll.GetConfigList(true);
		return configList ?? new List<Building>();
	}

	public Building GetBuildingById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigBuildingById.GetConfig(id, true).GetValueOrDefault();
	}

	public BuildingUpGradeCurve GetBuildingUpGradeCurveByGroupIdAndLevel(int groupId, int level)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ConfigBuildingUpGradeCurveByGroupIdAndLevel.GetConfig(groupId, level, true).GetValueOrDefault();
	}

	public IReadOnlyList<BuildingUpGradeCurve> GetBuildingUpGradeCurveByGroupId(int groupId)
	{
		IReadOnlyList<BuildingUpGradeCurve> configList = ConfigBuildingUpGradeCurveByGroupId.GetConfigList(groupId, true);
		return configList ?? new List<BuildingUpGradeCurve>();
	}

	public static BuildingConfig GetOrCreateInstance()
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
		_Instance = new BuildingConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BuildingConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
