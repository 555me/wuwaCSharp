using System.Collections.Generic;

public static class SpecialBulletToSkillIdMap
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<string, int> Values = new Dictionary<string, int>
	{
		{ "77042000004", 77042034 },
		{ "1103000013", 11030000 },
		{ "1104015010", 1104017 },
		{ "1403021001", 1403012 },
		{ "28000701", 280007050 },
		{ "28000702", 280007051 }
	};
}
