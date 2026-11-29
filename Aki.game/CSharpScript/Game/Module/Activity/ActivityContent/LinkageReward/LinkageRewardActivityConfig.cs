using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward;

[Config(0)]
public class LinkageRewardActivityConfig : ConfigBase
{
	private static LinkageRewardActivityConfig? _Instance;

	public static LinkageRewardActivityConfig Instance => _Instance;

	public Nullable GetById(int id)
	{
		return ConfigLinkageRewardById.GetConfig(id, true);
	}

	public IReadOnlyList<LinkageReward>? GetListByActivityId(int activityId)
	{
		return ConfigLinkageRewardByActivityId.GetConfigList(activityId, true);
	}

	public static LinkageRewardActivityConfig GetOrCreateInstance()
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
		_Instance = new LinkageRewardActivityConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LinkageRewardActivityConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
