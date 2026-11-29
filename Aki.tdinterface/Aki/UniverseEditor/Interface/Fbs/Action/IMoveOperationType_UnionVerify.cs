using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IMoveOperationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMoveOperationType_Union)typeId switch
		{
			IMoveOperationType_Union.IMoveOperationType => IMoveOperationTypeVerify.Verify(verifier, tablePos), 
			IMoveOperationType_Union.IEnableMoveOperation => IEnableMoveOperationVerify.Verify(verifier, tablePos), 
			IMoveOperationType_Union.IDisableMoveOperation => IDisableMoveOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
