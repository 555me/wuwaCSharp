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
}
