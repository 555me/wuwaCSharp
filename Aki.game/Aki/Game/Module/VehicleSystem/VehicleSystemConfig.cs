using System;
using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Module.VehicleSystem;

[Config(0)]
public class VehicleSystemConfig : ConfigBase
{
	private static VehicleSystemConfig? _Instance;

	public static VehicleSystemConfig Instance => _Instance;

	public Nullable GetVehicleEntryConfig(int functionId)
	{
		return ConfigVehicleEntryByFunctionId.GetConfig(functionId, true);
	}

	public IReadOnlyList<VehicleEntry>? GetVehicleEntryConfigList()
	{
		return ConfigVehicleEntryAll.GetConfigList(true);
	}

	public static VehicleSystemConfig GetOrCreateInstance()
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
		_Instance = new VehicleSystemConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VehicleSystemConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
