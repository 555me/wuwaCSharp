using System.Collections.Generic;

public static class SpecialBuffToSkillIdMap
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<long, long> Values = new Dictionary<long, long>
	{
		{ 1202002005L, 120261L },
		{ 1103200007L, 11030012L },
		{ 1404500003L, 1404200L },
		{ 1404500007L, 1404307L },
		{ 1403032004L, 1403030L },
		{ 1403020061L, 1403050L }
	};
}
