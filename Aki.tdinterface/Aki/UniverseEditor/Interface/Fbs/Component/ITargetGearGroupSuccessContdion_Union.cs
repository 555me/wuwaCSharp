namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum ITargetGearGroupSuccessContdion_Union : byte
{
	NONE,
	ITargetGearGroupSuccessContdion,
	ISuccessConditionSameSpecificState,
	ISuccessConditionSameArbitraryState,
	ISuccessConditionCountDownState,
	ISuccessConditionSpecificTargetState
}
