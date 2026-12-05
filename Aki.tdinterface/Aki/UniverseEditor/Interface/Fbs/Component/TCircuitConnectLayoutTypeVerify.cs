using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TCircuitConnectLayoutTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCircuitConnectLayoutType)typeId switch
		{
			TCircuitConnectLayoutType.ICircuitConnectCurveLayout => ICircuitConnectCurveLayoutVerify.Verify(verifier, tablePos), 
			TCircuitConnectLayoutType.ICircuitConnectOutputPortLayout => ICircuitConnectOutputPortLayoutVerify.Verify(verifier, tablePos), 
			TCircuitConnectLayoutType.ICircuitConnectPowerPortLayout => ICircuitConnectPowerPortLayoutVerify.Verify(verifier, tablePos), 
			TCircuitConnectLayoutType.ICircuitConnectStraightLayout => ICircuitConnectStraightLayoutVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
