using System.Collections.Generic;

namespace CSharpScript.Game.Flow;

public class LogLevelConfig
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<string, string> Config = new Dictionary<string, string>
	{
		{ "Info", "提示" },
		{ "Warn", "警告" },
		{ "Error", "错误" }
	};
}
