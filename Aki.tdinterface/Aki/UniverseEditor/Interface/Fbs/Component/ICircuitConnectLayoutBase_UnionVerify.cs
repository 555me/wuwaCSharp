using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ICircuitConnectLayoutBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICircuitConnectLayoutBase_Union)typeId switch
		{
			ICircuitConnectLayoutBase_Union.ICircuitConnectLayoutBase => ICircuitConnectLayoutBaseVerify.Verify(verifier, tablePos), 
			ICircuitConnectLayoutBase_Union.ICircuitConnectStraightLayout => ICircuitConnectStraightLayoutVerify.Verify(verifier, tablePos), 
			ICircuitConnectLayoutBase_Union.ICircuitConnectCurveLayout => ICircuitConnectCurveLayoutVerify.Verify(verifier, tablePos), 
			ICircuitConnectLayoutBase_Union.ICircuitConnectPowerPortLayout => ICircuitConnectPowerPortLayoutVerify.Verify(verifier, tablePos), 
			ICircuitConnectLayoutBase_Union.ICircuitConnectOutputPortLayout => ICircuitConnectOutputPortLayoutVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
