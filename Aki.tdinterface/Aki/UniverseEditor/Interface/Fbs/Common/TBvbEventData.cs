namespace Aki.UniverseEditor.Interface.Fbs.Common;

public enum TBvbEventData : byte
{
	NONE,
	IBvbAiBattleWinData,
	IBvbAiChangeData,
	IBvbAiDeployData,
	IBvbAiDiscardData,
	IBvbAiDiscardForEnergyAndActData,
	IBvbAiEvolutionData,
	IBvbAiGetBestDeployData,
	IBvbAiGetBestRearrangeData,
	IBvbAiGetBestReplaceData,
	IBvbAiGetBestSwapData,
	IBvbAiRearrangeData,
	IBvbAiRecycleData,
	IBvbAiSwapData,
	IBvbAiTurnEndData,
	IBvbBurnBuffTimeUpData,
	IBvbEnableHatredData,
	IBvbPlayerBattleWinData,
	IBvbPlayerTurnEndData,
	IBvbPlayerTurnStartData,
	IBvbSelectCardsEndData,
	IBvbStartAiData,
	IBvbStartBattleData,
	IBvbStartRoundData,
	IBvbWaitForGameBeginData
}
