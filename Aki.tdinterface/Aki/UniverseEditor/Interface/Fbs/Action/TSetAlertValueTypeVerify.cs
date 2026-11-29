using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSetAlertValueTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSetAlertValueType)typeId switch
		{
			TSetAlertValueType.IAddOrSubAlertValue => IAddOrSubAlertValueVerify.Verify(verifier, tablePos), 
			TSetAlertValueType.ICustomAlertValue => ICustomAlertValueVerify.Verify(verifier, tablePos), 
			TSetAlertValueType.IMaxAlertValue => IMaxAlertValueVerify.Verify(verifier, tablePos), 
			TSetAlertValueType.IMinAlertValue => IMinAlertValueVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
