using System;
using System.Collections.Generic;
using Aki.Config;

public class LoadingConfig : ConfigBase
{
	public int LoadingConfigRequestTimeoutMs = 3000;

	private static LoadingConfig? _Instance;

	public static LoadingConfig Instance => _Instance;

	public IReadOnlyList<LoadingTipsText>? GetLoadingTipsTextList(int levelAreaId)
	{
		return ConfigLoadingTipsTextByLevelAreaId.GetConfigList(levelAreaId, true);
	}

	public Nullable GetBroadcastImageConfig(int id)
	{
		return ConfigBroadcastImageById.GetConfig(id, true);
	}

	public IReadOnlyList<LoadingLevelArea>? GetLevelArea()
	{
		return ConfigLoadingLevelAreaAll.GetConfigList(true);
	}

	public Nullable GetLevelAreaById(int id)
	{
		return ConfigLoadingLevelAreaById.GetConfig(id, true);
	}

	public int GetLoadingTipsTime()
	{
		return ConfigCommonParamById.GetIntConfig("loadingtips_time") ?? 1;
	}

	public static LoadingConfig GetOrCreateInstance()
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
		_Instance = new LoadingConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LoadingConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
