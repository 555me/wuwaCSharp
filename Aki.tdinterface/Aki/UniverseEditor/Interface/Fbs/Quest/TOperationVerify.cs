using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TOperationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TOperation)typeId switch
		{
			TOperation.IAssignLoadingBackground => IAssignLoadingBackgroundVerify.Verify(verifier, tablePos), 
			TOperation.IDisableHLOD => IDisableHLODVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
