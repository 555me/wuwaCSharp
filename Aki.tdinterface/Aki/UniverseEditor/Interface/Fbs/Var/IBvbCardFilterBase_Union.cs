namespace Aki.UniverseEditor.Interface.Fbs.Var;

public enum IBvbCardFilterBase_Union : byte
{
	NONE,
	IBvbCardFilterBase,
	IBvbCardFilterCompareCost,
	IBvbCardFilterCompareCardType,
	IBvbCardFilterCheckIsCore,
	IBvbCardFilterCompareActiveSkillTag,
	IBvbCardFilterCheckHasBattleFactor,
	IBvbCardFilterCheckHasOptimalFactor,
	IBvbCardFilterCheckIsCapableToEvolve
}
