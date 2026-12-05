namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum EExecBattleActionType : byte
{
	SetBattleTags,
	SendBattleEvents,
	SendBattleEventsForMonsterSummon,
	SetMonsterMoveTarget,
	ExitMonsterMoveTarget,
	SetMonsterMoveWithSpline,
	ExitMonsterMoveWithSpline,
	AssistCharacterMoveToPoint,
	AssistCharacterStopMoveToPoint
}
