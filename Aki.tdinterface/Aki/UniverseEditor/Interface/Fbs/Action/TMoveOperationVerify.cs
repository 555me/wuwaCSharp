using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TMoveOperationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMoveOperation)typeId switch
		{
			TMoveOperation.IDisableMoveOperation => IDisableMoveOperationVerify.Verify(verifier, tablePos), 
			TMoveOperation.IEnableMoveOperation => IEnableMoveOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
