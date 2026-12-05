using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TInhalationPerformanceVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TInhalationPerformance)typeId switch
		{
			TInhalationPerformance.IRoleInhalation => IRoleInhalationVerify.Verify(verifier, tablePos), 
			TInhalationPerformance.ISceneItemInhalation => ISceneItemInhalationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
