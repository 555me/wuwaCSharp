using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IActorFaceExpressionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IActorFaceExpressionType_Union)typeId switch
		{
			IActorFaceExpressionType_Union.IActorFaceExpressionType => IActorFaceExpressionTypeVerify.Verify(verifier, tablePos), 
			IActorFaceExpressionType_Union.IActorFaceExpressionPlay => IActorFaceExpressionPlayVerify.Verify(verifier, tablePos), 
			IActorFaceExpressionType_Union.IActorFaceExpressionStop => IActorFaceExpressionStopVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
