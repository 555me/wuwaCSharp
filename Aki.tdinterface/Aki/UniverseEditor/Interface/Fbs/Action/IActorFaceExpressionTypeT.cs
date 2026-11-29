namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFaceExpressionTypeT
{
	public EActorFaceExpressionType Type { get; set; }

	public IActorFaceExpressionTypeT()
	{
		Type = EActorFaceExpressionType.Play;
	}
}
