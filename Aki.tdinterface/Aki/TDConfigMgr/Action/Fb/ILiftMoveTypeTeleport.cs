using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiftMoveTypeTeleport : ILiftMoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiftMoveTypeTeleport Instance;

	public override ELiftMoveType Type => (ELiftMoveType)Instance.Type;

	public virtual float StartTeleportOffsetDistance => Instance.StartTeleportOffsetDistance;

	public virtual float EndTeleportOffsetDistance => Instance.EndTeleportOffsetDistance;

	public virtual bool SendTeleportEvent => Instance.SendTeleportEvent;

	public virtual float TeleportStartEventOffsetDistance => Instance.TeleportStartEventOffsetDistance;

	public static ILiftMoveTypeTeleport Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiftMoveTypeTeleport? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiftMoveTypeTeleport
		{
			Instance = instance.Value
		};
	}
}
