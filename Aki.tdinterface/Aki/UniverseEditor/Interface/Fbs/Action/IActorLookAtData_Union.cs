namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IActorLookAtData_Union : byte
{
	NONE,
	IActorLookAtData,
	IActorLookAtLockable,
	IActorLookAtTalkerData,
	IActorLookAtEmptyData,
	IActorLookAtEntityData,
	IActorLookAtPositionData,
	IActorLookAtPlayerData,
	IActorLookAtOtherActor,
	IActorLookAtUnLock
}
