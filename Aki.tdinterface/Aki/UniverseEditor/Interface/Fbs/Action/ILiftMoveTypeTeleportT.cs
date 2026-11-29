namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiftMoveTypeTeleportT
{
	public ELiftMoveType Type { get; set; }

	public float StartTeleportOffsetDistance { get; set; }

	public float EndTeleportOffsetDistance { get; set; }

	public bool SendTeleportEvent { get; set; }

	public float TeleportStartEventOffsetDistance { get; set; }

	public ILiftMoveTypeTeleportT()
	{
		Type = ELiftMoveType.Default;
		StartTeleportOffsetDistance = 0f;
		EndTeleportOffsetDistance = 0f;
		SendTeleportEvent = false;
		TeleportStartEventOffsetDistance = 0f;
	}
}
