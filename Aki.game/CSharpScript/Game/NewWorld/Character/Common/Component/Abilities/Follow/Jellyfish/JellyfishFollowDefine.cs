using System.Collections.Generic;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;

public static class JellyfishFollowDefine
{
	public static readonly int MOVE_TAG_ID = GameplayTagDefine.EGameplayTagId["辅助机.水母.可移动标识"];

	public static readonly int FOLLOW_TAG_ID = GameplayTagDefine.EGameplayTagId["辅助机.水母.不可移动标识"];

	public static readonly int CUSTOM_INTERACT_TAG_ID = GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.探索技能交互.水母底座交互"];

	public static readonly int INTERACT_LOCKED_TAG_ID = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.辅助机交互.锁定"];

	public static readonly int INTERACT_UNLOCKED_TAG_ID = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.辅助机交互.解锁"];

	public static readonly int INTERACT_AVAILABLE_TAG_ID = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.辅助机交互.可交互"];

	public static readonly int INTERACT_THROWING_TAG_ID = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.辅助机交互.投掷交互中"];

	public static readonly FName LIGHT_SWITCH_PARAMETER = FNameUtil.GetDynamicFName("JellyFishSwitch").Value;

	public static readonly FName LIGHT_RADIUS_PARAMETER = FNameUtil.GetDynamicFName("LightRadius").Value;

	public static readonly FName LIGHT_LOCATION_PARAMETER = FNameUtil.GetDynamicFName("JellyFishLocation").Value;

	public const string LIGHT_MPC_NAME = "MPC_JellyFishParameter";

	public const float LIGHT_RADIUS = 500f;

	public const string BARRIER_RIPPLE_ACTOR_KEY = "JellyfishBarrierRipple";

	public const float BARRIER_RIPPLE_COOLDOWN_MS = 500f;

	public const double BARRIER_MAX_STEP_DISTANCE = 1000.0;

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<EJellyfishFollowShooterAbilityType, ELevelEntityAbilityType> AbilityMap = new Dictionary<EJellyfishFollowShooterAbilityType, ELevelEntityAbilityType> { [EJellyfishFollowShooterAbilityType.JellyfishLightEmitting] = ELevelEntityAbilityType.JellyfishLightEmitting };

	public static ELevelEntityAbilityType? GetJellyfishFollowShooterAbilityType(EJellyfishFollowShooterAbilityType abilityType)
	{
		if (!AbilityMap.TryGetValue(abilityType, out var value))
		{
			return null;
		}
		return value;
	}

	static JellyfishFollowDefine()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
	}
}
