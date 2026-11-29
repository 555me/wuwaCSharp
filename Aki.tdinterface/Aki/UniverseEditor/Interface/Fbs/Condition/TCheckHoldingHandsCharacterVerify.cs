using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TCheckHoldingHandsCharacterVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCheckHoldingHandsCharacter)typeId switch
		{
			TCheckHoldingHandsCharacter.ICheckIsEntityHoldingHands => ICheckIsEntityHoldingHandsVerify.Verify(verifier, tablePos), 
			TCheckHoldingHandsCharacter.ICheckIsPlayerHoldingHands => ICheckIsPlayerHoldingHandsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
