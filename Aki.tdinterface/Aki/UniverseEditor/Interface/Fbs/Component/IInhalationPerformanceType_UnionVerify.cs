using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IInhalationPerformanceType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInhalationPerformanceType_Union)typeId switch
		{
			IInhalationPerformanceType_Union.IInhalationPerformanceType => IInhalationPerformanceTypeVerify.Verify(verifier, tablePos), 
			IInhalationPerformanceType_Union.IRoleInhalation => IRoleInhalationVerify.Verify(verifier, tablePos), 
			IInhalationPerformanceType_Union.ISceneItemInhalation => ISceneItemInhalationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
