using System.Collections.Generic;

public static class SceneTeamDefine
{
	public const int SCENE_TEAM_MAX_ROLE_NUM = 4;

	public const int SCENE_TEAM_MAX_MECH_NUM = 3;

	public const int SCENE_TEAM_MAX_NUM = 4;

	public const int SCENE_TEAM_MAX_ENTITY_NUM = 7;

	public const float DATA_LAYER_CHANGE_RADIUS = 20000f;

	public const float SPECIAL_CHANGE_DIS_LAND = 200f;

	public const float SPECIAL_CHANGE_DIS_AIR = 150f;

	public const float SPECIAL_CHANGE_ANGLE_LAND = 80f;

	public const float SPECIAL_CHANGE_ANGLE_AIR = 35f;

	public const float SPECIAL_CHANGE_HEIGHT_LAND = 0f;

	public const float SPECIAL_CHANGE_HEIGHT_AIR = -100f;

	public const string GO_BATTLE_MATERIAL = "GoBattleMaterial";

	public const string GO_BATTLE_EFFECT = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_ChangeRole_Play.DA_Fx_Group_ChangeRole_Play";

	public const string GO_DOWN_MATERIAL = "GoDownMaterial";

	public const int EFFECT_DELAY = 100;

	public const int EFFECT_DELAY_QUIT = 300;

	public const int CHECK_ROLE_INTERVAL = 30000;

	[StaticVariableRuleIgnore]
	public static readonly int[] beHitTagList = new int[5]
	{
		GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被弹反"],
		GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"],
		GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.轻击"],
		GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.重击"],
		GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.击飞"]
	};

	[StaticVariableRuleIgnore]
	public static IReadOnlySet<ETeamGroupType> needInheritTypeSet = new HashSet<ETeamGroupType>(new _003C_003Ez__ReadOnlyArray<ETeamGroupType>(new ETeamGroupType[3]
	{
		ETeamGroupType.VisionControl,
		ETeamGroupType.Plot,
		ETeamGroupType.Performance
	}));

	[StaticVariableRuleIgnore]
	public static readonly ETeamGroupType[] innerGroupType = new ETeamGroupType[2]
	{
		ETeamGroupType.VisionControl,
		ETeamGroupType.Plot
	};

	[StaticVariableRuleIgnore]
	public static readonly int[] needFixLocationTagList = new int[3]
	{
		GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"],
		GameplayTagDefine.EGameplayTagId["行为状态.动作状态.滑坡.普通滑坡"],
		GameplayTagDefine.EGameplayTagId["行为状态.动作状态.滑雪.正常滑雪"]
	};

	public const float AUTO_ROLE_OFFSET_DISTANCE = 150f;

	public const int CHANGING_ROLE_TIMEOUT = 2000;

	public const int SEAMLESS_UPDATE_TEAM_TIMEOUT = 30000;

	public const int AI_ROLE_RANGE_CHECK_INTERVAL = 500;

	public const string AI_ROLE_OUT_OF_RANGE_DISABLE_DISTANCE_KEY = "AiRoleOutOfRangeDisableDistance";

	public const string AI_ROLE_OUT_OF_RANGE_ENABLE_DISTANCE_KEY = "AiRoleOutOfRangeEnableDistance";

	public const float AI_ROLE_OUT_OF_RANGE_DISABLE_DISTANCE = 35f;

	public const float AI_ROLE_OUT_OF_RANGE_ENABLE_DISTANCE = 30f;

	public const float METER_TO_UE_UNIT = 100f;
}
