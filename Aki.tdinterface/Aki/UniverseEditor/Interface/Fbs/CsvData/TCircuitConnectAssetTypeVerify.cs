using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public static class TCircuitConnectAssetTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCircuitConnectAssetType)typeId switch
		{
			TCircuitConnectAssetType.ICircuitConnectCurveAsset => ICircuitConnectCurveAssetVerify.Verify(verifier, tablePos), 
			TCircuitConnectAssetType.ICircuitConnectOutputPortAsset => ICircuitConnectOutputPortAssetVerify.Verify(verifier, tablePos), 
			TCircuitConnectAssetType.ICircuitConnectPowerPortAsset => ICircuitConnectPowerPortAssetVerify.Verify(verifier, tablePos), 
			TCircuitConnectAssetType.ICircuitConnectStraightAsset => ICircuitConnectStraightAssetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
