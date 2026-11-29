using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IAssistCharacterMoveType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAssistCharacterMoveType_Union)typeId switch
		{
			IAssistCharacterMoveType_Union.IAssistCharacterMoveType => IAssistCharacterMoveTypeVerify.Verify(verifier, tablePos), 
			IAssistCharacterMoveType_Union.IAssistCharacterNavigationMove => IAssistCharacterNavigationMoveVerify.Verify(verifier, tablePos), 
			IAssistCharacterMoveType_Union.IAssistCharacterSplineMove => IAssistCharacterSplineMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
