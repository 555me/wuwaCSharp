namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum TExecBattleOption : byte
{
	NONE,
	IExitMonsterMoveTarget,
	IExitMonsterMoveWithSpline,
	ISendBattleEvents,
	ISendBattleEventsForMonsterSummon,
	ISetBattleTags,
	ISetMonsterMoveTarget,
	ISetMonsterMoveWithSpline
}
