using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IVehicleFeature_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVehicleFeature_Union)typeId switch
		{
			IVehicleFeature_Union.IVehicleFeature => IVehicleFeatureVerify.Verify(verifier, tablePos), 
			IVehicleFeature_Union.IMovementVehicleFeature => IMovementVehicleFeatureVerify.Verify(verifier, tablePos), 
			IVehicleFeature_Union.IBattleVehicleFeature => IBattleVehicleFeatureVerify.Verify(verifier, tablePos), 
			IVehicleFeature_Union.IAudioVehicleFeature => IAudioVehicleFeatureVerify.Verify(verifier, tablePos), 
			IVehicleFeature_Union.IMovablePlatformVehicleFeature => IMovablePlatformVehicleFeatureVerify.Verify(verifier, tablePos), 
			IVehicleFeature_Union.ISharingVehicleFeature => ISharingVehicleFeatureVerify.Verify(verifier, tablePos), 
			IVehicleFeature_Union.IPerformanceVehicleFeature => IPerformanceVehicleFeatureVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
