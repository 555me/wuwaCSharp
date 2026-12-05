using System;
using System.Collections.Generic;
using Aki.Config;

public class MoonTogetherConfig : ConfigBase
{
	private static MoonTogetherConfig? _Instance;

	public static MoonTogetherConfig Instance => _Instance;

	public IReadOnlyList<MotorRoleCategory>? GetRoleAreaList()
	{
		return ConfigMotorRoleCategoryAll.GetConfigList(true);
	}

	public Nullable GetRoleAreaById(int areaId)
	{
		return ConfigMotorRoleCategoryById.GetConfig(areaId, true);
	}

	public Nullable GetVehicleRidingRolesById(int roleId)
	{
		return ConfigVehicleRidingRolesById.GetConfig(roleId, true);
	}

	public static MoonTogetherConfig GetOrCreateInstance()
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
		_Instance = new MoonTogetherConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoonTogetherConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
