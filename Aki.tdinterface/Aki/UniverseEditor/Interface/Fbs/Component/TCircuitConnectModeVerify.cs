using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TCircuitConnectModeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCircuitConnectMode)typeId switch
		{
			TCircuitConnectMode.ICircuitConnectThreeRings => ICircuitConnectThreeRingsVerify.Verify(verifier, tablePos), 
			TCircuitConnectMode.ICircuitConnectTwoRings => ICircuitConnectTwoRingsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
