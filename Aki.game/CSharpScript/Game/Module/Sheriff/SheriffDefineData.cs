using System.Collections.Generic;

namespace CSharpScript.Game.Module.Sheriff;

public static class SheriffDefineData
{
	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<int, IReadOnlyDictionary<int, string>> SheriffQuestMarkIconRecord = new Dictionary<int, IReadOnlyDictionary<int, string>>
	{
		[1] = new Dictionary<int, string>
		{
			[0] = "SP_IconMap_Task_10_05_UI",
			[1] = "SP_IconMap_Task_10_1_UI",
			[2] = "SP_IconMap_Task_10_UI",
			[3] = "SP_IconMap_Task_10_UI"
		},
		[2] = new Dictionary<int, string>
		{
			[0] = "SP_IconMap_Task_02_4_UI",
			[1] = "SP_IconMap_Task_02_1_UI",
			[2] = "SP_IconMap_Task_02_UI",
			[3] = "SP_IconMap_Task_02_UI"
		}
	};
}
