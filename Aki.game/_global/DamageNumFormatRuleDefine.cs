using System.Collections.Generic;
using CSharpScript.Game.Module.AdventureGuide;

public static class DamageNumFormatRuleDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EDungeonSubType, IDamageNumFormatRule> DamageNumFormatRuleMap = new Dictionary<EDungeonSubType, IDamageNumFormatRule>
	{
		{
			EDungeonSubType.PinballBattle,
			new PinballBattleDamageNumFormatRule()
		},
		{
			EDungeonSubType.BossPiling,
			new BossPillingBattleDamageNumFormatRule()
		}
	};
}
