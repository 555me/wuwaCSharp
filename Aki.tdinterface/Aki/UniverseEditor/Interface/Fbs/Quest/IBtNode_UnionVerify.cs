using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IBtNode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBtNode_Union)typeId switch
		{
			IBtNode_Union.IBtNode => IBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.IStartBtNode => IStartBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.IQuestSucceedBtNode => IQuestSucceedBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.IQuestFailedBtNode => IQuestFailedBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.IAlwaysTrueBtNode => IAlwaysTrueBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.IAlwaysFalseBtNode => IAlwaysFalseBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.IRepeaterBtNode => IRepeaterBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.ILogicBtNode => ILogicBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.ISequenceBtNode => ISequenceBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.ISelectBtNode => ISelectBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.IParallelSelectBtNode => IParallelSelectBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.IConditionSelectorBtNode => IConditionSelectorBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.IConditionBtNode => IConditionBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.IChildQuestBtNode => IChildQuestBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.IActionBtNode => IActionBtNodeVerify.Verify(verifier, tablePos), 
			IBtNode_Union.IActionWithResultBtNode => IActionWithResultBtNodeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
