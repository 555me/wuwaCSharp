namespace Aki.UniverseEditor.Interface.Fbs.Var;

public enum ISystemVarBase_Union : byte
{
	NONE,
	ISystemVarBase,
	IBvbFetchHandCard,
	IBvbGetBoardCard,
	IBvbGetCardPos,
	IBvbGetCardChangeUse,
	IBvbGetCardEvolvedUse,
	IBvbAdjustPosPreference,
	IBvbCurRound,
	IBvbRemainEvolveTimeThisTurn,
	IBvbMaxRound,
	IBvbNpcCardNum,
	IBvbNpcCurEnergy,
	IBvbNpcScore,
	IBvbPlayerScore,
	IBvbPlayerHp,
	IBvbNpcHp,
	IBvbPlayerHpValue,
	IBvbNpcHpValue,
	IBvbNpcCurBoardCardCount,
	IBvbMaxBoardCardCount,
	IBvbDungeonStage,
	IBvbCustomSystemVarInt,
	IBvbCustomSystemVarFloat,
	IQuestBranchPageId,
	ICommonHotFixVar,
	ICommonHostToTargetDistance
}
