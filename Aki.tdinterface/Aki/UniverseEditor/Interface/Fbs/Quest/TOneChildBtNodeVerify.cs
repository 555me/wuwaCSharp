using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TOneChildBtNodeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TOneChildBtNode)typeId switch
		{
			TOneChildBtNode.IAlwaysFalseBtNode => IAlwaysFalseBtNodeVerify.Verify(verifier, tablePos), 
			TOneChildBtNode.IAlwaysTrueBtNode => IAlwaysTrueBtNodeVerify.Verify(verifier, tablePos), 
			TOneChildBtNode.IRepeaterBtNode => IRepeaterBtNodeVerify.Verify(verifier, tablePos), 
			TOneChildBtNode.IStartBtNode => IStartBtNodeVerify.Verify(verifier, tablePos), 
			TOneChildBtNode.IQuestSucceedBtNode => IQuestSucceedBtNodeVerify.Verify(verifier, tablePos), 
			TOneChildBtNode.IQuestFailedBtNode => IQuestFailedBtNodeVerify.Verify(verifier, tablePos), 
			TOneChildBtNode.IConditionBtNode => IConditionBtNodeVerify.Verify(verifier, tablePos), 
			TOneChildBtNode.IChildQuestBtNode => IChildQuestBtNodeVerify.Verify(verifier, tablePos), 
			TOneChildBtNode.IActionBtNode => IActionBtNodeVerify.Verify(verifier, tablePos), 
			TOneChildBtNode.IActionWithResultBtNode => IActionWithResultBtNodeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
