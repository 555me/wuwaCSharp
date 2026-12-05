using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class TeleportComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public int TeleporterId;

	public PosA TeleportPos;

	public IGravityFlipTeleportConfig? GravityConfig;
}
