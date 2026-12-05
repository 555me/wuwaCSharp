namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGameplayDataPersistenceComponentT
{
	public bool Disabled { get; set; }

	public IGameplayDataPersistenceTetrisBoardGameT DataPersistenceGameplay { get; set; }

	public byte NullMask { get; set; }

	public IGameplayDataPersistenceComponentT()
	{
		Disabled = false;
		DataPersistenceGameplay = null;
		NullMask = 0;
	}
}
