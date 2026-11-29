using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TBvbEventDataVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TBvbEventData)typeId switch
		{
			TBvbEventData.IBvbAiBattleWinData => IBvbAiBattleWinDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiChangeData => IBvbAiChangeDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiDeployData => IBvbAiDeployDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiDiscardData => IBvbAiDiscardDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiDiscardForEnergyAndActData => IBvbAiDiscardForEnergyAndActDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiEvolutionData => IBvbAiEvolutionDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiGetBestDeployData => IBvbAiGetBestDeployDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiGetBestRearrangeData => IBvbAiGetBestRearrangeDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiGetBestReplaceData => IBvbAiGetBestReplaceDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiGetBestSwapData => IBvbAiGetBestSwapDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiRearrangeData => IBvbAiRearrangeDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiRecycleData => IBvbAiRecycleDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiSwapData => IBvbAiSwapDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbAiTurnEndData => IBvbAiTurnEndDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbBurnBuffTimeUpData => IBvbBurnBuffTimeUpDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbEnableHatredData => IBvbEnableHatredDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbPlayerBattleWinData => IBvbPlayerBattleWinDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbPlayerTurnEndData => IBvbPlayerTurnEndDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbPlayerTurnStartData => IBvbPlayerTurnStartDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbSelectCardsEndData => IBvbSelectCardsEndDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbStartAiData => IBvbStartAiDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbStartBattleData => IBvbStartBattleDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbStartRoundData => IBvbStartRoundDataVerify.Verify(verifier, tablePos), 
			TBvbEventData.IBvbWaitForGameBeginData => IBvbWaitForGameBeginDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
