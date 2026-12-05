using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TDynamicSettlementConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TDynamicSettlementConfig)typeId switch
		{
			TDynamicSettlementConfig.IBattleSettlement => IBattleSettlementVerify.Verify(verifier, tablePos), 
			TDynamicSettlementConfig.ISoaringChallengeSettlement => ISoaringChallengeSettlementVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
