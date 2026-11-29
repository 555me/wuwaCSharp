namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IActivateTeleportT
{
	public EGmCommand Type { get; set; }

	public int TeleportId { get; set; }

	public IActivateTeleportT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		TeleportId = 0;
	}
}
