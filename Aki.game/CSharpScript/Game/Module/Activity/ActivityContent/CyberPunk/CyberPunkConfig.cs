using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

[Config(0)]
public class CyberPunkConfig : ConfigBase
{
	private static CyberPunkConfig? _Instance;

	public static CyberPunkConfig Instance => _Instance;

	public Nullable GetEdgeRunnerUnlockConfigById(int id)
	{
		return ConfigEdgeRunnerUnlockById.GetConfig(id, true);
	}

	public IReadOnlyList<EdgeRunnerUnlock> GetAllEdgeRunnerUnlockConfigList()
	{
		return ConfigEdgeRunnerUnlockAll.GetConfigList(true) ?? new EdgeRunnerUnlock[0];
	}

	public Nullable GetEdgeRunnerConfigById(int id)
	{
		return ConfigEdgeRunnerById.GetConfig(id, true);
	}

	public Nullable GetEdgeRunnerTrialConfigById(int id)
	{
		return ConfigEdgeRunnerTrialById.GetConfig(id, true);
	}

	public IReadOnlyList<EdgeRunnerTrial> GetEdgeRunnerTrialConfigListByActivityId(int activityId)
	{
		return ConfigEdgeRunnerTrialByActivityId.GetConfigList(activityId, true) ?? new EdgeRunnerTrial[0];
	}

	public Nullable GetEdgeRunnerScoreRewardConfigById(int id)
	{
		return ConfigEdgeRunnerScoreRewardById.GetConfig(id, true);
	}

	public Nullable GetEdgeRunnerRewardConfigById(int id)
	{
		return ConfigEdgeRunnerRewardById.GetConfig(id, true);
	}

	public IReadOnlyList<EdgeRunnerReward> GetAllEdgeRunnerRewardConfigList()
	{
		return ConfigEdgeRunnerRewardAll.GetConfigList(true) ?? new EdgeRunnerReward[0];
	}

	public Nullable GetEdgeRunnerLordGymConfigById(int id)
	{
		return ConfigEdgeRunnerLordGymById.GetConfig(id, true);
	}

	public IReadOnlyList<EdgeRunnerLordGym> GetEdgeRunnerLordGymConfigListByActivityId(int activityId)
	{
		return ConfigEdgeRunnerLordGymByActivityId.GetConfigList(activityId, true) ?? new EdgeRunnerLordGym[0];
	}

	public Nullable GetStageConfig(int stageId)
	{
		Nullable config = ConfigEdgeRunnerLordGymById.GetConfig(stageId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)100, "[AdamSmasherConfig] 找不到关卡配置", new ReadOnlySpan<(string, object)>(("stageId", (object)stageId)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<EdgeRunnerLordGym>? GetStageConfigList(int activityId)
	{
		return ConfigEdgeRunnerLordGymByActivityId.GetConfigList(activityId, true);
	}

	public int GetFirstRewardPreview(int stageId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable stageConfig = GetStageConfig(stageId);
		if (!stageConfig.HasValue)
		{
			return 0;
		}
		EdgeRunnerLordGym valueOrDefault = stageConfig.GetValueOrDefault();
		return valueOrDefault.RewardId;
	}

	public IReadOnlyList<EdgeRunnerTrial>? GetTrialRoleListByTrialActivityId(int activityId)
	{
		return ConfigEdgeRunnerTrialByActivityId.GetConfigList(activityId, true);
	}

	public IReadOnlyList<EdgeRunnerTrial>? GetTrialRoleListByCyberPunkActivityId(int activityId)
	{
		return ConfigEdgeRunnerTrialByCyberPunkActivityId.GetConfigList(activityId, true);
	}

	public static CyberPunkConfig GetOrCreateInstance()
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
		_Instance = new CyberPunkConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CyberPunkConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
