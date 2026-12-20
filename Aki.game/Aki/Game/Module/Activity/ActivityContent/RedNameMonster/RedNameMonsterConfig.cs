using System;
using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster;

[Config(0)]
public class RedNameMonsterConfig : ConfigBase
{
	private static RedNameMonsterConfig? _Instance;

	public static RedNameMonsterConfig Instance => _Instance;

	public Nullable TryGetRedNameMonsterConfig(int id)
	{
		return ConfigRedNameMonsterById.GetConfig(id, true);
	}

	public Nullable TryGetRedNameBossConfig(int id)
	{
		return ConfigRedNameBossById.GetConfig(id, true);
	}

	public Nullable GetRedNameMonsterActivity(int id)
	{
		Nullable config = ConfigRedNameMonsterActivityByActivityId.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[GetRedNameMonsterActivity] : ConfigActivityActionById 数据无效！", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<RedNameMonsterActivity> GetAllMonsterActivityConfig()
	{
		IReadOnlyList<RedNameMonsterActivity> configList = ConfigRedNameMonsterActivityAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[GetAllMonsterActivityConfig] : ConfigRedNameMonsterActivityAll 数据无效！", default(ReadOnlySpan<(string, object)>));
			return Array.Empty<RedNameMonsterActivity>();
		}
		return configList;
	}

	public IReadOnlyList<RedNameMonster> GetAllMonsterConfig()
	{
		IReadOnlyList<RedNameMonster> configList = ConfigRedNameMonsterAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[GetAllMonsterConfig] : ConfigRedNameMonsterAll 数据无效！", default(ReadOnlySpan<(string, object)>));
			return Array.Empty<RedNameMonster>();
		}
		return configList;
	}

	public IReadOnlyList<int> GetAllMapMarkId()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (RedNameMonster item in GetAllMonsterConfig())
		{
			RedNameMonster current = item;
			if (current.MarkId != 0)
			{
				list.Add(current.MarkId);
			}
		}
		return list;
	}

	public Nullable GetRedNameMonsterConfig(int id)
	{
		Nullable result = TryGetRedNameMonsterConfig(id);
		if (!result.HasValue)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[GetRedNameMonsterConfig] : RedNameMonster 数据无效！", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return result;
	}

	public IReadOnlyList<RedNameBoss> GetAllBossConfig()
	{
		IReadOnlyList<RedNameBoss> configList = ConfigRedNameBossAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[GetAllBossConfig] : ConfigRedNameBossAll 数据无效！", default(ReadOnlySpan<(string, object)>));
			return Array.Empty<RedNameBoss>();
		}
		return configList;
	}

	public Nullable GetRedNameBossConfig(int id)
	{
		Nullable result = TryGetRedNameBossConfig(id);
		if (!result.HasValue)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[GetRedNameBossConfig] : RedNameBoss 数据无效！", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return result;
	}

	public Nullable GetMonsterConfigByPlayId(int playId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (RedNameMonster item in GetAllMonsterConfig())
		{
			RedNameMonster current = item;
			if (current.PlayId == playId)
			{
				return current;
			}
		}
		return null;
	}

	public Nullable GetBossConfigByPlayId(int playId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (RedNameBoss item in GetAllBossConfig())
		{
			RedNameBoss current = item;
			if (current.PlayId == playId)
			{
				return current;
			}
		}
		return null;
	}

	public Nullable GetBossConfigByInstanceId(int instanceId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (instanceId <= 0)
		{
			return null;
		}
		foreach (RedNameBoss item in GetAllBossConfig())
		{
			RedNameBoss current = item;
			if (current.InstanceId == instanceId)
			{
				return current;
			}
		}
		return null;
	}

	public bool IsRedNameLevelPlay(int levelPlayId)
	{
		if (levelPlayId <= 0)
		{
			return false;
		}
		if (!GetMonsterConfigByPlayId(levelPlayId).HasValue)
		{
			return GetBossConfigByPlayId(levelPlayId).HasValue;
		}
		return true;
	}

	public IReadOnlyList<RedNameArea> GetAllAreaConfig()
	{
		IReadOnlyList<RedNameArea> configList = ConfigRedNameAreaAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[GetAllAreaConfig] : ConfigRedNameAreaAll 数据无效！", default(ReadOnlySpan<(string, object)>));
			return Array.Empty<RedNameArea>();
		}
		return configList;
	}

	public Nullable GetRedNameAreaConfig(int id)
	{
		Nullable config = ConfigRedNameAreaById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[GetRedNameAreaConfig] : RedNameArea 数据无效！", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetMonsterConfigByMarkId(int markId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (RedNameMonster item in GetAllMonsterConfig())
		{
			RedNameMonster current = item;
			if (current.MarkId == markId)
			{
				return current;
			}
		}
		return null;
	}

	public static RedNameMonsterConfig GetOrCreateInstance()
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
		_Instance = new RedNameMonsterConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RedNameMonsterConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
