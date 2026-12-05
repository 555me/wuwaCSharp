using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IMotorRadioOperationRestriction_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMotorRadioOperationRestriction_Union)typeId switch
		{
			IMotorRadioOperationRestriction_Union.IMotorRadioOperationRestriction => IMotorRadioOperationRestrictionVerify.Verify(verifier, tablePos), 
			IMotorRadioOperationRestriction_Union.IEnableAllMotorRadioOperation => IEnableAllMotorRadioOperationVerify.Verify(verifier, tablePos), 
			IMotorRadioOperationRestriction_Union.IDisableAllMotorRadioOperation => IDisableAllMotorRadioOperationVerify.Verify(verifier, tablePos), 
			IMotorRadioOperationRestriction_Union.IEnableInRangeMotorRadioOperation => IEnableInRangeMotorRadioOperationVerify.Verify(verifier, tablePos), 
			IMotorRadioOperationRestriction_Union.IDisableInRangeMotorRadioOperation => IDisableInRangeMotorRadioOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
