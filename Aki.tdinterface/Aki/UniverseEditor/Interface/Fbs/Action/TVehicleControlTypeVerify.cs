using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TVehicleControlTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVehicleControlType)typeId switch
		{
			TVehicleControlType.IVehicleEnterPathMove => IVehicleEnterPathMoveVerify.Verify(verifier, tablePos), 
			TVehicleControlType.IVehicleExitPathMove => IVehicleExitPathMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
