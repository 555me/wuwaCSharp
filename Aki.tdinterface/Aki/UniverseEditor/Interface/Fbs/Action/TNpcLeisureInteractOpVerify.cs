using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TNpcLeisureInteractOpVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TNpcLeisureInteractOp)typeId switch
		{
			TNpcLeisureInteractOp.INpcExitCurrentInteract => INpcExitCurrentInteractVerify.Verify(verifier, tablePos), 
			TNpcLeisureInteractOp.INpcSitDown => INpcSitDownVerify.Verify(verifier, tablePos), 
			TNpcLeisureInteractOp.INpcSwing => INpcSwingVerify.Verify(verifier, tablePos), 
			TNpcLeisureInteractOp.INpcSwingGetUp => INpcSwingGetUpVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
