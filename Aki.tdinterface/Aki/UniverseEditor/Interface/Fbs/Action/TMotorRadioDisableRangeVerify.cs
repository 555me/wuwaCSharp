using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TMotorRadioDisableRangeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMotorRadioDisableRange)typeId switch
		{
			TMotorRadioDisableRange.IMotorRadioDisableByAbsoluteRange => IMotorRadioDisableByAbsoluteRangeVerify.Verify(verifier, tablePos), 
			TMotorRadioDisableRange.IMotorRadioDisableByAreaId => IMotorRadioDisableByAreaIdVerify.Verify(verifier, tablePos), 
			TMotorRadioDisableRange.IMotorRadioDisableByRangeEntities => IMotorRadioDisableByRangeEntitiesVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
