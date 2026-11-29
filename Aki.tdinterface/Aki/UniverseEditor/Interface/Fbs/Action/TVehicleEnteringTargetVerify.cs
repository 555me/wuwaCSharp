using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TVehicleEnteringTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVehicleEnteringTarget)typeId switch
		{
			TVehicleEnteringTarget.IVehicleEnteringNpcTarget => IVehicleEnteringNpcTargetVerify.Verify(verifier, tablePos), 
			TVehicleEnteringTarget.IVehicleEnteringPlayerTarget => IVehicleEnteringPlayerTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
