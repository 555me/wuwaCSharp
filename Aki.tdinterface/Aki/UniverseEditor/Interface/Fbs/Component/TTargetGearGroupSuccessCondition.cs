namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum TTargetGearGroupSuccessCondition : byte
{
	NONE,
	ISuccessConditionCountDownState,
	ISuccessConditionSameArbitraryState,
	ISuccessConditionSameSpecificState,
	ISuccessConditionSpecificTargetState
}
