using System;
using System.Collections.Generic;

public class BabelTowerDefine : IStaticVariableResetter
{
	public static int? BABEL_TOWER_SETTLEMENT_DETERM_LINE_COUNT;

	public static int? BABEL_TOWER_TEAM_ROLE_SLOT_COUNT;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyList<string> babelTowerRankDecoPath;

	static BabelTowerDefine()
	{
		babelTowerRankDecoPath = new List<string> { "", "T_RankDeco1", "T_RankDeco2", "T_RankDeco3" };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		BABEL_TOWER_SETTLEMENT_DETERM_LINE_COUNT = 4;
		BABEL_TOWER_TEAM_ROLE_SLOT_COUNT = 3;
	}

	public static void ResetStaticDefaultValue()
	{
		BABEL_TOWER_SETTLEMENT_DETERM_LINE_COUNT = null;
		BABEL_TOWER_TEAM_ROLE_SLOT_COUNT = null;
	}
}
