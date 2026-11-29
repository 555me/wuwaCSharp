using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class BossRushConfig : ConfigBase
{
	private static BossRushConfig? _Instance;

	public static BossRushConfig Instance => _Instance;

	public Nullable GetBossRushActivityConfigById(int id)
	{
		return ConfigBossRushActivityById.GetConfig(id, true);
	}

	public Nullable GetBossRushByActivityIdAndInstanceId(int id, int instanceId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<BossRushActivity> configList = ConfigBossRushActivityByActivityIdAndInstanceId.GetConfigList(id, instanceId, true);
		if (configList == null || configList.Count == 0)
		{
			return null;
		}
		return configList[0];
	}

	public Nullable GetBossRushBuffConfigById(int id)
	{
		return ConfigBossRushBuffById.GetConfig(id, true);
	}

	public Nullable GetBossRushScoreConfigById(int id)
	{
		return ConfigBossRushScoreById.GetConfig(id, true);
	}

	public int GetBossRushMarkTypeByActivityId(int id)
	{
		return 0;
	}

	public int GetBossRushMarkByActivityId(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigBossRushMapMarkByActivityId.GetConfig(id, true);
		if (!config.HasValue)
		{
			return 0;
		}
		BossRushMapMark value = config.Value;
		return value.MarkId;
	}

	public BossRushTaskConfig GetBossRushTaskConfig(int id)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigBossRushTaskConfigByTaskId.GetConfig(id, true);
		if (!config.HasValue)
		{
			throw new Exception($"BossRushTaskConfig not found for id: {id}");
		}
		return config.Value;
	}

	public IReadOnlyList<BossRushTaskTab> GetBossRushTabListByActivityId(int id)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<BossRushTaskTab> configList = ConfigBossRushTaskTabAll.GetConfigList(true);
		IReadOnlyList<BossRushTaskConfig> configList2 = ConfigBossRushTaskConfigAll.GetConfigList(true);
		if (configList == null || configList2 == null)
		{
			return new List<BossRushTaskTab>();
		}
		List<BossRushTaskTab> list = new List<BossRushTaskTab>();
		foreach (BossRushTaskTab item in configList)
		{
			BossRushTaskTab current = item;
			if (current.ActivityId == id)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public Nullable GetBossRushTabByTabId(int id)
	{
		return ConfigBossRushTaskTabByTabId.GetConfig(id, true);
	}

	public Nullable GetBossRushBuffDescByClassLevel(int buffId, int classLevel)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable bossRushBuffConfigById = GetBossRushBuffConfigById(buffId);
		if (!bossRushBuffConfigById.HasValue)
		{
			return null;
		}
		BossRushBuff value = bossRushBuffConfigById.Value;
		int[] array = value.PopDescIdList();
		if (array.Length > classLevel)
		{
			return ConfigBossRushBuffDescById.GetConfig(array[classLevel], true);
		}
		return null;
	}

	public static BossRushConfig GetOrCreateInstance()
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
		_Instance = new BossRushConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BossRushConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
