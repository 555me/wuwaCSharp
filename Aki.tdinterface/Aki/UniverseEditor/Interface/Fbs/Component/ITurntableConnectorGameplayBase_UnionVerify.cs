using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITurntableConnectorGameplayBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITurntableConnectorGameplayBase_Union)typeId switch
		{
			ITurntableConnectorGameplayBase_Union.ITurntableConnectorGameplayBase => ITurntableConnectorGameplayBaseVerify.Verify(verifier, tablePos), 
			ITurntableConnectorGameplayBase_Union.ICircuitConnect => ICircuitConnectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
