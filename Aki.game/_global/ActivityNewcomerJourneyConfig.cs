using System;
using Aki.Config;

[Config(0)]
public class ActivityNewcomerJourneyConfig : ConfigBase
{
	private static ActivityNewcomerJourneyConfig? _Instance;

	public static ActivityNewcomerJourneyConfig Instance => _Instance;

	public Nullable GetChapterById(int chapterId)
	{
		return ConfigAdventureTaskChapterV2ById.GetConfig(chapterId, true);
	}

	public Nullable GetRoleById(int id)
	{
		return ConfigAdventureRoleById.GetConfig(id, true);
	}

	public Nullable GetTaskById(int taskId)
	{
		return ConfigAdventureTaskV2ById.GetConfig(taskId, true);
	}

	public static ActivityNewcomerJourneyConfig GetOrCreateInstance()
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
		_Instance = new ActivityNewcomerJourneyConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityNewcomerJourneyConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
