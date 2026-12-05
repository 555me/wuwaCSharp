using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ICheckHoldingHandsCharacterType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckHoldingHandsCharacterType_Union)typeId switch
		{
			ICheckHoldingHandsCharacterType_Union.ICheckHoldingHandsCharacterType => ICheckHoldingHandsCharacterTypeVerify.Verify(verifier, tablePos), 
			ICheckHoldingHandsCharacterType_Union.ICheckIsPlayerHoldingHands => ICheckIsPlayerHoldingHandsVerify.Verify(verifier, tablePos), 
			ICheckHoldingHandsCharacterType_Union.ICheckIsEntityHoldingHands => ICheckIsEntityHoldingHandsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
