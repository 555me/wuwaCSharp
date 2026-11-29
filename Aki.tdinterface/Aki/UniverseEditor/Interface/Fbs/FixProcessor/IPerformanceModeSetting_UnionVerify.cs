using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public static class IPerformanceModeSetting_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPerformanceModeSetting_Union)typeId switch
		{
			IPerformanceModeSetting_Union.IPerformanceModeSetting => IPerformanceModeSettingVerify.Verify(verifier, tablePos), 
			IPerformanceModeSetting_Union.IHighPerformanceMode => IHighPerformanceModeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
