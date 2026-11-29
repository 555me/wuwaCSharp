using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IUiOperationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IUiOperationType_Union)typeId switch
		{
			IUiOperationType_Union.IUiOperationType => IUiOperationTypeVerify.Verify(verifier, tablePos), 
			IUiOperationType_Union.IEnableUiOperation => IEnableUiOperationVerify.Verify(verifier, tablePos), 
			IUiOperationType_Union.IDisableUiOperation => IDisableUiOperationVerify.Verify(verifier, tablePos), 
			IUiOperationType_Union.IEnableSectionalUi => IEnableSectionalUiVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
