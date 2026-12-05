using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.FlagChallenge;

[Config(0)]
public class FlagChallengeConfig : ConfigBase
{
	private static FlagChallengeConfig? _Instance;

	public static FlagChallengeConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public Nullable GetActivityConfig(int id)
	{
		Nullable config = ConfigFlagChallengeActivityByActivityId.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "活动配置为空", new ReadOnlySpan<(string, object)>(("ActivityId", (object)id)));
		}
		return config;
	}

	public Nullable GetTaskConfig(int id)
	{
		Nullable config = ConfigFlagChallengeTaskById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "任务配置为空", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetLevelConfig(int id)
	{
		Nullable config = ConfigFlagChallengeLevelById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "关卡配置为空", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetStrongholdConfig(int id)
	{
		Nullable config = ConfigFlagStrongholdById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "据点配置为空", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetRoleBuffConfig(int id)
	{
		Nullable config = ConfigFlagChallengeRoleBuffById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "角色Buff配置为空", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<FlagChallengeRoleBuff>? GetRoleBuffConfigListByActivityId(int activityId)
	{
		IReadOnlyList<FlagChallengeRoleBuff> configList = ConfigFlagChallengeRoleBuffByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "活动角色Buff配置为空", new ReadOnlySpan<(string, object)>(("ActivityId", (object)activityId)));
		}
		return configList;
	}

	public Nullable GetRoleLevelConfig(int id)
	{
		Nullable config = ConfigFlagChallengeRoleLevelById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "角色等级配置为空", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetRoleLevelConfigByActivityIdAndLevel(int activityId, int level)
	{
		Nullable config = ConfigFlagChallengeRoleLevelByActivityIdAndLevel.GetConfig(activityId, level, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ActivityId", activityId);
			buffer[1] = ("Level", level);
			instance.Error((ELogModule)330, (ELogAuthor)98, "角色等级配置为空", (ReadOnlySpan<(string, object)>)buffer);
		}
		return config;
	}

	public IReadOnlyList<FlagChallengeRoleLevel>? GetRoleLevelConfigListByActivityId(int activityId)
	{
		IReadOnlyList<FlagChallengeRoleLevel> configList = ConfigFlagChallengeRoleLevelByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "角色等级配置为空", new ReadOnlySpan<(string, object)>(("ActivityId", (object)activityId)));
		}
		return configList;
	}

	public IReadOnlyList<FlagChallengeLevelDiffShow>? GetLevelDiffShowConfigList()
	{
		IReadOnlyList<FlagChallengeLevelDiffShow> configList = ConfigFlagChallengeLevelDiffShowAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "插旗等级差表现配置为空", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public Nullable GetAreaConfig(int id)
	{
		Nullable config = ConfigFlagChallengeAreaById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "插旗区域配置为空", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<FlagChallengeArea>? GetAreaConfigList()
	{
		IReadOnlyList<FlagChallengeArea> configList = ConfigFlagChallengeAreaAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "插旗区域配置为空", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public IReadOnlyList<FlagChallengeArea>? GetAreaConfigListByLevelId(int levelId)
	{
		IReadOnlyList<FlagChallengeArea> configList = ConfigFlagChallengeAreaByLevelId.GetConfigList(levelId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "插旗区域配置为空", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public Nullable GetMonsterLevelConfigById(int id)
	{
		Nullable config = ConfigFlagChallengeMonLevelById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "插旗局内怪物等级配置为空", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<FlagChallengeRoleGrowth>? GetRoleGrowthConfigListByActivityId(int activityId)
	{
		IReadOnlyList<FlagChallengeRoleGrowth> configList = ConfigFlagChallengeRoleGrowthByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "插旗局内角色成长配置为空", new ReadOnlySpan<(string, object)>(("ActivityId", (object)activityId)));
		}
		return configList;
	}

	public int GetRewardHelpId()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("FlagChallengeRewardHelpId");
		if (!intConfig.HasValue)
		{
			return 0;
		}
		return intConfig.Value;
	}

	public int GetFormationHelpId()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("FlagChallengeFormationHelpId");
		if (!intConfig.HasValue)
		{
			return 0;
		}
		return intConfig.Value;
	}

	public int GetBuffHelpId()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("FlagChallengeBuffHelpId");
		if (!intConfig.HasValue)
		{
			return 0;
		}
		return intConfig.Value;
	}

	public int GetRoleLevelHelpId()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("FlagChallengeRoleLevelHelpId");
		if (!intConfig.HasValue)
		{
			return 0;
		}
		return intConfig.Value;
	}

	public int GetMainViewHelpId()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("FlagChallengeMainViewHelpId");
		if (!intConfig.HasValue)
		{
			return 0;
		}
		return intConfig.Value;
	}

	public int GetAreaDetailViewHelpId()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("FlagChallengeAreaDetailViewHelpId");
		if (!intConfig.HasValue)
		{
			return 0;
		}
		return intConfig.Value;
	}

	public IReadOnlyList<int> GetAllAttrAddIdList()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("FlagChallengeRoleAttrAddIdList");
		if (intArrayConfig == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "属性加成id列表为空 - FlagChallengeRoleAttrAddIdList", default(ReadOnlySpan<(string, object)>));
			return new List<int>();
		}
		return intArrayConfig;
	}

	public int GetTempExpItemInterval()
	{
		return ConfigCommonParamById.GetIntConfig("FlagChallengeTempExpUnitInterval") ?? 20;
	}

	public int GetTempExpCrossLevel()
	{
		return ConfigCommonParamById.GetIntConfig("FlagChallengeTempExpCrossLevel") ?? 3;
	}

	public string GetMainViewLevelButtonIcon()
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("FlagChallengeLevelButtonIcon");
		if (stringConfig == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "主界面关卡按钮图标路径配置为空 - FlagChallengeLevelButtonIcon", default(ReadOnlySpan<(string, object)>));
			return "";
		}
		return stringConfig;
	}

	public string GetMainViewBuffButtonIcon()
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("FlagChallengeBuffButtonIcon");
		if (stringConfig == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "主界面增益按钮图标路径配置为空 - FlagChallengeBuffButtonIcon", default(ReadOnlySpan<(string, object)>));
			return "";
		}
		return stringConfig;
	}

	public string GetMainViewPauseButtonIcon()
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("FlagChallengePauseButtonIcon");
		if (stringConfig == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "主界面暂停按钮图标路径配置为空 - FlagChallengePauseButtonIcon", default(ReadOnlySpan<(string, object)>));
			return "";
		}
		return stringConfig;
	}

	public string GetMainViewVideoPath()
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("FlagChallengeMainViewVideoPath");
		if (stringConfig == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "主界面视频路径配置为空 - FlagChallengeMainViewVideoPath", default(ReadOnlySpan<(string, object)>));
			return "";
		}
		return stringConfig;
	}

	public string GetViewVideoPathByStyle(EFlagChallengeUiStyleType style)
	{
		if (!FlagChallengeDefine.Instance.flagChallengeStyleVideoPath.TryGetValue(style, out string value) || value == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "界面视频路径配置为空", new ReadOnlySpan<(string, object)>(("style", (object)style)));
			return "";
		}
		return value;
	}

	public int GetBuffShowTime()
	{
		return ConfigCommonParamById.GetIntConfig("FlagChallengeBuffShowTime") ?? 1;
	}

	public static FlagChallengeConfig GetOrCreateInstance()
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
		_Instance = new FlagChallengeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FlagChallengeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
