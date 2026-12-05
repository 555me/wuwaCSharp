namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITrapDefensePlayerOperationSpawnMonsterT
{
	public ETrapDefensePlayerOperationType Type { get; set; }

	public ITrapDefensePlayerOperationSpawnMonsterT()
	{
		Type = ETrapDefensePlayerOperationType.SpawnMonster;
	}
}
