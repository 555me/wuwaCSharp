using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetAlertValueType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetAlertValueType_Union)typeId switch
		{
			ISetAlertValueType_Union.ISetAlertValueType => ISetAlertValueTypeVerify.Verify(verifier, tablePos), 
			ISetAlertValueType_Union.IAddOrSubAlertValue => IAddOrSubAlertValueVerify.Verify(verifier, tablePos), 
			ISetAlertValueType_Union.ICustomAlertValue => ICustomAlertValueVerify.Verify(verifier, tablePos), 
			ISetAlertValueType_Union.IMinAlertValue => IMinAlertValueVerify.Verify(verifier, tablePos), 
			ISetAlertValueType_Union.IMaxAlertValue => IMaxAlertValueVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
