using System.Collections.Generic;
using CSharpScript.Game.Ui;

[StaticVariableRuleIgnore]
public class AdvanceNoticeDefine
{
	public static Dictionary<int, string> advanceNoticeGridToPrefab = new Dictionary<int, string>
	{
		{ 3, "Pnl3xGrid" },
		{ 4, "Pnl4xGrid" },
		{ 5, "Pnl5xGrid" },
		{ 6, "Pnl6xGrid" },
		{ 7, "Pnl7xGrid" },
		{ 8, "Pnl8xGrid" }
	};

	public static Dictionary<EAdvanceNoticeTabType, EUiTabViewName> advanceNoticeTabTypeToTabViewName = new Dictionary<EAdvanceNoticeTabType, EUiTabViewName>
	{
		{
			EAdvanceNoticeTabType.NewRole,
			EUiTabViewName.AdvanceNoticeNewRoleTabView
		},
		{
			EAdvanceNoticeTabType.NewJourney,
			EUiTabViewName.AdvanceNoticeNewJourneyTabView
		},
		{
			EAdvanceNoticeTabType.NewArea,
			EUiTabViewName.AdvanceNoticeNewAreaTabView
		},
		{
			EAdvanceNoticeTabType.NewSkin,
			EUiTabViewName.AdvanceNoticeNewSkinTabView
		},
		{
			EAdvanceNoticeTabType.NewEnemy,
			EUiTabViewName.AdvanceNoticeNewEnemyTabView
		},
		{
			EAdvanceNoticeTabType.NewActivity,
			EUiTabViewName.AdvanceNoticeNewActivityTabView
		},
		{
			EAdvanceNoticeTabType.NewSystemOptimize,
			EUiTabViewName.AdvanceNoticeNewSystemOptimizeTabView
		}
	};

	public static Dictionary<int, string> starToWeaponGachaBgResourceId = new Dictionary<int, string>
	{
		{ 4, "SP_GachaWeaponBg_Purple" },
		{ 5, "SP_GachaWeaponBg" }
	};

	public static string[] advanceNoticeDateTextList = new string[12]
	{
		"Advertising_OpenTimeText_1", "Advertising_OpenTimeText_2", "Advertising_OpenTimeText_3", "Advertising_OpenTimeText_4", "Advertising_OpenTimeText_5", "Advertising_OpenTimeText_6", "Advertising_OpenTimeText_7", "Advertising_OpenTimeText_8", "Advertising_OpenTimeText_9", "Advertising_OpenTimeText_10",
		"Advertising_OpenTimeText_11", "Advertising_OpenTimeText_12"
	};

	public static string[] advanceNoticeHalfVersionDateTextList = new string[12]
	{
		"Advertising_OpenTimeText_1_Sec", "Advertising_OpenTimeText_2_Sec", "Advertising_OpenTimeText_3_Sec", "Advertising_OpenTimeText_4_Sec", "Advertising_OpenTimeText_5_Sec", "Advertising_OpenTimeText_6_Sec", "Advertising_OpenTimeText_7_Sec", "Advertising_OpenTimeText_8_Sec", "Advertising_OpenTimeText_9_Sec", "Advertising_OpenTimeText_10_Sec",
		"Advertising_OpenTimeText_11_Sec", "Advertising_OpenTimeText_12_Sec"
	};
}
