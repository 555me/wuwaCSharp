using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IResurrectionComponentT
{
	public bool Disabled { get; set; }

	public IPosAT TeleportPos { get; set; }

	public TTriggerShapeUnion TriggerShape { get; set; }

	public EReviveType ReviveId { get; set; }

	public IGravityFlipTeleportConfigT GravityConfig { get; set; }

	public byte NullMask { get; set; }

	public IResurrectionComponentT()
	{
		Disabled = false;
		TeleportPos = null;
		TriggerShape = null;
		ReviveId = EReviveType.None;
		GravityConfig = null;
		NullMask = 0;
	}
}
