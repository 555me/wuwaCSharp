using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVehicleEnteringTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVehicleEnteringTarget_Union)typeId switch
		{
			IVehicleEnteringTarget_Union.IVehicleEnteringTarget => IVehicleEnteringTargetVerify.Verify(verifier, tablePos), 
			IVehicleEnteringTarget_Union.IVehicleEnteringPlayerTarget => IVehicleEnteringPlayerTargetVerify.Verify(verifier, tablePos), 
			IVehicleEnteringTarget_Union.IVehicleEnteringNpcTarget => IVehicleEnteringNpcTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
