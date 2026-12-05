using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TDarkTideBossEventVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TDarkTideBossEvent)typeId switch
		{
			TDarkTideBossEvent.IDarkTideChonglouTrialBossEvent => IDarkTideChonglouTrialBossEventVerify.Verify(verifier, tablePos), 
			TDarkTideBossEvent.IDarkTideHaiweixiaArenaBossEvent => IDarkTideHaiweixiaArenaBossEventVerify.Verify(verifier, tablePos), 
			TDarkTideBossEvent.IDarkTideHecatePollutionBossEvent => IDarkTideHecatePollutionBossEventVerify.Verify(verifier, tablePos), 
			TDarkTideBossEvent.IDarkTideMechaAssemblyBossEvent => IDarkTideMechaAssemblyBossEventVerify.Verify(verifier, tablePos), 
			TDarkTideBossEvent.IDarkTideWyvernPositionBossEvent => IDarkTideWyvernPositionBossEventVerify.Verify(verifier, tablePos), 
			TDarkTideBossEvent.IDarkTideXinjilemuChaseBossEvent => IDarkTideXinjilemuChaseBossEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
