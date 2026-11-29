using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.RecallQuest;

public class RecallQuestConfig : ConfigBase
{
	private static RecallQuestConfig? _Instance;

	public static RecallQuestConfig Instance => _Instance;

	public Nullable GetRecallQuestConfig(int id)
	{
		return ConfigRecallConfigByRecallId.GetConfig(id, true);
	}

	public Nullable GetRecallFunctionConfig(int id)
	{
		return ConfigRecallFunctionById.GetConfig(id, true);
	}

	public List<int> GetRecallEntityIds(int recallId, int instanceId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		foreach (RecallEntity config in ConfigRecallEntityAll.GetConfigList(false))
		{
			RecallEntity current = config;
			if (current.InstanceId == instanceId)
			{
				return new List<int>(current.GetEntityIdsArray());
			}
		}
		return new List<int>();
	}

	public static RecallQuestConfig GetOrCreateInstance()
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
		_Instance = new RecallQuestConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RecallQuestConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
