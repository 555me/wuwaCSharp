using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TAssistCharacterMoveTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAssistCharacterMoveType)typeId switch
		{
			TAssistCharacterMoveType.IAssistCharacterNavigationMove => IAssistCharacterNavigationMoveVerify.Verify(verifier, tablePos), 
			TAssistCharacterMoveType.IAssistCharacterSplineMove => IAssistCharacterSplineMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
