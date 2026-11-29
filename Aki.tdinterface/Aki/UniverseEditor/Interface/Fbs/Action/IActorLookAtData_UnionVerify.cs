using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IActorLookAtData_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IActorLookAtData_Union)typeId switch
		{
			IActorLookAtData_Union.IActorLookAtData => IActorLookAtDataVerify.Verify(verifier, tablePos), 
			IActorLookAtData_Union.IActorLookAtLockable => IActorLookAtLockableVerify.Verify(verifier, tablePos), 
			IActorLookAtData_Union.IActorLookAtTalkerData => IActorLookAtTalkerDataVerify.Verify(verifier, tablePos), 
			IActorLookAtData_Union.IActorLookAtEmptyData => IActorLookAtEmptyDataVerify.Verify(verifier, tablePos), 
			IActorLookAtData_Union.IActorLookAtEntityData => IActorLookAtEntityDataVerify.Verify(verifier, tablePos), 
			IActorLookAtData_Union.IActorLookAtPositionData => IActorLookAtPositionDataVerify.Verify(verifier, tablePos), 
			IActorLookAtData_Union.IActorLookAtPlayerData => IActorLookAtPlayerDataVerify.Verify(verifier, tablePos), 
			IActorLookAtData_Union.IActorLookAtOtherActor => IActorLookAtOtherActorVerify.Verify(verifier, tablePos), 
			IActorLookAtData_Union.IActorLookAtUnLock => IActorLookAtUnLockVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
