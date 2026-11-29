using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;

[Config(0)]
public class ActivityMotorLinkageConfig : ConfigBase
{
	private static ActivityMotorLinkageConfig? _Instance;

	public static ActivityMotorLinkageConfig Instance => _Instance;

	public MotorLinkageIp GetIpConfig(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigMotorLinkageIpById.GetConfig(id, true).Value;
	}

	public IReadOnlyList<MotorLinkageIp>? GetIpConfigAll()
	{
		return ConfigMotorLinkageIpAll.GetConfigList(true);
	}

	public MotorLinkageQuest GetQuestConfig(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigMotorLinkageQuestByQuestId.GetConfig(id, true).Value;
	}

	public IReadOnlyList<MotorLinkageQuest>? GetQuestConfigListByIpId(int ipId)
	{
		return ConfigMotorLinkageQuestByIp.GetConfigList(ipId, true);
	}

	public IReadOnlyList<MotorLinkageQuest>? GetQuestConfigAll()
	{
		return ConfigMotorLinkageQuestAll.GetConfigList(true);
	}

	public static ActivityMotorLinkageConfig GetOrCreateInstance()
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
		_Instance = new ActivityMotorLinkageConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMotorLinkageConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
