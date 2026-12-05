using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;

[Config(0)]
public class MotorDecalLinkConfig : ConfigBase
{
	private static MotorDecalLinkConfig? _Instance;

	public static MotorDecalLinkConfig Instance => _Instance;

	public IReadOnlyList<MotorDecalIp> GetIpConfigListByActivityId(int activityId)
	{
		return ConfigMotorDecalIpByActivityId.GetConfigList(activityId, true) ?? new List<MotorDecalIp>();
	}

	public IReadOnlyList<MotorDecalQuest> GetTaskConfigListByIpId(int ipId)
	{
		return ConfigMotorDecalQuestByIp.GetConfigList(ipId, true) ?? new List<MotorDecalQuest>();
	}

	public Nullable GetTaskConfig(int taskId)
	{
		return ConfigMotorDecalQuestByTaskId.GetConfig(taskId, true);
	}

	public Nullable GetStickerPreviewConfig(int stickerId)
	{
		return ConfigMotorDecalPreviewByStickerId.GetConfig(stickerId, true);
	}

	public static MotorDecalLinkConfig GetOrCreateInstance()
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
		_Instance = new MotorDecalLinkConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorDecalLinkConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
