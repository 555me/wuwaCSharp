using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TActorLookAtDataVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TActorLookAtData)typeId switch
		{
			TActorLookAtData.IActorLookAtEmptyData => IActorLookAtEmptyDataVerify.Verify(verifier, tablePos), 
			TActorLookAtData.IActorLookAtEntityData => IActorLookAtEntityDataVerify.Verify(verifier, tablePos), 
			TActorLookAtData.IActorLookAtOtherActor => IActorLookAtOtherActorVerify.Verify(verifier, tablePos), 
			TActorLookAtData.IActorLookAtPlayerData => IActorLookAtPlayerDataVerify.Verify(verifier, tablePos), 
			TActorLookAtData.IActorLookAtPositionData => IActorLookAtPositionDataVerify.Verify(verifier, tablePos), 
			TActorLookAtData.IActorLookAtTalkerData => IActorLookAtTalkerDataVerify.Verify(verifier, tablePos), 
			TActorLookAtData.IActorLookAtUnLock => IActorLookAtUnLockVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
