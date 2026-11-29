using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TPatrolPositionRefreshTriggerVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPatrolPositionRefreshTrigger)typeId switch
		{
			TPatrolPositionRefreshTrigger.IPatrolPositionRefreshOnEntityAwake => IPatrolPositionRefreshOnEntityAwakeVerify.Verify(verifier, tablePos), 
			TPatrolPositionRefreshTrigger.IPatrolPositionRefreshOnEntityVisibilityShown => IPatrolPositionRefreshOnEntityVisibilityShownVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
