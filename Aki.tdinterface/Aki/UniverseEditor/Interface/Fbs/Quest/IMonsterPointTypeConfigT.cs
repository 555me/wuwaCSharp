using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMonsterPointTypeConfigT
{
	public EMonsterMatchType MonsterType { get; set; }

	public int Point { get; set; }

	public IMonsterPointTypeConfigT()
	{
		MonsterType = EMonsterMatchType.Normal;
		Point = 0;
	}
}
