namespace Aki.UniverseEditor.Interface.Fbs.Common;

public enum IBvbEventData_Union : byte
{
	NONE,
	IBvbEventData,
	IBvbAiEvolutionData,
	IBvbAiDeployData,
	IBvbAiChangeData,
	IBvbAiRecycleData,
	IBvbAiRearrangeData,
	IBvbAiSwapData,
	IBvbAiDiscardData,
	IBvbAiGetBestDeployData,
	IBvbAiGetBestRearrangeData,
	IBvbAiGetBestSwapData,
	IBvbAiGetBestReplaceData,
	IBvbAiDiscardForEnergyAndActData,
	IBvbAiTurnEndData,
	IBvbStartAiData,
	IBvbStartBattleData,
	IBvbEnableHatredData,
	IBvbStartRoundData,
	IBvbBurnBuffTimeUpData,
	IBvbWaitForGameBeginData,
	IBvbPlayerTurnStartData,
	IBvbPlayerTurnEndData,
	IBvbAiBattleWinData,
	IBvbPlayerBattleWinData,
	IBvbSelectCardsEndData
}
