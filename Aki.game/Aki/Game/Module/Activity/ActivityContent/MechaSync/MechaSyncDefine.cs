using System.Collections.Generic;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync;

public static class MechaSyncDefine
{
	public const int MAX_SYNC_LEVEL = 4;

	public const string SETTLEMENT_TITLE_RESOURCE_ID = "UiItem_ComSettlementTitle";

	public const string TRAINING_BAR_RESOURCE_ID = "Uiitem_ResultBar";

	public const string WAVE_COUNT_VAR_KEY = "WaveCount";

	public const float RuleDetailSyncLevelUnlockAlpha = 1f;

	public const float RuleDetailSyncLevelLockAlpha = 0.2f;

	public const string MechaSyncLevelDetailsBg = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechaSync/Details/T_MechaSyncLevelDetailsIcon.T_MechaSyncLevelDetailsIcon";

	public const string MechaSyncLevelDetailsRedBg = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechaSync/Details/T_MechaSyncLevelDetailsIconRed.T_MechaSyncLevelDetailsIconRed";

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, string> LinkLevelIconMap;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, string> LinkLevelTitleMaterialMap;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, (string FrameResKey, string BarResKey, string HighLightFrameResKey)> LinkLevelBarMap;

	static MechaSyncDefine()
	{
		LinkLevelIconMap = new Dictionary<int, string>
		{
			{ 1, "T_MechaSyncLevelIcon01" },
			{ 2, "T_MechaSyncLevelIcon02" },
			{ 3, "T_MechaSyncLevelIcon03" }
		};
		LinkLevelTitleMaterialMap = new Dictionary<int, string>
		{
			{ 1, "MI_LGUI_TextMaterial_Texture_MechaSyncFor_01" },
			{ 2, "MI_LGUI_TextMaterial_Texture_MechaSyncFor_02" },
			{ 3, "MI_LGUI_TextMaterial_Texture_MechaSyncFor_03" },
			{ 4, "MI_LGUI_TextMaterial_Texture_MechaSyncFor_04" }
		};
		LinkLevelBarMap = new Dictionary<int, (string, string, string)>
		{
			{
				1,
				("T_MechaSyncBarFrame01", "T_MechaSyncBar01", "T_MechaSyncBarFrame01G")
			},
			{
				2,
				("T_MechaSyncBarFrame02", "T_MechaSyncBar02", "T_MechaSyncBarFrame02G")
			},
			{
				3,
				("T_MechaSyncBarFrame03", "T_MechaSyncBar03", "T_MechaSyncBarFrame03G")
			},
			{
				4,
				("T_MechaSyncBarFrame04", "T_MechaSyncBar04", "")
			}
		};
	}
}
