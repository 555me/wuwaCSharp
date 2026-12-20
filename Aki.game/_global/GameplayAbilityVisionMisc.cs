using Aki.Protocol;

public static class GameplayAbilityVisionMisc
{
	public const long ROLE_SUMMON_BUFF_ID = 1900000014L;

	public const long VISION_SUMMON_BUFF_ID = 1900000015L;

	public const long VISION_APPEAR_BUFF_ID = 1900000017L;

	public const int ROLE_DODGE_FORBID_BUFF_ID = 1101004005;

	public const long ROLE_HIDE_CUE_ID = 19000000191L;

	public const long ROLE_APPEAR_CUE_ID = 19000000201L;

	public const long MATERIAL_CUE_ID = 19000000181L;

	public const long MORPH_PARTICLE_CUE_ID = 19000000182L;

	public const long SUMMON_PARTICLE_CUE_ID = 19000000162L;

	public const int CHARACTER_HIDDEN_DELAY = 300;

	public const int VISION_HIDDEN_DELAY = 1000;

	public const int EXPLORE_SKILL_ID = 1200000;

	public const string VISION_END_BULLET = "210000004";

	public const int VISION_MORPH_SKILL_ID = 200001;

	public const int VISION_MORPH_DARK_TIDE_AVATAR_SKILL_ID = 6000002;

	public static readonly EAttributeType controlVisionEnergy = (EAttributeType)3;

	public static readonly int morphTag = GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中"];

	public static readonly int summonTag = GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.召唤幻象.激活幻象中"];

	public static readonly int invincibleTag = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身.不被子弹命中"];

	public static readonly int skillTag = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"];

	public static readonly int stealthTag = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不被敌方子弹命中.前台不受控制"];

	[StaticVariableRuleIgnore]
	public static readonly Rotator tempRotator = Rotator.Create();

	[StaticVariableRuleIgnore]
	public static readonly Vector tempVector1 = Vector.Create();

	[StaticVariableRuleIgnore]
	public static readonly Vector tempVector2 = Vector.Create();

	public static readonly int newVisionInteractTag = GameplayTagDefine.EGameplayTagId["关卡.新版声骸显像.可用"];

	public static readonly int newShowVisionTag = GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.召唤幻象.显影幻象中"];

	static GameplayAbilityVisionMisc()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}
}
