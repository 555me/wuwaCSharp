using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.ItemReward;

[Config(0)]
public class ItemRewardConfig : ConfigBase
{
	private static ItemRewardConfig? _Instance;

	public static ItemRewardConfig Instance => _Instance;

	public Nullable GetRewardViewFromSourceConfig(int sourceId)
	{
		return ConfigRewardViewFromSourceBySourceId.GetConfig(sourceId, true);
	}

	public Nullable GetCommonRewardViewDisplayConfig(int configId)
	{
		return ConfigCommonRewardViewDisplayById.GetConfig(configId, true);
	}

	public Nullable GetCompositeRewardViewDisplayConfig(int configId)
	{
		return ConfigCompositeRewardDisplayById.GetConfig(configId, true);
	}

	public Nullable GetExploreRewardDisplayConfig(int configId)
	{
		return ConfigExploreRewardDisplayById.GetConfig(configId, true);
	}

	public IReadOnlyList<RewardViewFromSource>? GetAllRewardViewFromSourceConfig()
	{
		return ConfigRewardViewFromSourceAll.GetConfigList(true);
	}

	public static ItemRewardConfig GetOrCreateInstance()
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
		_Instance = new ItemRewardConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemRewardConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
