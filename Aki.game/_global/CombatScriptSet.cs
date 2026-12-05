using System.Collections.Generic;

public class CombatScriptSet
{
	public string Introduction = "";

	public List<CombatScriptUnit> CombatScriptUnits = new List<CombatScriptUnit>();

	public virtual string OnFilterCmd()
	{
		return "CombatScriptHelper.GetCombatScriptBaseByName('" + GetType().Name + "').Introduction;";
	}
}
