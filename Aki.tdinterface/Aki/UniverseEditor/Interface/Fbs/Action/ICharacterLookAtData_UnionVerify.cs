using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICharacterLookAtData_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICharacterLookAtData_Union)typeId switch
		{
			ICharacterLookAtData_Union.ICharacterLookAtData => ICharacterLookAtDataVerify.Verify(verifier, tablePos), 
			ICharacterLookAtData_Union.ICharacterLookAtEmptyData => ICharacterLookAtEmptyDataVerify.Verify(verifier, tablePos), 
			ICharacterLookAtData_Union.ICharacterLookAtEntityData => ICharacterLookAtEntityDataVerify.Verify(verifier, tablePos), 
			ICharacterLookAtData_Union.ICharacterLookAtPositionData => ICharacterLookAtPositionDataVerify.Verify(verifier, tablePos), 
			ICharacterLookAtData_Union.ICharacterLookAtPlayerData => ICharacterLookAtPlayerDataVerify.Verify(verifier, tablePos), 
			ICharacterLookAtData_Union.ICharacterLookAtUnlockData => ICharacterLookAtUnlockDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
