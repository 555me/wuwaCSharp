namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorLookAtT
{
	public int ActorIndex { get; set; }

	public TActorLookAtDataUnion Target { get; set; }

	public float DelayTime { get; set; }

	public float LookAtSpeedRate { get; set; }

	public byte NullMask { get; set; }

	public IActorLookAtT()
	{
		ActorIndex = 0;
		Target = null;
		DelayTime = 0f;
		LookAtSpeedRate = 0f;
		NullMask = 0;
	}
}
