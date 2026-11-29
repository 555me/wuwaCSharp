namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IExecBattleActionType_Union : byte
{
	NONE,
	IExecBattleActionType,
	ISetBattleTags,
	ISendBattleEvents,
	ISendBattleEventsForMonsterSummon,
	ISetMonsterMoveTarget,
	IExitMonsterMoveTarget,
	ISetMonsterMoveWithSpline,
	IExitMonsterMoveWithSpline,
	IAiAssistCharacterMoveToPoint,
	IAiAssistCharacterStopMoveToPoint
}
