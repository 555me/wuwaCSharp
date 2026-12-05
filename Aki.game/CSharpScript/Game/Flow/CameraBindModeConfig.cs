using System.Collections.Generic;

namespace CSharpScript.Game.Flow;

public class CameraBindModeConfig
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<string, string> Config = new Dictionary<string, string>
	{
		{ "One", "1角色" },
		{ "Two", "2角色" },
		{ "Three", "3角色" },
		{ "None", "无" }
	};
}
