using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TVehicleFeatureVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVehicleFeature)typeId switch
		{
			TVehicleFeature.IAudioVehicleFeature => IAudioVehicleFeatureVerify.Verify(verifier, tablePos), 
			TVehicleFeature.IBattleVehicleFeature => IBattleVehicleFeatureVerify.Verify(verifier, tablePos), 
			TVehicleFeature.IMovablePlatformVehicleFeature => IMovablePlatformVehicleFeatureVerify.Verify(verifier, tablePos), 
			TVehicleFeature.IMovementVehicleFeature => IMovementVehicleFeatureVerify.Verify(verifier, tablePos), 
			TVehicleFeature.IPerformanceVehicleFeature => IPerformanceVehicleFeatureVerify.Verify(verifier, tablePos), 
			TVehicleFeature.ISharingVehicleFeature => ISharingVehicleFeatureVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
