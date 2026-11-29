namespace CSharpScript.Game.LevelFlow;

public enum ELevelFlowNodeState
{
	Idle,
	WaitingCondition,
	RunningAction,
	Success,
	Failure
}
