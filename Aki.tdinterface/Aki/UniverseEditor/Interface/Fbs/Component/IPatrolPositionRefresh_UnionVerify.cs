using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPatrolPositionRefresh_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPatrolPositionRefresh_Union)typeId switch
		{
			IPatrolPositionRefresh_Union.IPatrolPositionRefresh => IPatrolPositionRefreshVerify.Verify(verifier, tablePos), 
			IPatrolPositionRefresh_Union.IPatrolPositionRefreshAtNearestSplinePointToPlayer => IPatrolPositionRefreshAtNearestSplinePointToPlayerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
