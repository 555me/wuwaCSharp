using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IJigsawCompleteCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IJigsawCompleteCondition_Union)typeId switch
		{
			IJigsawCompleteCondition_Union.IJigsawCompleteCondition => IJigsawCompleteConditionVerify.Verify(verifier, tablePos), 
			IJigsawCompleteCondition_Union.IActivateAllCorrectPiece => IActivateAllCorrectPieceVerify.Verify(verifier, tablePos), 
			IJigsawCompleteCondition_Union.IPutInTheSpecifiedPiece => IPutInTheSpecifiedPieceVerify.Verify(verifier, tablePos), 
			IJigsawCompleteCondition_Union.IActiveRenjuPiece => IActiveRenjuPieceVerify.Verify(verifier, tablePos), 
			IJigsawCompleteCondition_Union.IActivateSpecifiedPiece => IActivateSpecifiedPieceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
