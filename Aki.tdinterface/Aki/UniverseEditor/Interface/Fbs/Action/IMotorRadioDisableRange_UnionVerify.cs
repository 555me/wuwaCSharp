using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IMotorRadioDisableRange_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMotorRadioDisableRange_Union)typeId switch
		{
			IMotorRadioDisableRange_Union.IMotorRadioDisableRange => IMotorRadioDisableRangeVerify.Verify(verifier, tablePos), 
			IMotorRadioDisableRange_Union.IMotorRadioDisableByAreaId => IMotorRadioDisableByAreaIdVerify.Verify(verifier, tablePos), 
			IMotorRadioDisableRange_Union.IMotorRadioDisableByAbsoluteRange => IMotorRadioDisableByAbsoluteRangeVerify.Verify(verifier, tablePos), 
			IMotorRadioDisableRange_Union.IMotorRadioDisableByRangeEntities => IMotorRadioDisableByRangeEntitiesVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
