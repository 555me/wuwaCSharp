using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TRollBlockGridVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRollBlockGrid)typeId switch
		{
			TRollBlockGrid.IRollBlockGridBreakTrigger => IRollBlockGridBreakTriggerVerify.Verify(verifier, tablePos), 
			TRollBlockGrid.IRollBlockGridEmpty => IRollBlockGridEmptyVerify.Verify(verifier, tablePos), 
			TRollBlockGrid.IRollBlockGridFallFloor => IRollBlockGridFallFloorVerify.Verify(verifier, tablePos), 
			TRollBlockGrid.IRollBlockGridFloor => IRollBlockGridFloorVerify.Verify(verifier, tablePos), 
			TRollBlockGrid.IRollBlockGridGoal => IRollBlockGridGoalVerify.Verify(verifier, tablePos), 
			TRollBlockGrid.IRollBlockGridJumpFloor => IRollBlockGridJumpFloorVerify.Verify(verifier, tablePos), 
			TRollBlockGrid.IRollBlockGridLaser => IRollBlockGridLaserVerify.Verify(verifier, tablePos), 
			TRollBlockGrid.IRollBlockGridLinkGoal => IRollBlockGridLinkGoalVerify.Verify(verifier, tablePos), 
			TRollBlockGrid.IRollBlockGridQuantum => IRollBlockGridQuantumVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
