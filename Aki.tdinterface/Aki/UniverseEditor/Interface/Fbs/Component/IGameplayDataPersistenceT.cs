namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGameplayDataPersistenceT
{
	public EDataPersistenceGameplayType Type { get; set; }

	public IGameplayDataPersistenceT()
	{
		Type = EDataPersistenceGameplayType.TetrisBoardGame;
	}
}
