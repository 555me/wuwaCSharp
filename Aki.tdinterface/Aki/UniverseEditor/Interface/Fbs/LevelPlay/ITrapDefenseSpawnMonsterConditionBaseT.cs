namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITrapDefenseSpawnMonsterConditionBaseT
{
	public ETrapDefenseSpawnMonsterCondition Type { get; set; }

	public ITrapDefenseSpawnMonsterConditionBaseT()
	{
		Type = ETrapDefenseSpawnMonsterCondition.Completed;
	}
}
