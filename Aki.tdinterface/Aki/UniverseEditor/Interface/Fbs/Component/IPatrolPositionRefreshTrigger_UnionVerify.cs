using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPatrolPositionRefreshTrigger_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPatrolPositionRefreshTrigger_Union)typeId switch
		{
			IPatrolPositionRefreshTrigger_Union.IPatrolPositionRefreshTrigger => IPatrolPositionRefreshTriggerVerify.Verify(verifier, tablePos), 
			IPatrolPositionRefreshTrigger_Union.IPatrolPositionRefreshOnEntityAwake => IPatrolPositionRefreshOnEntityAwakeVerify.Verify(verifier, tablePos), 
			IPatrolPositionRefreshTrigger_Union.IPatrolPositionRefreshOnEntityVisibilityShown => IPatrolPositionRefreshOnEntityVisibilityShownVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
