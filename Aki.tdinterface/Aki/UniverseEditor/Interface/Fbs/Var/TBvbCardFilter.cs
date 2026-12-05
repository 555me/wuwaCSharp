namespace Aki.UniverseEditor.Interface.Fbs.Var;

public enum TBvbCardFilter : byte
{
	NONE,
	IBvbCardFilterCheckHasBattleFactor,
	IBvbCardFilterCheckHasOptimalFactor,
	IBvbCardFilterCheckIsCapableToEvolve,
	IBvbCardFilterCheckIsCore,
	IBvbCardFilterCompareActiveSkillTag,
	IBvbCardFilterCompareCardType,
	IBvbCardFilterCompareCost
}
