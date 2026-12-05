using System.Collections.Generic;

namespace CSharpScript.Game.Flow;

public class CsvCellTypeConfig
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<string, string> Config = new Dictionary<string, string>
	{
		{ "Int", "整形" },
		{ "String", "字符串" },
		{ "Float", "浮点型" },
		{ "Boolean", "布尔型" }
	};
}
