namespace Aki.UniverseEditor.Interface.Fbs.Common;

public enum EBvbEventName : byte
{
	AIEvolution,
	AIDeploy,
	AIChange,
	AIRecycle,
	AIRearrange,
	AISwap,
	AIDiscard,
	AIGetBestDeploy,
	AIGetBestRearrange,
	AIGetBestSwap,
	AIGetBestReplace,
	AiDiscardForEnergyAndAct,
	AITurnEnd,
	StartAI,
	StartBattle,
	EnableHatred,
	StartRound,
	BurnBuffTimeUp,
	WaitForGameBegin,
	PlayerTurnStart,
	PlayerTurnEnd,
	AIBattleWin,
	PlayerBattleWin,
	SelectCardsEnd
}
