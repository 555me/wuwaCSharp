using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPerformanceOptimization_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPerformanceOptimization_Union)typeId switch
		{
			IPerformanceOptimization_Union.IPerformanceOptimization => IPerformanceOptimizationVerify.Verify(verifier, tablePos), 
			IPerformanceOptimization_Union.IPlaneMovementOptimizationConfig => IPlaneMovementOptimizationConfigVerify.Verify(verifier, tablePos), 
			IPerformanceOptimization_Union.IDamageTextOptimizationConfig => IDamageTextOptimizationConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
