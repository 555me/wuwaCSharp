using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVehicleControlType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVehicleControlType_Union)typeId switch
		{
			IVehicleControlType_Union.IVehicleControlType => IVehicleControlTypeVerify.Verify(verifier, tablePos), 
			IVehicleControlType_Union.IVehicleEnterPathMove => IVehicleEnterPathMoveVerify.Verify(verifier, tablePos), 
			IVehicleControlType_Union.IVehicleExitPathMove => IVehicleExitPathMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
