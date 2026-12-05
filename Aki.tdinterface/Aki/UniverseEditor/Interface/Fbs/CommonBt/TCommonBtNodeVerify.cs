using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public static class TCommonBtNodeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCommonBtNode)typeId switch
		{
			TCommonBtNode.ICommonBtProbability => ICommonBtProbabilityVerify.Verify(verifier, tablePos), 
			TCommonBtNode.ICommonBtSelector => ICommonBtSelectorVerify.Verify(verifier, tablePos), 
			TCommonBtNode.ICommonBtSequence => ICommonBtSequenceVerify.Verify(verifier, tablePos), 
			TCommonBtNode.ICommonBtStart => ICommonBtStartVerify.Verify(verifier, tablePos), 
			TCommonBtNode.ICommonBtTask => ICommonBtTaskVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
