using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public static class ICommonBtNodeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICommonBtNodeBase_Union)typeId switch
		{
			ICommonBtNodeBase_Union.ICommonBtNodeBase => ICommonBtNodeBaseVerify.Verify(verifier, tablePos), 
			ICommonBtNodeBase_Union.ICommonBtStart => ICommonBtStartVerify.Verify(verifier, tablePos), 
			ICommonBtNodeBase_Union.ICommonBtSequence => ICommonBtSequenceVerify.Verify(verifier, tablePos), 
			ICommonBtNodeBase_Union.ICommonBtSelector => ICommonBtSelectorVerify.Verify(verifier, tablePos), 
			ICommonBtNodeBase_Union.ICommonBtTask => ICommonBtTaskVerify.Verify(verifier, tablePos), 
			ICommonBtNodeBase_Union.ICommonBtProbability => ICommonBtProbabilityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
