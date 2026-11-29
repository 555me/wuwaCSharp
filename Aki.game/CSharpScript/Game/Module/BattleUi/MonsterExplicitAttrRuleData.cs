using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi;

public class MonsterExplicitAttrRuleData
{
	public int ConfigId;

	public List<int> AttrDataIdList = new List<int>();

	public EMonsterExplicitAttrRuleType RuleType;

	public int Priority;
}
