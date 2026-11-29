using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPasserbyNpcExitIntervalBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPasserbyNpcExitIntervalBase_Union)typeId switch
		{
			IPasserbyNpcExitIntervalBase_Union.IPasserbyNpcExitIntervalBase => IPasserbyNpcExitIntervalBaseVerify.Verify(verifier, tablePos), 
			IPasserbyNpcExitIntervalBase_Union.IPasserbyNpcPerNpcRandomExitInterval => IPasserbyNpcPerNpcRandomExitIntervalVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
