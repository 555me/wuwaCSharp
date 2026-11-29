namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcLeisureInteractTypeT
{
	public ENpcLeisureInteract Type { get; set; }

	public bool KeepState { get; set; }

	public byte NullMask { get; set; }

	public INpcLeisureInteractTypeT()
	{
		Type = ENpcLeisureInteract.SitDown;
		KeepState = false;
		NullMask = 0;
	}
}
