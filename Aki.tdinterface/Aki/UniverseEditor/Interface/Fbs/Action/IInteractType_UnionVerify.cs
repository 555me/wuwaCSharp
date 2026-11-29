using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IInteractType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInteractType_Union)typeId switch
		{
			IInteractType_Union.IInteractType => IInteractTypeVerify.Verify(verifier, tablePos), 
			IInteractType_Union.IInteractFlow => IInteractFlowVerify.Verify(verifier, tablePos), 
			IInteractType_Union.IInteractActions => IInteractActionsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
