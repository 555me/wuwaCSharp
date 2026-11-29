namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public enum TLeafBtNode : byte
{
	NONE,
	IActionBtNode,
	IActionWithResultBtNode,
	IChildQuestBtNode,
	IConditionBtNode,
	IQuestFailedBtNode,
	IQuestSucceedBtNode,
	IStartBtNode,
	IAlwaysTrueBtNode,
	IAlwaysFalseBtNode,
	IRepeaterBtNode
}
