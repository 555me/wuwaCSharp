namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFollowShooterLeisureInteractT
{
	public int Id { get; set; }

	public TFollowShooterLeisureTypeUnion InteractType { get; set; }

	public IFollowShooterLeisureInteractT()
	{
		Id = 0;
		InteractType = null;
	}
}
