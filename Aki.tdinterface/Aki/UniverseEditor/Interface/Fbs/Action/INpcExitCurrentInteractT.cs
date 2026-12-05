namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcExitCurrentInteractT
{
	public ENpcLeisureInteract Type { get; set; }

	public bool KeepState { get; set; }

	public byte NullMask { get; set; }

	public INpcExitCurrentInteractT()
	{
		Type = ENpcLeisureInteract.SitDown;
		KeepState = false;
		NullMask = 0;
	}
}
