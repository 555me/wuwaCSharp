using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class TSystemVarVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSystemVar)typeId switch
		{
			TSystemVar.IBvbAdjustPosPreference => IBvbAdjustPosPreferenceVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbCurRound => IBvbCurRoundVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbDungeonStage => IBvbDungeonStageVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbFetchHandCard => IBvbFetchHandCardVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbGetBoardCard => IBvbGetBoardCardVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbGetCardChangeUse => IBvbGetCardChangeUseVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbGetCardEvolvedUse => IBvbGetCardEvolvedUseVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbGetCardPos => IBvbGetCardPosVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbMaxBoardCardCount => IBvbMaxBoardCardCountVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbMaxRound => IBvbMaxRoundVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbNpcCardNum => IBvbNpcCardNumVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbNpcCurBoardCardCount => IBvbNpcCurBoardCardCountVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbNpcCurEnergy => IBvbNpcCurEnergyVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbNpcHp => IBvbNpcHpVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbNpcHpValue => IBvbNpcHpValueVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbNpcScore => IBvbNpcScoreVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbPlayerHp => IBvbPlayerHpVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbPlayerHpValue => IBvbPlayerHpValueVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbPlayerScore => IBvbPlayerScoreVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbRemainEvolveTimeThisTurn => IBvbRemainEvolveTimeThisTurnVerify.Verify(verifier, tablePos), 
			TSystemVar.ICommonHostToTargetDistance => ICommonHostToTargetDistanceVerify.Verify(verifier, tablePos), 
			TSystemVar.ICommonHotFixVar => ICommonHotFixVarVerify.Verify(verifier, tablePos), 
			TSystemVar.IQuestBranchPageId => IQuestBranchPageIdVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbCustomSystemVarInt => IBvbCustomSystemVarIntVerify.Verify(verifier, tablePos), 
			TSystemVar.IBvbCustomSystemVarFloat => IBvbCustomSystemVarFloatVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
