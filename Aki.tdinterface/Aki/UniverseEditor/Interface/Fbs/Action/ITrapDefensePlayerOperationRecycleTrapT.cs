namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITrapDefensePlayerOperationRecycleTrapT
{
	public ETrapDefensePlayerOperationType Type { get; set; }

	public ITrapDefensePlayerOperationRecycleTrapT()
	{
		Type = ETrapDefensePlayerOperationType.SpawnMonster;
	}
}
