using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IAtomicProcessBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAtomicProcessBase_Union)typeId switch
		{
			IAtomicProcessBase_Union.IAtomicProcessBase => IAtomicProcessBaseVerify.Verify(verifier, tablePos), 
			IAtomicProcessBase_Union.IAtomicProcessStoveCoreFall => IAtomicProcessStoveCoreFallVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
