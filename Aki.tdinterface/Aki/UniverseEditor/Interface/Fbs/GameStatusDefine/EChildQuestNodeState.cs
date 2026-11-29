namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public enum EChildQuestNodeState : byte
{
	Inactive,
	EnteringNode,
	StartingAction,
	Running,
	CompletedButActionFailed,
	Completed,
	Failed
}
