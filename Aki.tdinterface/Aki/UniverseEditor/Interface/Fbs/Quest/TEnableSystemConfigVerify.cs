using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TEnableSystemConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEnableSystemConfig)typeId switch
		{
			TEnableSystemConfig.IDarkTideSystemConfig => IDarkTideSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.IFlagChallengeSystemConfig => IFlagChallengeSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.IFlipperSystemConfig => IFlipperSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.IGameDifficultySystemConfig => IGameDifficultySystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.IGradingSystemConfig => IGradingSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.IKuroSimpleCombatKillMonsterSystemConfig => IKuroSimpleCombatKillMonsterSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.IKurotatoSystemConfig => IKurotatoSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.ILinkSystemConfig => ILinkSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.IMotorFightSystemConfig => IMotorFightSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.IMotorRacingSystemConfig => IMotorRacingSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.INightmareSettlementSystemConfig => INightmareSettlementSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.IRogueTowerTrialSystemConfig => IRogueTowerTrialSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.IRoleTowerSystemConfig => IRoleTowerSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.ISurvivorsRougeSystemConfig => ISurvivorsRougeSystemConfigVerify.Verify(verifier, tablePos), 
			TEnableSystemConfig.ITrapDefenseSystemConfig => ITrapDefenseSystemConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
