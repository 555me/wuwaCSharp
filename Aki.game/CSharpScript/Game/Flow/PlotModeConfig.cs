using System.Collections.Generic;

namespace CSharpScript.Game.Flow;

public class PlotModeConfig
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<string, string> Config = new Dictionary<string, string>
	{
		{ "LevelA", "A级演出" },
		{ "LevelB", "B级演出" },
		{ "LevelC", "C级演出" },
		{ "LevelD", "D级演出" }
	};
}
