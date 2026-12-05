namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFaceExpressionPlayT
{
	public EActorFaceExpressionType Type { get; set; }

	public int FaceExpressionId { get; set; }

	public float DelayTime { get; set; }

	public byte NullMask { get; set; }

	public IActorFaceExpressionPlayT()
	{
		Type = EActorFaceExpressionType.Play;
		FaceExpressionId = 0;
		DelayTime = 0f;
		NullMask = 0;
	}
}
