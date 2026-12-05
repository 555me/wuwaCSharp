using System;
using Aki.Config;

[Config(0)]
public class MowingTowerConfig : ConfigBase
{
	private static MowingTowerConfig? _Instance;

	public static MowingTowerConfig Instance => _Instance;

	public Nullable GetBossMowingTowerConfigById(int id)
	{
		return ConfigMowTowerLevelsReById.GetConfig(id, true);
	}

	public Nullable GetMowingTowerRewardById(int id)
	{
		return ConfigMowTowerRewardReById.GetConfig(id, true);
	}

	public Nullable GetMowingTowerBuffById(int id)
	{
		return ConfigMowTowerBuffReById.GetConfig(id, true);
	}

	public static MowingTowerConfig GetOrCreateInstance()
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
		_Instance = new MowingTowerConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MowingTowerConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
