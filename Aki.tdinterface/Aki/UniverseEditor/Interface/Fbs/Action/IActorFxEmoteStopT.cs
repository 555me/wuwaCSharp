namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFxEmoteStopT
{
	public EActorFxEmoteType Type { get; set; }

	public TActorFxEmoteStopSubTypeUnion StopType { get; set; }

	public float DelayTime { get; set; }

	public byte NullMask { get; set; }

	public IActorFxEmoteStopT()
	{
		Type = EActorFxEmoteType.Play;
		StopType = null;
		DelayTime = 0f;
		NullMask = 0;
	}
}
