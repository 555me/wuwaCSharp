using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TManyChildrenBtNodeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TManyChildrenBtNode)typeId switch
		{
			TManyChildrenBtNode.IParallelSelectBtNode => IParallelSelectBtNodeVerify.Verify(verifier, tablePos), 
			TManyChildrenBtNode.ISelectBtNode => ISelectBtNodeVerify.Verify(verifier, tablePos), 
			TManyChildrenBtNode.ISequenceBtNode => ISequenceBtNodeVerify.Verify(verifier, tablePos), 
			TManyChildrenBtNode.IConditionSelectorBtNode => IConditionSelectorBtNodeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
