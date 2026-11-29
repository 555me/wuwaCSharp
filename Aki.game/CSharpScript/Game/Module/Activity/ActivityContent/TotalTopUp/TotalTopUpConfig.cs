using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

[Config(0)]
public class TotalTopUpConfig : ConfigBase
{
	private static TotalTopUpConfig? _Instance;

	public static TotalTopUpConfig Instance => _Instance;

	public Nullable GetRewardConfigById(int rewardId)
	{
		return ConfigTotalTopUpRewardById.GetConfig(rewardId, true);
	}

	public IReadOnlyList<TotalTopUpReward>? GetAllRewardConfigs()
	{
		return ConfigTotalTopUpRewardAll.GetConfigList(true);
	}

	public string? GetTotalUpScoreIcon(int activityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTotalTopUpViewConfigByActivityId.GetConfig(activityId, true);
		if (!config.HasValue)
		{
			return null;
		}
		TotalTopUpViewConfig value = config.Value;
		return value.ScoreIcon;
	}

	public Nullable GetRoleViewConfigByRoleIdOrItemId(int roleIdOrItemId)
	{
		return ConfigTotalTopUpRoleViewConfigByItemId.GetConfig(roleIdOrItemId, true);
	}

	public Nullable GetViewConfigByActivityId(int activityId)
	{
		return ConfigTotalTopUpViewConfigByActivityId.GetConfig(activityId, true);
	}

	public IReadOnlyList<TotalTopUpRotation>? GetRotationListByActivityId(int activityId)
	{
		return ConfigTotalTopUpRotationByActivityId.GetConfigList(activityId, true);
	}

	public static TotalTopUpConfig GetOrCreateInstance()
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
		_Instance = new TotalTopUpConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TotalTopUpConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
