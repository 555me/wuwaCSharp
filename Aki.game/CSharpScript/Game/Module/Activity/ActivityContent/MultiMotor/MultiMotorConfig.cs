using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

[Config(0)]
public class MultiMotorConfig : ConfigBase
{
	private const int DefaultExitHandleTime = 300;

	private static MultiMotorConfig? _Instance;

	public static MultiMotorConfig Instance => _Instance;

	public IReadOnlyList<OnlineMotorLevel>? GetAllMotorMultiParkourLevel()
	{
		return ConfigOnlineMotorLevelAll.GetConfigList(true);
	}

	public Nullable GetMotorMultiParkourLevelById(int levelId)
	{
		return ConfigOnlineMotorLevelById.GetConfig(levelId, true);
	}

	public Nullable GetMotorMultiParkourLevelByInstId(int instId)
	{
		return ConfigOnlineMotorLevelByInstId.GetConfig(instId, true);
	}

	public Nullable GetMotorLevelTaskByTaskId(int taskId)
	{
		return ConfigOnlineMotorLevelTaskById.GetConfig(taskId, true);
	}

	public Nullable GetMotorGlobalTaskByTaskId(int taskId)
	{
		return ConfigOnlineMotorGlobalTaskById.GetConfig(taskId, true);
	}

	public Nullable GetMotorBroadcastById(int id)
	{
		return ConfigOnlineMotorBroadcastById.GetConfig(id, true);
	}

	public IReadOnlyList<OnlineMotorBroadcast>? GetMotorBroadcastByGroup(int group)
	{
		return ConfigOnlineMotorBroadcastByBroadcastGroup.GetConfigList(group, true);
	}

	public Nullable GetMotorBuffById(int id)
	{
		return ConfigMotorOnlineBuffById.GetConfig(id, true);
	}

	public Nullable GetMotorOnlineRoleSkinBySkinId(int skinId)
	{
		return ConfigMotorOnlineRoleSkinByRoleSkinId.GetConfig(skinId, true);
	}

	public int GetHostExitProtectTime()
	{
		return ConfigCommonParamById.GetIntConfig("MultiMotorHostExitProtectTime") ?? 300;
	}

	public static MultiMotorConfig GetOrCreateInstance()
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
		_Instance = new MultiMotorConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MultiMotorConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
