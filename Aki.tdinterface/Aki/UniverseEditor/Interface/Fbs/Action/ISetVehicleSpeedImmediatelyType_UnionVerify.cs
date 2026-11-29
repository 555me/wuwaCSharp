using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetVehicleSpeedImmediatelyType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetVehicleSpeedImmediatelyType_Union)typeId switch
		{
			ISetVehicleSpeedImmediatelyType_Union.ISetVehicleSpeedImmediatelyType => ISetVehicleSpeedImmediatelyTypeVerify.Verify(verifier, tablePos), 
			ISetVehicleSpeedImmediatelyType_Union.ISetTotalVehicleSpeedImmediately => ISetTotalVehicleSpeedImmediatelyVerify.Verify(verifier, tablePos), 
			ISetVehicleSpeedImmediatelyType_Union.ISetHorizontalVerticalSpeedImmediately => ISetHorizontalVerticalSpeedImmediatelyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
