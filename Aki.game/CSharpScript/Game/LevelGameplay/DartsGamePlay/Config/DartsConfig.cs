using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

[Config(0)]
public class DartsConfig : ConfigBase
{
	private static DartsConfig? _Instance;

	public static DartsConfig Instance => _Instance;

	public IReadOnlyList<DartLevelGroup>? GetLevelGroups()
	{
		return ConfigDartLevelGroupAll.GetConfigList(true);
	}

	public IReadOnlyList<DartLevel>? GetLevels()
	{
		return ConfigDartLevelAll.GetConfigList(true);
	}

	public Nullable GetLevel(int levelId)
	{
		return ConfigDartLevelById.GetConfig(levelId, true);
	}

	public IReadOnlyList<DartItem>? GetItems()
	{
		return ConfigDartItemAll.GetConfigList(true);
	}

	public IReadOnlyList<DartMode>? GetModes()
	{
		return ConfigDartModeAll.GetConfigList(true);
	}

	public Nullable GetMode(int modeId)
	{
		return ConfigDartModeById.GetConfig(modeId, true);
	}

	public DartsValueResult<Dictionary<EDartsMode, DartsModeRule>> BuildModeRules()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DartMode> modes = GetModes();
		if (modes == null || modes.Count == 0)
		{
			return DartsResult.FailValue<Dictionary<EDartsMode, DartsModeRule>>(EDartsResultCode.MissingData, "DartMode config is empty");
		}
		Dictionary<EDartsMode, DartsModeRule> dictionary = new Dictionary<EDartsMode, DartsModeRule>();
		foreach (DartMode item in modes)
		{
			DartMode current = item;
			if (!TryParseMode(current.Id, out var mode))
			{
				return DartsResult.FailValue<Dictionary<EDartsMode, DartsModeRule>>(EDartsResultCode.InvalidConfig, $"Unsupported DartMode.Id: {current.Id}");
			}
			if (current.Total <= 0 || current.MaxTurn <= 0)
			{
				return DartsResult.FailValue<Dictionary<EDartsMode, DartsModeRule>>(EDartsResultCode.InvalidConfig, $"Invalid DartMode values: id={current.Id}, total={current.Total}, maxTurn='{current.MaxTurn}'");
			}
			if (!dictionary.TryAdd(mode, new DartsModeRule
			{
				InitialScore = current.Total,
				RoundLimit = current.MaxTurn
			}))
			{
				return DartsResult.FailValue<Dictionary<EDartsMode, DartsModeRule>>(EDartsResultCode.InvalidConfig, $"Duplicate DartMode.Id: {current.Id}");
			}
		}
		return DartsResult.OkValue(dictionary);
	}

	public static bool TryParseMode(int modeId, out EDartsMode mode)
	{
		switch (modeId)
		{
		case 301:
			mode = EDartsMode.M301;
			return true;
		case 501:
			mode = EDartsMode.M501;
			return true;
		case 701:
			mode = EDartsMode.M701;
			return true;
		default:
			mode = EDartsMode.M301;
			return false;
		}
	}

	public static DartsConfig GetOrCreateInstance()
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
		_Instance = new DartsConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DartsConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
