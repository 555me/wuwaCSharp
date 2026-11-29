namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public enum EBtNode : byte
{
	Start,
	QuestSucceed,
	QuestFailed,
	AlwaysTrue,
	AlwaysFalse,
	Repeater,
	Sequence,
	Select,
	ParallelSelect,
	Condition,
	ConditionSelector,
	ChildQuest,
	Action,
	ActionWithResult
}
