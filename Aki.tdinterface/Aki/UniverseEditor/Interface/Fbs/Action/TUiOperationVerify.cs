using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TUiOperationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TUiOperation)typeId switch
		{
			TUiOperation.IDisableUiOperation => IDisableUiOperationVerify.Verify(verifier, tablePos), 
			TUiOperation.IEnableSectionalUi => IEnableSectionalUiVerify.Verify(verifier, tablePos), 
			TUiOperation.IEnableUiOperation => IEnableUiOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
