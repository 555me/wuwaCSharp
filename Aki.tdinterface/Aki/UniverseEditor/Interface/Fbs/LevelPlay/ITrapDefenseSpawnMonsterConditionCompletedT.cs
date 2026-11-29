namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITrapDefenseSpawnMonsterConditionCompletedT
{
	public ETrapDefenseSpawnMonsterCondition Type { get; set; }

	public int Id { get; set; }

	public ITrapDefenseSpawnMonsterConditionCompletedT()
	{
		Type = ETrapDefenseSpawnMonsterCondition.Completed;
		Id = 0;
	}
}
