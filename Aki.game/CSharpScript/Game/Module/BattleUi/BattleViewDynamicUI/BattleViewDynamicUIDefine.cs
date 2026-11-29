using System;
using System.Collections.Generic;
using Aki.Game.Module.Activity.ActivityContent.MechaSync.Views.InGame;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI.DynamicUiPanels;

namespace CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI;

public static class BattleViewDynamicUIDefine
{
	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<EBattleViewDynamicUIType, BattleViewDynamicUIConfig> BattleViewDynamicUIConfigMap = new Dictionary<EBattleViewDynamicUIType, BattleViewDynamicUIConfig>
	{
		{
			EBattleViewDynamicUIType.RoverlikeBattleInfo,
			new BattleViewDynamicUIConfig
			{
				ResourceId = "UiView_RogueFightInfo",
				ChildType = EBattleViewChildType.CenterPanel,
				UiClass = typeof(RoverlikeBattleInfoPanel),
				CreateUi = () => new RoverlikeBattleInfoPanel()
			}
		},
		{
			EBattleViewDynamicUIType.HeartOfTideCrosshairUi,
			new BattleViewDynamicUIConfig
			{
				ResourceId = "UiItem_HeartOfTideCrosshair",
				ChildType = EBattleViewChildType.CenterPanel,
				UiClass = typeof(HeartOfTideCrosshairUiPanel),
				CreateUi = () => new HeartOfTideCrosshairUiPanel()
			}
		},
		{
			EBattleViewDynamicUIType.MechaSyncLink,
			new BattleViewDynamicUIConfig
			{
				ResourceId = "UiView_MechaSyncFight",
				ChildType = EBattleViewChildType.CenterPanel,
				UiClass = typeof(MechaSyncFight),
				CreateUi = () => new MechaSyncFight()
			}
		}
	};

	public static bool TryGetDynamicUIType(Type uiClass, out EBattleViewDynamicUIType uiType)
	{
		foreach (var (eBattleViewDynamicUIType2, battleViewDynamicUIConfig2) in BattleViewDynamicUIConfigMap)
		{
			if (battleViewDynamicUIConfig2.UiClass == uiClass)
			{
				uiType = eBattleViewDynamicUIType2;
				return true;
			}
		}
		uiType = EBattleViewDynamicUIType.RoverlikeBattleInfo;
		return false;
	}
}
