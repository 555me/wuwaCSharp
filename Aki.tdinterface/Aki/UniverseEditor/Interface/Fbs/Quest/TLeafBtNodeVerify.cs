using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TLeafBtNodeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLeafBtNode)typeId switch
		{
			TLeafBtNode.IActionBtNode => IActionBtNodeVerify.Verify(verifier, tablePos), 
			TLeafBtNode.IActionWithResultBtNode => IActionWithResultBtNodeVerify.Verify(verifier, tablePos), 
			TLeafBtNode.IChildQuestBtNode => IChildQuestBtNodeVerify.Verify(verifier, tablePos), 
			TLeafBtNode.IConditionBtNode => IConditionBtNodeVerify.Verify(verifier, tablePos), 
			TLeafBtNode.IQuestFailedBtNode => IQuestFailedBtNodeVerify.Verify(verifier, tablePos), 
			TLeafBtNode.IQuestSucceedBtNode => IQuestSucceedBtNodeVerify.Verify(verifier, tablePos), 
			TLeafBtNode.IStartBtNode => IStartBtNodeVerify.Verify(verifier, tablePos), 
			TLeafBtNode.IAlwaysTrueBtNode => IAlwaysTrueBtNodeVerify.Verify(verifier, tablePos), 
			TLeafBtNode.IAlwaysFalseBtNode => IAlwaysFalseBtNodeVerify.Verify(verifier, tablePos), 
			TLeafBtNode.IRepeaterBtNode => IRepeaterBtNodeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
