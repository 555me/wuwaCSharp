using System.Collections.Generic;

namespace CSharpScript.Game.Module.Sheriff;

public static class SheriffShopDefine
{
	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<int, string> SheriffShopTabMenuName = new Dictionary<int, string>
	{
		[1] = "Sheriff_Shop_3",
		[2] = "Sheriff_Shop_4",
		[3] = "Sheriff_Shop_5"
	};
}
