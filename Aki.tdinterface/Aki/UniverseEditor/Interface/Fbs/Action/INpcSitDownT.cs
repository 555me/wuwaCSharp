namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcSitDownT
{
	public ENpcLeisureInteract Type { get; set; }

	public bool KeepState { get; set; }

	public IMontageIdT MontageId { get; set; }

	public int PosEntityId { get; set; }

	public float Duration { get; set; }

	public byte NullMask { get; set; }

	public INpcSitDownT()
	{
		Type = ENpcLeisureInteract.SitDown;
		KeepState = false;
		MontageId = null;
		PosEntityId = 0;
		Duration = 0f;
		NullMask = 0;
	}
}
