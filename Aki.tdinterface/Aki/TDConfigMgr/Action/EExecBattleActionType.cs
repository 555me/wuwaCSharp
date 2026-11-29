using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EExecBattleActionType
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
