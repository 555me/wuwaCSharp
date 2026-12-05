using System;
using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

[Config(0)]
public class ActivityEncircleConfig : ConfigBase
{
	private static ActivityEncircleConfig? _Instance;

	public static ActivityEncircleConfig Instance => _Instance;

	public IReadOnlyList<EncircleMap>? GetEncircleMap(int mapId)
	{
		return ConfigEncircleMapByMapId.GetConfigList(mapId, true);
	}

	public IReadOnlyList<EncircleChallengeGroup>? GetEncircleGroups(int activityId)
	{
		return ConfigEncircleChallengeGroupByActivityId.GetConfigList(activityId, true);
	}

	public Nullable GetEncircleGroup(int groupId)
	{
		return ConfigEncircleChallengeGroupById.GetConfig(groupId, true);
	}

	public int[]? GetEncircleChallenges(int activityId, int levelId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<EncircleChallengeGroup> encircleGroups = GetEncircleGroups(activityId);
		if (encircleGroups != null && encircleGroups.Count > 0)
		{
			EncircleChallengeGroup val = encircleGroups[levelId - 1];
			return val.Challenges();
		}
		return null;
	}

	public Nullable GetEncircleChallengeConfig(int challengeId)
	{
		return ConfigEncircleChallengeById.GetConfig(challengeId, true);
	}

	public Nullable GetMapItemType(int typeId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigEncircleMapItemById.GetConfig(typeId, true);
		if (!config.HasValue)
		{
			return null;
		}
		EncircleMapItem valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.Type;
	}

	public string? GetMapItemMemo(int typeId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigEncircleMapItemById.GetConfig(typeId, true);
		if (!config.HasValue)
		{
			return null;
		}
		EncircleMapItem valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.Memo;
	}

	public string? GetMapItemResource(int typeId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigEncircleMapItemById.GetConfig(typeId, true);
		if (!config.HasValue)
		{
			return null;
		}
		EncircleMapItem valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.ResourcePath;
	}

	public static ActivityEncircleConfig GetOrCreateInstance()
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
		_Instance = new ActivityEncircleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityEncircleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
