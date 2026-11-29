using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

[Config(0)]
public class MotorParkourConfig : ConfigBase
{
	private static MotorParkourConfig? _Instance;

	public static MotorParkourConfig Instance => _Instance;

	public IReadOnlyList<MotorParkour> GetMotorParkourLevelByActivityId(int activityId)
	{
		return ConfigMotorParkourByActivityId.GetConfigList(activityId, true) ?? Array.Empty<MotorParkour>();
	}

	public Nullable GetMotorParkourLevelById(int id)
	{
		return ConfigMotorParkourById.GetConfig(id, true);
	}

	public Nullable GetMotorParkourLevelByInstId(int instId)
	{
		return ConfigMotorParkourByInstId.GetConfig(instId, true);
	}

	public Nullable GetMotorParkourTaskById(int id)
	{
		return ConfigMotorParkourRewardById.GetConfig(id, true);
	}

	public Nullable GetMotorParkourRecordById(int id)
	{
		Nullable config = ConfigMotorParkourRecordById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)316, (ELogAuthor)72, "摩托跑酷记录配置不存在", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetMotorParkourNpcById(int id)
	{
		Nullable config = ConfigMotorParkourNPCById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)316, (ELogAuthor)72, "摩托跑酷npc配置不存在", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetMotorParkourRankById(int id)
	{
		Nullable config = ConfigMotorParkourRankById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)316, (ELogAuthor)72, "摩托跑酷排名配置不存在", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public static MotorParkourConfig GetOrCreateInstance()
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
		_Instance = new MotorParkourConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorParkourConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
