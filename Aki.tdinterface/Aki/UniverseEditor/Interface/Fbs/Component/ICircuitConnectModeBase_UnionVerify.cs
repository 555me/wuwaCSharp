using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ICircuitConnectModeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICircuitConnectModeBase_Union)typeId switch
		{
			ICircuitConnectModeBase_Union.ICircuitConnectModeBase => ICircuitConnectModeBaseVerify.Verify(verifier, tablePos), 
			ICircuitConnectModeBase_Union.ICircuitConnectTwoRings => ICircuitConnectTwoRingsVerify.Verify(verifier, tablePos), 
			ICircuitConnectModeBase_Union.ICircuitConnectThreeRings => ICircuitConnectThreeRingsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
