using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public static class IComponentDefine
{
	public static readonly IReadOnlyDictionary<string, string> entityCategoryConfig = new Dictionary<string, string>
	{
		["MonsterMatchType"] = "怪物类型",
		["ControlMatchType"] = "控物类型",
		["ItemFoundation"] = "底座类型",
		["DestructibleType"] = "可破坏物"
	};

	public static readonly IReadOnlyDictionary<string, string> runtimePlatformCnMap = new Dictionary<string, string>
	{
		["[ERuntimePlatformType.PC]"] = "PC",
		["[ERuntimePlatformType.Mobile]"] = "移动端"
	};

	public static readonly IReadOnlyDictionary<EStateRepPerfType, string> StateRepPerfType2TagLastPart = new Dictionary<EStateRepPerfType, string>
	{
		[EStateRepPerfType.MontagePath] = "替换蒙太奇",
		[EStateRepPerfType.SkillId] = "替换技能",
		[EStateRepPerfType.Effects] = "替换特效"
	};

	public static readonly IReadOnlyDictionary<EAoiLayer, bool> AoiLayersValidInGroup = new Dictionary<EAoiLayer, bool>
	{
		[EAoiLayer.Default] = true,
		[EAoiLayer.Layer3] = true,
		[EAoiLayer.Layer2] = true,
		[EAoiLayer.Layer5] = true,
		[EAoiLayer.Layer6] = true,
		[EAoiLayer.Large] = false,
		[EAoiLayer.Layer4] = true,
		[EAoiLayer.Layer7] = false
	};

	public static readonly IReadOnlyDictionary<EAoiLayer, int> AoiXyLayerValues = new Dictionary<EAoiLayer, int>
	{
		[EAoiLayer.Default] = 6000,
		[EAoiLayer.Layer3] = 24000,
		[EAoiLayer.Large] = 99000,
		[EAoiLayer.Layer2] = 11000,
		[EAoiLayer.Layer4] = 3000,
		[EAoiLayer.Layer5] = 9000,
		[EAoiLayer.Layer6] = 14000,
		[EAoiLayer.Layer7] = 49000
	};

	public static readonly IReadOnlyDictionary<AoiZRadius, int> AoizLayerValues = new Dictionary<AoiZRadius, int>
	{
		[AoiZRadius.Default] = -1,
		[AoiZRadius.Layer1] = 24000,
		[AoiZRadius.Layer2] = 6000,
		[AoiZRadius.Layer3] = 3000,
		[AoiZRadius.Layer4] = 50000
	};

	public static readonly IReadOnlyDictionary<ERewardType, string> RewardTypeCnMap = new Dictionary<ERewardType, string>
	{
		[ERewardType.Nearby] = "附近掉落",
		[ERewardType.Owner] = "房主掉落",
		[ERewardType.Collect] = "采集物掉落",
		[ERewardType.HostInteract] = "实体行为发放"
	};

	public static readonly IReadOnlyDictionary<EPatrolMoveState, string> PatrolMoveStateNameByValue = new Dictionary<EPatrolMoveState, string>
	{
		[EPatrolMoveState.Walk] = "走",
		[EPatrolMoveState.Run] = "跑",
		[EPatrolMoveState.Sprint] = "冲刺"
	};

	public static readonly IReadOnlyDictionary<EDollGrabShowcaseBelongType, string> DollGrabShowcaseBelongTypeCnMapper = new Dictionary<EDollGrabShowcaseBelongType, string> { [EDollGrabShowcaseBelongType.LandOfXuanfang] = "玄方地界展示柜" };
}
