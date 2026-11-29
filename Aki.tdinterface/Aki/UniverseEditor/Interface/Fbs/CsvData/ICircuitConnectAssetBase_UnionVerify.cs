using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public static class ICircuitConnectAssetBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICircuitConnectAssetBase_Union)typeId switch
		{
			ICircuitConnectAssetBase_Union.ICircuitConnectAssetBase => ICircuitConnectAssetBaseVerify.Verify(verifier, tablePos), 
			ICircuitConnectAssetBase_Union.ICircuitConnectStraightAsset => ICircuitConnectStraightAssetVerify.Verify(verifier, tablePos), 
			ICircuitConnectAssetBase_Union.ICircuitConnectCurveAsset => ICircuitConnectCurveAssetVerify.Verify(verifier, tablePos), 
			ICircuitConnectAssetBase_Union.ICircuitConnectPowerPortAsset => ICircuitConnectPowerPortAssetVerify.Verify(verifier, tablePos), 
			ICircuitConnectAssetBase_Union.ICircuitConnectOutputPortAsset => ICircuitConnectOutputPortAssetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
