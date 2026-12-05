using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class IRollBlockGridBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRollBlockGridBase_Union)typeId switch
		{
			IRollBlockGridBase_Union.IRollBlockGridBase => IRollBlockGridBaseVerify.Verify(verifier, tablePos), 
			IRollBlockGridBase_Union.IRollBlockGridEmpty => IRollBlockGridEmptyVerify.Verify(verifier, tablePos), 
			IRollBlockGridBase_Union.IRollBlockGridFloor => IRollBlockGridFloorVerify.Verify(verifier, tablePos), 
			IRollBlockGridBase_Union.IRollBlockGridGoal => IRollBlockGridGoalVerify.Verify(verifier, tablePos), 
			IRollBlockGridBase_Union.IRollBlockGridLinkGoal => IRollBlockGridLinkGoalVerify.Verify(verifier, tablePos), 
			IRollBlockGridBase_Union.IRollBlockGridJumpFloor => IRollBlockGridJumpFloorVerify.Verify(verifier, tablePos), 
			IRollBlockGridBase_Union.IRollBlockGridFallFloor => IRollBlockGridFallFloorVerify.Verify(verifier, tablePos), 
			IRollBlockGridBase_Union.IRollBlockGridBreakTrigger => IRollBlockGridBreakTriggerVerify.Verify(verifier, tablePos), 
			IRollBlockGridBase_Union.IRollBlockGridQuantum => IRollBlockGridQuantumVerify.Verify(verifier, tablePos), 
			IRollBlockGridBase_Union.IRollBlockGridLaser => IRollBlockGridLaserVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
