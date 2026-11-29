using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IEnableSystemConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEnableSystemConfig_Union)typeId switch
		{
			IEnableSystemConfig_Union.IEnableSystemConfig => IEnableSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.IGradingSystemConfig => IGradingSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.ITrapDefenseSystemConfig => ITrapDefenseSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.IGameDifficultySystemConfig => IGameDifficultySystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.ISurvivorsRougeSystemConfig => ISurvivorsRougeSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.IKurotatoSystemConfig => IKurotatoSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.IRoleTowerSystemConfig => IRoleTowerSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.ILinkSystemConfig => ILinkSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.IMotorRacingSystemConfig => IMotorRacingSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.INightmareSettlementSystemConfig => INightmareSettlementSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.IMotorFightSystemConfig => IMotorFightSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.IFlagChallengeSystemConfig => IFlagChallengeSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.IFlipperSystemConfig => IFlipperSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.IRogueTowerTrialSystemConfig => IRogueTowerTrialSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.IKuroSimpleCombatKillMonsterSystemConfig => IKuroSimpleCombatKillMonsterSystemConfigVerify.Verify(verifier, tablePos), 
			IEnableSystemConfig_Union.IDarkTideSystemConfig => IDarkTideSystemConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
