using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TVehicleSetSpeedImmediatelyVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVehicleSetSpeedImmediately)typeId switch
		{
			TVehicleSetSpeedImmediately.ISetHorizontalVerticalSpeedImmediately => ISetHorizontalVerticalSpeedImmediatelyVerify.Verify(verifier, tablePos), 
			TVehicleSetSpeedImmediately.ISetTotalVehicleSpeedImmediately => ISetTotalVehicleSpeedImmediatelyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
