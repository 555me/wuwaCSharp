using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi;

public class MonsterExplicitAttrData
{
	public int Id;

	public int AttrId;

	public List<(int Lower, int Upper)> AttrRangeList = new List<(int, int)>();

	public List<string> PathList = new List<string>();

	public int IconType;
}
