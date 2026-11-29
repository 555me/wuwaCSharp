namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorTurnToT
{
	public int ActorIndex { get; set; }

	public TActorTurnToDataUnion Target { get; set; }

	public float DelayTime { get; set; }

	public bool UseLookAtForSmallAngle { get; set; }

	public bool UpdatePosCache { get; set; }

	public byte NullMask { get; set; }

	public IActorTurnToT()
	{
		ActorIndex = 0;
		Target = null;
		DelayTime = 0f;
		UseLookAtForSmallAngle = false;
		UpdatePosCache = false;
		NullMask = 0;
	}
}
