using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TActorFaceExpressionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TActorFaceExpression)typeId switch
		{
			TActorFaceExpression.IActorFaceExpressionPlay => IActorFaceExpressionPlayVerify.Verify(verifier, tablePos), 
			TActorFaceExpression.IActorFaceExpressionStop => IActorFaceExpressionStopVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
