using System.Collections.Generic;

namespace CSharpScript.Game.Flow;

public class CameraModeConfig
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<string, string> Config = new Dictionary<string, string>
	{
		{ "Drama", "剧情相机" },
		{ "Follow", "跟随" },
		{ "FollowDrama", "跟随相机剧情模式" }
	};
}
