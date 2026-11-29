using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IChangeEntityPrefabPerformance_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IChangeEntityPrefabPerformance_Union)typeId switch
		{
			IChangeEntityPrefabPerformance_Union.IChangeEntityPrefabPerformance => IChangeEntityPrefabPerformanceVerify.Verify(verifier, tablePos), 
			IChangeEntityPrefabPerformance_Union.IChangeTargetEntityPrefabPerformance => IChangeTargetEntityPrefabPerformanceVerify.Verify(verifier, tablePos), 
			IChangeEntityPrefabPerformance_Union.IChangeSelfEntityPrefabPerformance => IChangeSelfEntityPrefabPerformanceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
