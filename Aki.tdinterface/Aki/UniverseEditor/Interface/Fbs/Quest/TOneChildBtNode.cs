namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public enum TOneChildBtNode : byte
{
	NONE,
	IAlwaysFalseBtNode,
	IAlwaysTrueBtNode,
	IRepeaterBtNode,
	IStartBtNode,
	IQuestSucceedBtNode,
	IQuestFailedBtNode,
	IConditionBtNode,
	IChildQuestBtNode,
	IActionBtNode,
	IActionWithResultBtNode
}
