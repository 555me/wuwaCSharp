using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class DiceGamePointConfig : ConfigBase
{
	private static DiceGamePointConfig? _Instance;

	public static DiceGamePointConfig Instance => _Instance;

	public IReadOnlyList<DiceGamePointGroupName>? GetPointGroups()
	{
		return ConfigDiceGamePointGroupNameAll.GetConfigList(true);
	}

	public IReadOnlyList<DiceGamePointScore>? GetPointScores(int pointsType)
	{
		return ConfigDiceGamePointScoreByPointsType.GetConfigList(pointsType, true);
	}

	public IReadOnlyList<DiceGameScoreList>? GetScoreConfigs()
	{
		return ConfigDiceGameScoreListAll.GetConfigList(true);
	}

	public IReadOnlyList<DiceGamePointGroupType>? GetPointGroupTypes()
	{
		return ConfigDiceGamePointGroupTypeAll.GetConfigList(true);
	}

	public static DiceGamePointConfig GetOrCreateInstance()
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
		_Instance = new DiceGamePointConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DiceGamePointConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
