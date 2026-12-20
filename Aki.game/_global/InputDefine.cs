using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Enum;

public static class InputDefine
{
	public const int SKILL_ID_FIX_HOOK_1 = 100020;

	public const int SKILL_ID_FIX_HOOK_2 = 100021;

	public const int SKILL_ID_SUIGUANG_HOOK = 100022;

	public const int SKILL_ID_LUOKEKE_QTE_ITEM = 100031;

	public const int SKILL_ID_RAG_DOLL = 200004;

	public const int SKILL_ID_HOOK = 210001;

	public const int SKILL_ID_MANIPULATE = 210003;

	public const int SKILL_ID_MANIPULATE_CANCEL = 210006;

	public const int SKILL_ID_SHOW_VISION = 210008;

	public const int SKILL_ID_YUANNIAOZE_TORNADO = 210014;

	public const int SKILL_ID_FOLLOWSHOOTER_AIM_START = 210020;

	public const int SKILL_ID_CHENGXIAOSHAN_TIMEDILATION = 210023;

	public const int SKILL_ID_CHENGXIAOSHAN_TIMEDILATION_STOP = 210024;

	public const int SKILL_ID_XA = 210030;

	public const int SKILL_ID_XA_GROUND = 210031;

	public const int SKILL_ID_XA_KITE = 210130;

	public const int SKILL_ID_XA_MOVABLE = 100024;

	public const int SKILL_ID_MANIPULATE_EX = 2100031;

	public const int SKILL_ID_STATUE_INTERACT = 2100033;

	public const int SKILL_ID_BULLET_RUN = 100027;

	public const int SKILL_ID_VISION_CONTROL = 200010;

	public const int SKILL_ID_VISION_ROGUE_1 = 230002;

	public const int SKILL_ID_VISION_ROGUE_2 = 23000201;

	public const int SKILL_ID_VISION_ROGUE_LIN_REN_1 = 280001116;

	public const int SKILL_ID_VISION_ROGUE_LIN_REN_2 = 280001110;

	public const int SKILL_ID_MANIPULATE_PARABOLA = 240001;

	public const int SKILL_ID_MISS_DOLL_TRANSFORM = 200005;

	public const int SKILL_ID_RAG_DOLL_QTE = 50170007;

	public const int SKILL_ID_FLYING_FEATHER = 1208713;

	public const int SKILL_ID_SUMMON_PARK_MOTOCYCLE = 800002;

	public const int SKILL_ID_ROLE_EJECT_START = 800017;

	public const int SKILL_ID_MOTORCYCLE_PULL_COLLECTION = 10001006;

	public const int SKILL_ID_MOTORCYCLE_FIX_HOOK = 10001027;

	public const int SKILL_ID_MOTORCYCLE_CABLE_WAY = 10001028;

	public const int SKILL_ID_MOTORCYCLE_PILOT_THROW = 10001029;

	public const int SKILL_ID_MOTORCYCLE_DRONE_SHOOT = 100011016;

	public const int SKILL_ID_SHOW_VISION_ENTRY = 2100081;

	public const int SKILL_ID_SUMMON_MOTOCYCLE = 800001;

	public const int SKILL_ID_MOTORCYCLE_SHOW_VISION_ENTRY = 10001012;

	public const int SKILL_ID_MOTORCYCLE_CRUISE = 10001007;

	public const int SKILL_ID_MOTOCYCLE_PHOTOGRAPH = 10001013;

	public const int SKILL_ID_MOTOCYCLE_EAGLE_EYE = 10001011;

	public const int SKILL_ID_SUMMON_MOTOCYCLE_AUTOPILOT = 800003;

	public const int SKILL_ID_MOTORCYCLE_EJECT = 10002001;

	public const int SKILL_ID_MOTORCYCLE_KITE_HOOK = 10001035;

	public const int SKILL_ID_MOTORCYCLE_PLATFORM_IDLE = 10002002;

	public const int SKILL_ID_MECHA_GO_BATTLE = 800071;

	public const int SKILL_ID_MECHA_HEART_OF_TIDES = 800048;

	public const int SKILL_ID_MECHA_GO_DOWN = 800076;

	public const int SKILL_ID_MECHA_GO_DOWN_WITH_AI = 800078;

	public const int SKILL_ID_MECHA_OPEN_BUBBLE = 800083;

	public const int SKILL_ID_MECHA_PRE_INTERACT_TRANSFORM = 800077;

	public const int SKILL_ID_MECHA_HOOK = 71014501;

