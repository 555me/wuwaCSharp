namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum TExecBattleOption : byte
{
	NONE,
	IAiAssistCharacterMoveToPoint,
	IAiAssistCharacterStopMoveToPoint,
	IExitMonsterMoveTarget,
	IExitMonsterMoveWithSpline,
	ISendBattleEvents,
	ISendBattleEventsForMonsterSummon,
	ISetBattleTags,
	ISetMonsterMoveTarget,
	ISetMonsterMoveWithSpline
}
