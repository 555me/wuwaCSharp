namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcSwingGetUpT
{
	public ENpcLeisureInteract Type { get; set; }

	public bool KeepState { get; set; }

	public int TargetNpcId { get; set; }

	public byte NullMask { get; set; }

	public INpcSwingGetUpT()
	{
		Type = ENpcLeisureInteract.SitDown;
		KeepState = false;
		TargetNpcId = 0;
		NullMask = 0;
	}
}
