using System;
using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync;

[Config(0)]
public class MechaSyncConfig : ConfigBase
{
	private static MechaSyncConfig? _Instance;

	public static MechaSyncConfig Instance => _Instance;

	public Nullable GetMechaSyncActivity(int id)
	{
		Nullable config = ConfigMechaSynActivityByActivityId.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)359, (ELogAuthor)107, "[GetMechaSyncActivity] : ConfigMechaSynActivityByActivityId 数据无效！", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetMechaSyncTask(int id)
	{
		Nullable config = ConfigMechaSyncTaskById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)359, (ELogAuthor)107, "[GetMechaSyncTask] : ConfigMechaSyncTaskById 数据无效！", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<MechaSyncTask> GetAllMechaSyncTasks()
	{
		IReadOnlyList<MechaSyncTask> configList = ConfigMechaSyncTaskAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)359, (ELogAuthor)107, "[GetAllMechaSyncTasks] : ConfigMechaSyncTaskAll 数据无效！", default(ReadOnlySpan<(string, object)>));
			return Array.Empty<MechaSyncTask>();
		}
		return configList;
	}

	public Nullable GetMechaSyncLevels(int id)
	{
		Nullable config = ConfigMechaSyncLevelsById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)359, (ELogAuthor)107, "[GetMechaSyncLevels] : ConfigMechaSyncLevelsById 数据无效！", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetMechaSyncLevelsByInstId(int InstId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (MechaSyncLevels allMechaSyncLevel in GetAllMechaSyncLevels())
		{
			MechaSyncLevels current = allMechaSyncLevel;
			if (current.InstId == InstId)
			{
				return current;
			}
		}
		return null;
	}

	public IReadOnlyCollection<MechaSyncLevels> GetAllMechaSyncLevels()
	{
		IReadOnlyList<MechaSyncLevels> configList = ConfigMechaSyncLevelsAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)359, (ELogAuthor)107, "[GetAllMechaSyncLevels] : ConfigMechaSyncLevelsAll 数据无效！", default(ReadOnlySpan<(string, object)>));
			return Array.Empty<MechaSyncLevels>();
		}
		return configList;
	}

	public Nullable GetMechaSyncRateByLinkIdAndLevel(int linkId, int level)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MechaSyncRate> configList = ConfigMechaSyncRateAll.GetConfigList(true);
		if (configList == null)
		{
			return null;
		}
		foreach (MechaSyncRate item in configList)
		{
			MechaSyncRate current = item;
			if (current.LinkId == linkId && current.SyncLevel == level)
			{
				return current;
			}
		}
		return null;
	}

	public Nullable GetMechaSyncRateByLinkId(int linkId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MechaSyncRate> configList = ConfigMechaSyncRateAll.GetConfigList(true);
		if (configList == null)
		{
			return null;
		}
		foreach (MechaSyncRate item in configList)
		{
			MechaSyncRate current = item;
			if (current.LinkId == linkId)
			{
				return current;
			}
		}
		return null;
	}

	public static MechaSyncConfig GetOrCreateInstance()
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
		_Instance = new MechaSyncConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MechaSyncConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
