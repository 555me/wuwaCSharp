using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class WeeklyRogueConfig : ConfigBase
{
	private static WeeklyRogueConfig? _Instance;

	public static WeeklyRogueConfig Instance => _Instance;

	public Nullable GetWeeklyRogueParam(int id)
	{
		return ConfigRogueWeeklyParamById.GetConfig(id, true);
	}

	public Nullable GetRogueWeeklyRoomType(int id)
	{
		return ConfigRogueWeeklyRoomTypeById.GetConfig(id, true);
	}

	public Nullable GetRogueWeeklyBuffPool(int id)
	{
		return ConfigRogueWeeklyBuffPoolById.GetConfig(id, true);
	}

	public IReadOnlyList<RogueWeeklyBuffPool>? GetRogueWeeklyBuffPoolByRelatedArtifactId(int artifactId)
	{
		return ConfigRogueWeeklyBuffPoolByRelatedArtifactId.GetConfigList(artifactId, true);
	}

	public Nullable GetRogueWeeklyQualityConfig(int id)
	{
		return ConfigRogueWeekQualityConfigById.GetConfig(id, true);
	}

	public Nullable GetRogueWeeklyRewardConfig(int id)
	{
		return ConfigRogueWeeklyRewardById.GetConfig(id, true);
	}

	public Nullable GetRogueWeeklyCycleConfig(int id)
	{
		return ConfigRogueWeeklyCycleById.GetConfig(id, true);
	}

	public Nullable GetRoomTypeConfig(int id)
	{
		return ConfigRogueWeeklyRoomTypeById.GetConfig(id, true);
	}

	public Nullable GetRoomPoolConfig(int id)
	{
		return ConfigRogueWeeklyRoomPoolById.GetConfig(id, true);
	}

	public Nullable GetRogueWeekTagConfig(int id)
	{
		return ConfigRogueWeekTagById.GetConfig(id, true);
	}

	public Nullable GetBlackFlowerConfig(int id)
	{
		return ConfigRogueWeeklyBFById.GetConfig(id, true);
	}

	public IReadOnlyList<RogueWeeklyBF> GetBlackFlowerConfigAll()
	{
		IReadOnlyList<RogueWeeklyBF> configList = ConfigRogueWeeklyBFAll.GetConfigList(true);
		if (configList == null)
		{
			return new List<RogueWeeklyBF>();
		}
		return configList;
	}

	public static WeeklyRogueConfig GetOrCreateInstance()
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
		_Instance = new WeeklyRogueConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeeklyRogueConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
