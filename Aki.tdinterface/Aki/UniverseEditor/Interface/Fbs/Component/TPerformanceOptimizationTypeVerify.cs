using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TPerformanceOptimizationTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPerformanceOptimizationType)typeId switch
		{
			TPerformanceOptimizationType.IDamageTextOptimizationConfig => IDamageTextOptimizationConfigVerify.Verify(verifier, tablePos), 
			TPerformanceOptimizationType.IPlaneMovementOptimizationConfig => IPlaneMovementOptimizationConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
