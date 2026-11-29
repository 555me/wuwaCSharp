using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;

[Config(0)]
public class NewbieMainConfig : ConfigBase
{
	private static NewbieMainConfig? _Instance;

	public static NewbieMainConfig Instance => _Instance;

	public IReadOnlyList<NewbieMainActTab>? GetTabListByActivityId(int activityId)
	{
		return ConfigNewbieMainActTabByActivityId.GetConfigList(activityId, true);
	}

	public Nullable GetTabById(int tabId)
	{
		return ConfigNewbieMainActTabById.GetConfig(tabId, true);
	}

	public Nullable GetTabTaskById(int taskId)
	{
		return ConfigNewbieMainActTaskById.GetConfig(taskId, true);
	}

	public IReadOnlyList<NewbieMainActTask>? GetTabTaskListByTabId(int tabId)
	{
		return ConfigNewbieMainActTaskByTabId.GetConfigList(tabId, true);
	}

	public IReadOnlyList<NewbieMainActReward>? GetRewardListByActivityId(int activityId)
	{
		return ConfigNewbieMainActRewardByActivityId.GetConfigList(activityId, true);
	}

	public Nullable GetRewardById(int rewardId)
	{
		return ConfigNewbieMainActRewardById.GetConfig(rewardId, true);
	}

	public static NewbieMainConfig GetOrCreateInstance()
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
		_Instance = new NewbieMainConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static NewbieMainConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
