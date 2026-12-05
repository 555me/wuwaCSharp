using System;
using Aki.Config;

[Config(0)]
public class LifePointDrawConfig : ConfigBase
{
	private static LifePointDrawConfig? _Instance;

	public static LifePointDrawConfig Instance => _Instance;

	public Nullable GetLifePointEntranceById(int id)
	{
		return ConfigLifePointEntranceById.GetConfig(id, true);
	}

	public Nullable GetLifePointGroupByGroupId(int groupId)
	{
		return ConfigLifePointGroupByGroupId.GetConfig(groupId, true);
	}

	public Nullable GetLifePointChallengeById(int id)
	{
		return ConfigLifePointChallengeById.GetConfig(id, true);
	}

	public Nullable GetLifePointDrawActivityById(int id)
	{
		return ConfigLifePointActivityByActivityId.GetConfig(id, true);
	}

	public static LifePointDrawConfig GetOrCreateInstance()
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
		_Instance = new LifePointDrawConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LifePointDrawConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
