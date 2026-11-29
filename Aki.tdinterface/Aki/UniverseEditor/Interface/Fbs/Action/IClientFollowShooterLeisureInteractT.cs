namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientFollowShooterLeisureInteractT
{
	public int Id { get; set; }

	public TClientFollowShooterLeisureTypeUnion InteractType { get; set; }

	public IClientFollowShooterLeisureInteractT()
	{
		Id = 0;
		InteractType = null;
	}
}
