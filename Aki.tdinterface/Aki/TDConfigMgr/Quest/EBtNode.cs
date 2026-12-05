using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Quest;

[EnumExtensions]
public enum EBtNode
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
