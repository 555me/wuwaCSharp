namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMonsterHpPointEntityConfigT
{
	public int EntityId { get; set; }

	public int PointOfEveryOnePercentHp { get; set; }

	public IMonsterHpPointEntityConfigT()
	{
		EntityId = 0;
		PointOfEveryOnePercentHp = 0;
	}
}
