namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public enum TBtNode : byte
{
	NONE,
	IActionBtNode,
	IActionWithResultBtNode,
	IAlwaysFalseBtNode,
	IAlwaysTrueBtNode,
	IChildQuestBtNode,
	IConditionBtNode,
	IConditionSelectorBtNode,
	IParallelSelectBtNode,
	IQuestFailedBtNode,
	IQuestSucceedBtNode,
	IRepeaterBtNode,
	ISelectBtNode,
	ISequenceBtNode,
	IStartBtNode
}
