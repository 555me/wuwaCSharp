using System.Collections.Generic;

namespace CSharpScript.Game.Module.Battle;

public static class BattleLinkDefine
{
	public const string BATTLE_LINK_BP_PATH = "/Game/Aki/Sequence/Common_Seq/Video/SplitScreen/BP_SplitScreen.BP_SplitScreen_C";

	public const string BATTLE_LINK_BP_NEW_PATH = "/Game/Aki/Sequence/Common_Seq/Video/SplitScreen/BP_SplitScreen_New.BP_SplitScreen_New_C";

	public const string THREE_ROLE_SEQ_PATH = "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/SC3_Connect_Skill.SC3_Connect_Skill";

	public const string THREE_ROLE_SEQ_NEW_PATH = "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC3_Connect_Skill_New.SC3_Connect_Skill_New";

	public const string TWO_ROLE_SEQ_PATH = "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/SC2_Connect_Skill.SC2_Connect_Skill";

	public const string TWO_ROLE_SEQ_NEW_PATH = "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC2_Connect_Skill_New.SC2_Connect_Skill_New";

	public const string EXPLOSION_EFFECT_PATH = "/Game/Aki/Effect/DataAsset/PostProcess/BigWorld/DA_Fx_Post_Link.DA_Fx_Post_Link";

	public const string SKILL_BUTTON_EFFECT_PATH = "/Game/Aki/Effect/UI/Niagaras/Common/NS_Fx_LGUI_Fight_Link.NS_Fx_LGUI_Fight_Link";

	public const float LINK_POST_EFFECT_DURATION = 0.3f;

	public const float LINK_TRIGGER_INTERVAL = 200f;

	public const int LINK_BURST_POST_EFFECT = 10010093;

	public const string ZHEZHI_WEAPON_MESH = "/Game/Aki/Character/Weapon/Prop/Role/ZhezhiProp/EZhezhiMaobixiaoMd10011/Model/EZhezhiMaobixiaoMd10011.EZhezhiMaobixiaoMd10011";

	public const string ZHEZHI_WEAPON_ANIM = "/Game/Aki/Character/Weapon/Prop/Role/ZhezhiProp/EZhezhiMaobixiaoMd10011/BaseAnim/Maobi_CosPose.Maobi_CosPose";

	public const int MECHA_LINK_ROLE_ID = 7101;

	public const int MECHA_LINK_MODEL_ID = 710100101;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<int, int> ChangeGenderMap = new Dictionary<int, int>
	{
		[1501] = 1502,
		[1502] = 1501,
		[1605] = 1604,
		[1604] = 1605,
		[1406] = 1408,
		[1408] = 1406,
		[1309] = 1310,
		[1310] = 1309
	};

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<int, int> MorphModelIdMap = new Dictionary<int, int> { [100038] = 100041 };
}
