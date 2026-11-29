namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRestorePhantomFormationT
{
	public int TeleportEntityId { get; set; }

	public bool RetainPhantom { get; set; }

	public byte NullMask { get; set; }

	public IRestorePhantomFormationT()
	{
		TeleportEntityId = 0;
		RetainPhantom = false;
		NullMask = 0;
	}
}
