namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum ITargetGearGroupFailureCondition_Union : byte
{
	NONE,
	ITargetGearGroupFailureCondition,
	IFailureConditionArbitraryState,
	IFailureConditionSequentialState,
	IFailureConditionHitTargetEntity
}
