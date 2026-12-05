namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public enum IBtNode_Union : byte
{
	NONE,
	IBtNode,
	IStartBtNode,
	IQuestSucceedBtNode,
	IQuestFailedBtNode,
	IAlwaysTrueBtNode,
	IAlwaysFalseBtNode,
	IRepeaterBtNode,
	ILogicBtNode,
	ISequenceBtNode,
	ISelectBtNode,
	IParallelSelectBtNode,
	IConditionSelectorBtNode,
	IConditionBtNode,
	IChildQuestBtNode,
	IActionBtNode,
	IActionWithResultBtNode
}
