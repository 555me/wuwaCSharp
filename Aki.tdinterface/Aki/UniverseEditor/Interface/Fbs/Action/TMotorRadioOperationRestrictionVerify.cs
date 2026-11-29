using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TMotorRadioOperationRestrictionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMotorRadioOperationRestriction)typeId switch
		{
			TMotorRadioOperationRestriction.IDisableAllMotorRadioOperation => IDisableAllMotorRadioOperationVerify.Verify(verifier, tablePos), 
			TMotorRadioOperationRestriction.IDisableInRangeMotorRadioOperation => IDisableInRangeMotorRadioOperationVerify.Verify(verifier, tablePos), 
			TMotorRadioOperationRestriction.IEnableAllMotorRadioOperation => IEnableAllMotorRadioOperationVerify.Verify(verifier, tablePos), 
			TMotorRadioOperationRestriction.IEnableInRangeMotorRadioOperation => IEnableInRangeMotorRadioOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
