namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFaceExpressionT
{
	public int ActorIndex { get; set; }

	public TActorFaceExpressionUnion FaceExpression { get; set; }

	public IActorFaceExpressionT()
	{
		ActorIndex = 0;
		FaceExpression = null;
	}
}
