namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITrapDefenseSpawnMonsterConditionOpenT
{
	public ETrapDefenseSpawnMonsterCondition Type { get; set; }

	public int Id { get; set; }

	public ITrapDefenseSpawnMonsterConditionOpenT()
	{
		Type = ETrapDefenseSpawnMonsterCondition.Completed;
		Id = 0;
	}
}
