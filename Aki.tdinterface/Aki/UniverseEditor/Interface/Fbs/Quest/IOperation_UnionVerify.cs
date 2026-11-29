using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IOperation_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IOperation_Union)typeId switch
		{
			IOperation_Union.IOperation => IOperationVerify.Verify(verifier, tablePos), 
			IOperation_Union.IDisableHLOD => IDisableHLODVerify.Verify(verifier, tablePos), 
			IOperation_Union.IAssignLoadingBackground => IAssignLoadingBackgroundVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
