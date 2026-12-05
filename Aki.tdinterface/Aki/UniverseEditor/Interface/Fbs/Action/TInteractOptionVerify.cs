using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TInteractOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TInteractOption)typeId switch
		{
			TInteractOption.IInteractActions => IInteractActionsVerify.Verify(verifier, tablePos), 
			TInteractOption.IInteractFlow => IInteractFlowVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
