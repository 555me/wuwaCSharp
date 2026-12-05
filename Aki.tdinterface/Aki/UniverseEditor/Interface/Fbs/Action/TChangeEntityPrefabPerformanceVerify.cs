using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TChangeEntityPrefabPerformanceVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TChangeEntityPrefabPerformance)typeId switch
		{
			TChangeEntityPrefabPerformance.IChangeSelfEntityPrefabPerformance => IChangeSelfEntityPrefabPerformanceVerify.Verify(verifier, tablePos), 
			TChangeEntityPrefabPerformance.IChangeTargetEntityPrefabPerformance => IChangeTargetEntityPrefabPerformanceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
