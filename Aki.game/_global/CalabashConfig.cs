using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class CalabashConfig : ConfigBase
{
	private static CalabashConfig? _Instance;

	public int MaxTipCd => ConfigCommonParamById.GetIntConfig("VisionUnlockDisplayTime").Value;

	public int DelayTime => ConfigCommonParamById.GetIntConfig("VisionUnlockDelayTime").Value;

	public static CalabashConfig Instance => _Instance;

	public Nullable GetCalabashConfigByLevel(int level)
	{
		Nullable config = ConfigCalabashLevelByLevel.GetConfig(level, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)10, "获取鸣域终端配置失败，请检查配置表", new ReadOnlySpan<(string, object)>(("level", (object)level)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<CalabashLevel>? GetCalabashConfigList()
	{
		return ConfigCalabashLevelAll.GetConfigList(true);
	}

	public string GetCalabashQuality(int level)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CalabashLevel value = GetCalabashConfigByLevel(level).Value;
		return value.QualityDescription;
	}

	public IReadOnlyList<CalabashDevelopReward>? GetCalabashDevelopList()
	{
		return ConfigCalabashDevelopRewardAll.GetConfigList(true);
	}

	public Nullable GetCalabashDevelopRewardByMonsterId(int monsterId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCalabashDevelopRewardByMonsterId.GetConfig(monsterId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)10, "获取鸣域终端养成奖励配置失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("MonsterId", (object)monsterId)));
		}
		return config.Value;
	}

	public string GetMonsterNameByMonsterId(int monsterId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		CalabashDevelopReward value = GetCalabashDevelopRewardByMonsterId(monsterId).Value;
		MonsterInfo value2 = ConfigMonsterInfoById.GetConfig(value.MonsterInfoId, true).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null) ?? "";
	}

	public CalabashDevelopCondition GetCalabashConditionById(int id)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCalabashDevelopConditionById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)10, "获取鸣域终端养成条件配置失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config.Value;
	}

	public int GetCalabashConditionExp(int id)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return GetCalabashConditionRewardExp(GetCalabashConditionById(id));
	}

	public int GetCalabashConditionRewardExp(CalabashDevelopCondition config)
	{
		Dictionary<int, int> dictionary = config.RewardExp();
		if (dictionary == null)
		{
			return 0;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("CalabashExpItemId");
		if (intConfig == 0)
		{
			return 0;
		}
		if (!dictionary.TryGetValue(intConfig.Value, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetCalabashMaxLevel()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<CalabashLevel>? calabashConfigList = GetCalabashConfigList();
		int num = 0;
		foreach (CalabashLevel item in calabashConfigList)
		{
			CalabashLevel current = item;
			if (num < current.Level)
			{
				num = current.Level;
			}
		}
		return num;
	}

	public Nullable GetConditionInfo(int upConditionId)
	{
		return ConfigConditionGroupById.GetConfig(upConditionId, true);
	}

	public int GetVisionBatchRecoveryMaxCount()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomRefiningMaxCount").Value;
	}

	public IReadOnlyList<CalabashDevelopReward>? GetCalabashRewardListByAreaId(int areaId)
	{
		return ConfigCalabashDevelopRewardByInteractAreaId.GetConfigList(areaId, true);
	}

	public IReadOnlyList<PhantomDirectRefining>? GetPhantomDirectRefiningAll()
	{
		return ConfigPhantomDirectRefiningAll.GetConfigList(true);
	}

	public static CalabashConfig GetOrCreateInstance()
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
		_Instance = new CalabashConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CalabashConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
