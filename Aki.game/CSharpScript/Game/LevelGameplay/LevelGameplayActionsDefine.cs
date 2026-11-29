using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay;

public class LevelGameplayActionsDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EOptionType, string> optionTypeLogString = new Dictionary<EOptionType, string>
	{
		[EOptionType.Normal] = "基础交互",
		[EOptionType.Dynamic] = "动态交互",
		[EOptionType.Random] = "随机交互"
	};
}
