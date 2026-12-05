using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TCharacterLookAtDataVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCharacterLookAtData)typeId switch
		{
			TCharacterLookAtData.ICharacterLookAtEmptyData => ICharacterLookAtEmptyDataVerify.Verify(verifier, tablePos), 
			TCharacterLookAtData.ICharacterLookAtEntityData => ICharacterLookAtEntityDataVerify.Verify(verifier, tablePos), 
			TCharacterLookAtData.ICharacterLookAtPlayerData => ICharacterLookAtPlayerDataVerify.Verify(verifier, tablePos), 
			TCharacterLookAtData.ICharacterLookAtPositionData => ICharacterLookAtPositionDataVerify.Verify(verifier, tablePos), 
			TCharacterLookAtData.ICharacterLookAtUnlockData => ICharacterLookAtUnlockDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
