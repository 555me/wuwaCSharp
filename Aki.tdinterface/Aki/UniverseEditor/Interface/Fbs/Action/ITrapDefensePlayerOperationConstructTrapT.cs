namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITrapDefensePlayerOperationConstructTrapT
{
	public ETrapDefensePlayerOperationType Type { get; set; }

	public ITrapDefensePlayerOperationConstructTrapT()
	{
		Type = ETrapDefensePlayerOperationType.SpawnMonster;
	}
}
