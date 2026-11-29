namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum TTargetGearGroupFailureCondition : byte
{
	NONE,
	IFailureConditionArbitraryState,
	IFailureConditionHitTargetEntity,
	IFailureConditionSequentialState
}
