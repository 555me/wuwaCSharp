namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcSwingT
{
	public ENpcLeisureInteract Type { get; set; }

	public bool KeepState { get; set; }

	public int TargetNpcId { get; set; }

	public string SwingDa { get; set; }

	public int EntityId { get; set; }

	public bool SkipSitDown { get; set; }

	public byte NullMask { get; set; }

	public INpcSwingT()
	{
		Type = ENpcLeisureInteract.SitDown;
		KeepState = false;
		TargetNpcId = 0;
		SwingDa = null;
		EntityId = 0;
		SkipSitDown = false;
		NullMask = 0;
	}
}
