using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDynamicSettlementConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDynamicSettlementConfig_Union)typeId switch
		{
			IDynamicSettlementConfig_Union.IDynamicSettlementConfig => IDynamicSettlementConfigVerify.Verify(verifier, tablePos), 
			IDynamicSettlementConfig_Union.IBattleSettlement => IBattleSettlementVerify.Verify(verifier, tablePos), 
			IDynamicSettlementConfig_Union.ISoaringChallengeSettlement => ISoaringChallengeSettlementVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
