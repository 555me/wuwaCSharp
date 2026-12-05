using System.Collections.Generic;

namespace CSharpScript.Game.Module.TrapDefense;

internal class TrapDefenseBuildingDevelopDataDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ETrapDefensePlacementType, string> placementAttrIcon = new Dictionary<ETrapDefensePlacementType, string>
	{
		{
			ETrapDefensePlacementType.Ceil,
			"/Game/Aki/UI/UIResources/Common/Image/IconAttribute/T_RogueSkill_ArrowUp_UI.T_RogueSkill_ArrowUp_UI"
		},
		{
			ETrapDefensePlacementType.Wall,
			"/Game/Aki/UI/UIResources/Common/Image/IconAttribute/T_RogueSkill_ArrowFull_UI.T_RogueSkill_ArrowFull_UI"
		},
		{
			ETrapDefensePlacementType.Floor,
			"/Game/Aki/UI/UIResources/Common/Image/IconAttribute/T_RogueSkill_ArrowDown_UI.T_RogueSkill_ArrowDown_UI"
		}
	};
}
