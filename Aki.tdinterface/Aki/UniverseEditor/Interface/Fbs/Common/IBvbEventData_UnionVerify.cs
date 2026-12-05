using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IBvbEventData_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBvbEventData_Union)typeId switch
		{
			IBvbEventData_Union.IBvbEventData => IBvbEventDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiEvolutionData => IBvbAiEvolutionDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiDeployData => IBvbAiDeployDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiChangeData => IBvbAiChangeDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiRecycleData => IBvbAiRecycleDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiRearrangeData => IBvbAiRearrangeDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiSwapData => IBvbAiSwapDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiDiscardData => IBvbAiDiscardDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiGetBestDeployData => IBvbAiGetBestDeployDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiGetBestRearrangeData => IBvbAiGetBestRearrangeDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiGetBestSwapData => IBvbAiGetBestSwapDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiGetBestReplaceData => IBvbAiGetBestReplaceDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiDiscardForEnergyAndActData => IBvbAiDiscardForEnergyAndActDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiTurnEndData => IBvbAiTurnEndDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbStartAiData => IBvbStartAiDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbStartBattleData => IBvbStartBattleDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbEnableHatredData => IBvbEnableHatredDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbStartRoundData => IBvbStartRoundDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbBurnBuffTimeUpData => IBvbBurnBuffTimeUpDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbWaitForGameBeginData => IBvbWaitForGameBeginDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbPlayerTurnStartData => IBvbPlayerTurnStartDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbPlayerTurnEndData => IBvbPlayerTurnEndDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbAiBattleWinData => IBvbAiBattleWinDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbPlayerBattleWinData => IBvbPlayerBattleWinDataVerify.Verify(verifier, tablePos), 
			IBvbEventData_Union.IBvbSelectCardsEndData => IBvbSelectCardsEndDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
