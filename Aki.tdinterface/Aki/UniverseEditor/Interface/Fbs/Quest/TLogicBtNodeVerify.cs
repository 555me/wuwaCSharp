using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TLogicBtNodeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLogicBtNode)typeId switch
		{
			TLogicBtNode.IConditionSelectorBtNode => IConditionSelectorBtNodeVerify.Verify(verifier, tablePos), 
			TLogicBtNode.IParallelSelectBtNode => IParallelSelectBtNodeVerify.Verify(verifier, tablePos), 
			TLogicBtNode.ISelectBtNode => ISelectBtNodeVerify.Verify(verifier, tablePos), 
			TLogicBtNode.ISequenceBtNode => ISequenceBtNodeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
