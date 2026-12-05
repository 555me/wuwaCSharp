using System.Collections.Generic;

namespace CSharpScript.Game.Module.Sheriff;

public static class SheriffPopupDefine
{
	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<int, string> SheriffCriminalIdentityTxt = new Dictionary<int, string>
	{
		[0] = "Sheriff_HudDesc_4",
		[1] = "Sheriff_HudDesc_5"
	};
}
