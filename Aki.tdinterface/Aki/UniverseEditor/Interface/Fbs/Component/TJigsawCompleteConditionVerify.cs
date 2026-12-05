using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TJigsawCompleteConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TJigsawCompleteCondition)typeId switch
		{
			TJigsawCompleteCondition.IActivateAllCorrectPiece => IActivateAllCorrectPieceVerify.Verify(verifier, tablePos), 
			TJigsawCompleteCondition.IActivateSpecifiedPiece => IActivateSpecifiedPieceVerify.Verify(verifier, tablePos), 
			TJigsawCompleteCondition.IActiveRenjuPiece => IActiveRenjuPieceVerify.Verify(verifier, tablePos), 
			TJigsawCompleteCondition.IPutInTheSpecifiedPiece => IPutInTheSpecifiedPieceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
