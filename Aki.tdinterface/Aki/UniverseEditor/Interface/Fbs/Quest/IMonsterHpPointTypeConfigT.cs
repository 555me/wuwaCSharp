using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMonsterHpPointTypeConfigT
{
	public EMonsterMatchType MonsterType { get; set; }

	public int PointOfEveryOnePercentHp { get; set; }

	public IMonsterHpPointTypeConfigT()
	{
		MonsterType = EMonsterMatchType.Normal;
		PointOfEveryOnePercentHp = 0;
	}
}
