namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITrapDefensePlayerOperationTypeT
{
	public ETrapDefensePlayerOperationType Type { get; set; }

	public ITrapDefensePlayerOperationTypeT()
	{
		Type = ETrapDefensePlayerOperationType.SpawnMonster;
	}
}
