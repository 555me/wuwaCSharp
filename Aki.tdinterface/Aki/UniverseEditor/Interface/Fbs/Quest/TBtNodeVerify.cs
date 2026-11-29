using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TBtNodeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TBtNode)typeId switch
		{
			TBtNode.IActionBtNode => IActionBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.IActionWithResultBtNode => IActionWithResultBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.IAlwaysFalseBtNode => IAlwaysFalseBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.IAlwaysTrueBtNode => IAlwaysTrueBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.IChildQuestBtNode => IChildQuestBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.IConditionBtNode => IConditionBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.IConditionSelectorBtNode => IConditionSelectorBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.IParallelSelectBtNode => IParallelSelectBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.IQuestFailedBtNode => IQuestFailedBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.IQuestSucceedBtNode => IQuestSucceedBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.IRepeaterBtNode => IRepeaterBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.ISelectBtNode => ISelectBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.ISequenceBtNode => ISequenceBtNodeVerify.Verify(verifier, tablePos), 
			TBtNode.IStartBtNode => IStartBtNodeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
