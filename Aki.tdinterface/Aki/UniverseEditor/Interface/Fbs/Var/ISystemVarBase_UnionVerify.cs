using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class ISystemVarBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISystemVarBase_Union)typeId switch
		{
			ISystemVarBase_Union.ISystemVarBase => ISystemVarBaseVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbFetchHandCard => IBvbFetchHandCardVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbGetBoardCard => IBvbGetBoardCardVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbGetCardPos => IBvbGetCardPosVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbGetCardChangeUse => IBvbGetCardChangeUseVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbGetCardEvolvedUse => IBvbGetCardEvolvedUseVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbAdjustPosPreference => IBvbAdjustPosPreferenceVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbCurRound => IBvbCurRoundVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbRemainEvolveTimeThisTurn => IBvbRemainEvolveTimeThisTurnVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbMaxRound => IBvbMaxRoundVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbNpcCardNum => IBvbNpcCardNumVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbNpcCurEnergy => IBvbNpcCurEnergyVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbNpcScore => IBvbNpcScoreVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbPlayerScore => IBvbPlayerScoreVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbPlayerHp => IBvbPlayerHpVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbNpcHp => IBvbNpcHpVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbPlayerHpValue => IBvbPlayerHpValueVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbNpcHpValue => IBvbNpcHpValueVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbNpcCurBoardCardCount => IBvbNpcCurBoardCardCountVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbMaxBoardCardCount => IBvbMaxBoardCardCountVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbDungeonStage => IBvbDungeonStageVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbCustomSystemVarInt => IBvbCustomSystemVarIntVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IBvbCustomSystemVarFloat => IBvbCustomSystemVarFloatVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.IQuestBranchPageId => IQuestBranchPageIdVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.ICommonHotFixVar => ICommonHotFixVarVerify.Verify(verifier, tablePos), 
			ISystemVarBase_Union.ICommonHostToTargetDistance => ICommonHostToTargetDistanceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