	public const int SKILL_ID_MECHA_BURROW_HOOK = 71014502;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EInputAction, string> InputPressFunctionNames = new Dictionary<EInputAction, string>
	{
		[EInputAction.跳跃] = "跳跃按下",
		[EInputAction.攀爬] = "攀爬按下",
		[EInputAction.走跑切换] = "走跑切换按下",
		[EInputAction.攻击] = "攻击按下",
		[EInputAction.闪避] = "闪避按下",
		[EInputAction.技能1] = "技能1按下",
		[EInputAction.幻象1] = "幻象1按下",
		[EInputAction.大招] = "大招按下",
		[EInputAction.幻象2] = "幻象2按下",
		[EInputAction.切换角色1] = "切换角色1按下",
		[EInputAction.切换角色2] = "切换角色2按下",
		[EInputAction.切换角色3] = "切换角色3按下",
		[EInputAction.锁定目标] = "锁定目标按下",
		[EInputAction.瞄准] = "瞄准按下",
		[EInputAction.通用交互] = "通用交互按下",
		[EInputAction.下降] = "下降按下",
		[EInputAction.移动输入按键事件] = "移动输入按下"
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EInputAction, string> InputReleaseFunctionNames = new Dictionary<EInputAction, string>
	{
		[EInputAction.跳跃] = "跳跃抬起",
		[EInputAction.攀爬] = "攀爬抬起",
		[EInputAction.走跑切换] = "走跑切换抬起",
		[EInputAction.攻击] = "攻击抬起",
		[EInputAction.闪避] = "闪避抬起",
		[EInputAction.技能1] = "技能1抬起",
		[EInputAction.幻象1] = "幻象1抬起",
		[EInputAction.大招] = "大招抬起",
		[EInputAction.幻象2] = "幻象2抬起",
		[EInputAction.切换角色1] = "切换角色1抬起",
		[EInputAction.切换角色2] = "切换角色2抬起",
		[EInputAction.切换角色3] = "切换角色3抬起",
		[EInputAction.锁定目标] = "锁定目标抬起",
		[EInputAction.瞄准] = "瞄准抬起",
		[EInputAction.通用交互] = "通用交互抬起",
		[EInputAction.下降] = "下降抬起",
		[EInputAction.移动输入按键事件] = "移动输入抬起"
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EInputAction, string> InputHoldFunctionNames = new Dictionary<EInputAction, string>
	{
		[EInputAction.跳跃] = "跳跃长按",
		[EInputAction.攀爬] = "攀爬长按",
		[EInputAction.走跑切换] = "走跑切换长按",
		[EInputAction.攻击] = "攻击长按",
		[EInputAction.闪避] = "闪避长按",
		[EInputAction.技能1] = "技能1长按",
		[EInputAction.幻象1] = "幻象1长按",
		[EInputAction.大招] = "大招长按",
		[EInputAction.幻象2] = "幻象2长按",
		[EInputAction.切换角色1] = "切换角色1长按",
		[EInputAction.切换角色2] = "切换角色2长按",
		[EInputAction.切换角色3] = "切换角色3长按",
		[EInputAction.锁定目标] = "锁定目标长按",
		[EInputAction.瞄准] = "瞄准长按",
		[EInputAction.通用交互] = "通用交互长按",
		[EInputAction.下降] = "下降长按",
		[EInputAction.移动输入按键事件] = "移动输入长按"
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EInputAction, string> InputPressEventFunctionNames = new Dictionary<EInputAction, string>
	{
		[EInputAction.跳跃] = "跳跃按下事件",
		[EInputAction.攀爬] = "攀爬按下事件",
		[EInputAction.走跑切换] = "走跑切换按下事件",
		[EInputAction.攻击] = "攻击按下事件",
		[EInputAction.闪避] = "闪避按下事件",
		[EInputAction.技能1] = "技能1按下事件",
		[EInputAction.幻象1] = "幻象1按下事件",
		[EInputAction.大招] = "大招按下事件",
		[EInputAction.幻象2] = "幻象2按下事件",
		[EInputAction.切换角色1] = "切换角色1按下事件",
		[EInputAction.切换角色2] = "切换角色2按下事件",
		[EInputAction.切换角色3] = "切换角色3按下事件",
		[EInputAction.锁定目标] = "锁定目标按下事件",
		[EInputAction.瞄准] = "瞄准按下事件",
		[EInputAction.下降] = "下降按下事件",
		[EInputAction.移动输入按键事件] = "移动输入按下事件"
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EInputAction, string> InputReleaseEventFunctionNames = new Dictionary<EInputAction, string>
	{
		[EInputAction.跳跃] = "跳跃抬起事件",
		[EInputAction.攀爬] = "攀爬抬起事件",
		[EInputAction.走跑切换] = "走跑切换抬起事件",
		[EInputAction.攻击] = "攻击抬起事件",
		[EInputAction.闪避] = "闪避抬起事件",
		[EInputAction.技能1] = "技能1抬起事件",
		[EInputAction.幻象1] = "幻象1抬起事件",
		[EInputAction.大招] = "大招抬起事件",
		[EInputAction.幻象2] = "幻象2抬起事件",
		[EInputAction.切换角色1] = "切换角色1抬起事件",
		[EInputAction.切换角色2] = "切换角色2抬起事件",
		[EInputAction.切换角色3] = "切换角色3抬起事件",
		[EInputAction.锁定目标] = "锁定目标抬起事件",
		[EInputAction.瞄准] = "瞄准抬起事件",
		[EInputAction.下降] = "下降抬起事件",
		[EInputAction.移动输入按键事件] = "移动输入抬起事件"
	};
}
