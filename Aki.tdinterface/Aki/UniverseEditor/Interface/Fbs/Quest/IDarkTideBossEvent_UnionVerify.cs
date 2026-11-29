using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IDarkTideBossEvent_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDarkTideBossEvent_Union)typeId switch
		{
			IDarkTideBossEvent_Union.IDarkTideBossEvent => IDarkTideBossEventVerify.Verify(verifier, tablePos), 
			IDarkTideBossEvent_Union.IDarkTideXinjilemuChaseBossEvent => IDarkTideXinjilemuChaseBossEventVerify.Verify(verifier, tablePos), 
			IDarkTideBossEvent_Union.IDarkTideHecatePollutionBossEvent => IDarkTideHecatePollutionBossEventVerify.Verify(verifier, tablePos), 
			IDarkTideBossEvent_Union.IDarkTideHaiweixiaArenaBossEvent => IDarkTideHaiweixiaArenaBossEventVerify.Verify(verifier, tablePos), 
			IDarkTideBossEvent_Union.IDarkTideWyvernPositionBossEvent => IDarkTideWyvernPositionBossEventVerify.Verify(verifier, tablePos), 
			IDarkTideBossEvent_Union.IDarkTideChonglouTrialBossEvent => IDarkTideChonglouTrialBossEventVerify.Verify(verifier, tablePos), 
			IDarkTideBossEvent_Union.IDarkTideMechaAssemblyBossEvent => IDarkTideMechaAssemblyBossEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
