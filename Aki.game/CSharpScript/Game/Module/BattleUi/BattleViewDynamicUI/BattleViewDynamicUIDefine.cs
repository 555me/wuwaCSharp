using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

namespace CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI;

public static class BattleViewDynamicUIDefine
{
	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<EBattleViewDynamicUIType, BattleViewDynamicUIConfig> BattleViewDynamicUIConfigMap = new Dictionary<EBattleViewDynamicUIType, BattleViewDynamicUIConfig> { 
	{
		EBattleViewDynamicUIType.RoverlikeBattleInfo,
		new BattleViewDynamicUIConfig
		{
			ResourceId = "UiView_RogueFightInfo",
			ChildType = EBattleViewChildType.CenterPanel,
			CreateUi = () => new RoverlikeBattleInfoPanel()
		}
	} };
}
