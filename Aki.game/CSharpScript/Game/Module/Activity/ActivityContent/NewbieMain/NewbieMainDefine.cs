using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;

public static class NewbieMainDefine
{
	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<ENewbieMainTabType, IReadOnlyList<string>> NewbieMainBgTextureResourceMap = new Dictionary<ENewbieMainTabType, IReadOnlyList<string>>
	{
		{
			ENewbieMainTabType.Main,
			new string[4] { "T_MissionMainNor", "T_MissionMainHold", "T_MissionMainPress", "T_MissionMainDisable" }
		},
		{
			ENewbieMainTabType.Role,
			new string[4] { "T_MissionCompanionNor", "T_MissionCompanionHold", "T_MissionCompanionPress", "T_MissionCompanionDisable" }
		}
	};
}
