using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITeleportComponentT
{
	public bool Disabled { get; set; }

	public int TeleporterId { get; set; }

	public IPosAT TeleportPos { get; set; }

	public IGravityFlipTeleportConfigT GravityConfig { get; set; }

	public byte NullMask { get; set; }

	public ITeleportComponentT()
	{
		Disabled = false;
		TeleporterId = 0;
		TeleportPos = null;
		GravityConfig = null;
		NullMask = 0;
	}
}
