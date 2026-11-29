namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEntityTurnToT
{
	public int EntityId { get; set; }

	public TActorTurnToDataUnion Target { get; set; }

	public bool UseLookAtForSmallAngle { get; set; }

	public byte NullMask { get; set; }

	public IEntityTurnToT()
	{
		EntityId = 0;
		Target = null;
		UseLookAtForSmallAngle = false;
		NullMask = 0;
	}
}
