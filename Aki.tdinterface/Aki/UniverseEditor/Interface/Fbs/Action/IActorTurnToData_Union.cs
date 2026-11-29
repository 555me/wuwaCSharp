namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IActorTurnToData_Union : byte
{
	NONE,
	IActorTurnToData,
	IActorTurnToTalkerData,
	IActorTurnToEmptyData,
	IActorTurnToEntityData,
	IActorTurnToPositionData,
	IActorTurnToPlayerData
}
