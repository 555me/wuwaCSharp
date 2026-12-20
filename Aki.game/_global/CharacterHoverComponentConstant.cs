using System.Collections.Generic;
using UnrealEngine;

[StaticVariableRuleIgnore]
internal static class CharacterHoverComponentConstant
{
	[StaticVariableRuleIgnore]
	public static readonly HashSet<EMovementMode> ALLOWED_MOVEMENT_MODES = new HashSet<EMovementMode>
	{
		(EMovementMode)3,
		(EMovementMode)5
	};

	[StaticVariableRuleIgnore]
	public static readonly HashSet<int> ALLOWED_CUSTOM_MOVEMENT_MODES = new HashSet<int> { 6, 10, 11, 16, 17 };

	[StaticVariableRuleIgnore]
	public static readonly int NEAR_GROUND_TAG_ID = GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.近地"];

	[StaticVariableRuleIgnore]
	public static readonly int LOW_ALTITUDE_TAG_ID = GameplayTagDefine.EGameplayTagId["角色.机甲通用.运动模式.悬浮模式.低空"];

	[StaticVariableRuleIgnore]
	public static readonly int ENERGY_DEPLETED_TAG_ID = GameplayTagDefine.EGameplayTagId["角色.机甲通用.能量管理.能量耗尽"];

	[StaticVariableRuleIgnore]
	public static readonly int FORBID_EXIT_MECHA_TAG_ID = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁止下机甲"];

	[StaticVariableRuleIgnore]
	public static readonly int HIT_STUN_TIME_TAG_ID = GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"];
}
