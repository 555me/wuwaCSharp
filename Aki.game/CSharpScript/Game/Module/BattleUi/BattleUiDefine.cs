using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Enum;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiDefine
{
	public const bool USE_RENDERABLE = true;

	public const float DAMAGE_LEFT_RATIO = 0.25f;

	public const float DAMAGE_MIDDLE_RATIO = 0.75f;

	public const float DAMAGE_RIGHT_RATIO = 1f;

	public const int DAMAGE_ANIMATION_MAX_LENGTH = 240;

	public const int CURE_DAMAGE_TEXT = 8;

	public const int IMMUNITY_DAMAGE_TEXT_ID = 9;

	public const int ATK_DAMAGE_TEXT = 10;

	public const int SHEILD_COVER_TEXT = 12;

	public const string IMMUNITY_DAMAGE_TEXT = "Immune";

	public const int SKILL_COOLDOWN_INTERVAL = 100;

	public const int SKILL_COOLDOWN_DELAY = 100;

	public const float SKILL_COOLDOWN_LOOP_INTERVAL = 0.1f;

	public const int SECOND_TO_MILLISECOND = 1000;

	public const int HEAD_STATE_RANGE = 1000000;

	public const int CHANGE_COOLDOWN_INTERVAL = 100;

	public const int CHANGE_COOLDOWN_DELAY = 100;

	public const float CHANGE_COOLDOWN_LOOP_INTERVAL = 0.1f;

	public const int BE_HIT_DELAY = 5000;

	public const int DAMAGE_VIEW_OFFSET_MAX_DISTANCE = 640000;

	public const float DAMAGE_VIEW_OFFSET_MIN_RATIO = 0.2f;

	public const int REFRESH_POSITION_INTERVAL = 1000;

	public const int CLAMP_RANGE = 130;

	public const int INPUT_SKILL_ACTION_NUM = 6;

	public const int SPECIAL_ENERGY_BAR_WIDTH = 440;

	public const float AREAL_BOX_WIETH_A = 35.2f;

	public const float AREAL_BOX_WIETH_B = 123.2f;

	public const float AREAL_BOX_WIETH_C = 250f;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<EElementPowerType, int> elementTypeToElementTag = new Dictionary<EElementPowerType, int>
	{
		[EElementPowerType.ElementPower1] = GameplayTagDefine.EGameplayTagId["GameplayCue.Common.元素.冰"],
		[EElementPowerType.ElementPower2] = GameplayTagDefine.EGameplayTagId["GameplayCue.Common.元素.火"],
		[EElementPowerType.ElementPower3] = GameplayTagDefine.EGameplayTagId["GameplayCue.Common.元素.雷"],
		[EElementPowerType.ElementPower4] = GameplayTagDefine.EGameplayTagId["GameplayCue.Common.元素.风"],
		[EElementPowerType.ElementPower5] = GameplayTagDefine.EGameplayTagId["GameplayCue.Common.元素.光"],
		[EElementPowerType.ElementPower6] = GameplayTagDefine.EGameplayTagId["GameplayCue.Common.元素.暗"]
	};

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<int, EElementPowerType> elementTagToElementType = new Dictionary<int, EElementPowerType>
	{
		[GameplayTagDefine.EGameplayTagId["GameplayCue.Common.元素.冰"]] = EElementPowerType.ElementPower1,
		[GameplayTagDefine.EGameplayTagId["GameplayCue.Common.元素.火"]] = EElementPowerType.ElementPower2,
		[GameplayTagDefine.EGameplayTagId["GameplayCue.Common.元素.雷"]] = EElementPowerType.ElementPower3,
		[GameplayTagDefine.EGameplayTagId["GameplayCue.Common.元素.风"]] = EElementPowerType.ElementPower4,
		[GameplayTagDefine.EGameplayTagId["GameplayCue.Common.元素.光"]] = EElementPowerType.ElementPower5,
		[GameplayTagDefine.EGameplayTagId["GameplayCue.Common.元素.暗"]] = EElementPowerType.ElementPower6
	};

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<EInputAction, int> hideInputTagMap = new Dictionary<EInputAction, int>
	{
		[EInputAction.攻击] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏普攻按键"],
		[EInputAction.技能1] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏技能按键"],
		[EInputAction.幻象1] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏探索幻象按键"],
		[EInputAction.幻象2] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏攻击幻象按键"],
		[EInputAction.闪避] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏冲刺按键"],
		[EInputAction.跳跃] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏跳跃按键"],
		[EInputAction.大招] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏大招按键"]
	};

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<EBossStateViewType, string> bossStateViewResourceIdMap = new Dictionary<EBossStateViewType, string>
	{
		[EBossStateViewType.Common] = "UiItem_BossState_Prefab",
		[EBossStateViewType.DoubleBar] = "UiItem_BossStateDouble_Prefab",
		[EBossStateViewType.MultiLayer] = "UiItem_BossStateMultiLayer_Prefab"
	};

	public const int DELAY_REFRESH_ELEMENT_BALL = 3000;

	public const float BUFF_END_REMAINING_TIME = 2f;
}
