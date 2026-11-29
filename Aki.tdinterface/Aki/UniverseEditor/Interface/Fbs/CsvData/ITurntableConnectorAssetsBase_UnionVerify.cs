using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public static class ITurntableConnectorAssetsBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITurntableConnectorAssetsBase_Union)typeId switch
		{
			ITurntableConnectorAssetsBase_Union.ITurntableConnectorAssetsBase => ITurntableConnectorAssetsBaseVerify.Verify(verifier, tablePos), 
			ITurntableConnectorAssetsBase_Union.ICircuitConnectAssets => ICircuitConnectAssetsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
