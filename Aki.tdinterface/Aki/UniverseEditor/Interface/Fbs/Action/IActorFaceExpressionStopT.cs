namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFaceExpressionStopT
{
	public EActorFaceExpressionType Type { get; set; }

	public float DelayTime { get; set; }

	public byte NullMask { get; set; }

	public IActorFaceExpressionStopT()
	{
		Type = EActorFaceExpressionType.Play;
		DelayTime = 0f;
		NullMask = 0;
	}
}
