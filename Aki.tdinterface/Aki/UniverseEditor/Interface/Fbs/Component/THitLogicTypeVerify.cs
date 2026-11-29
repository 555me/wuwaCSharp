using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class THitLogicTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (THitLogicType)typeId switch
		{
			THitLogicType.IHitLogicActionByHitType => IHitLogicActionByHitTypeVerify.Verify(verifier, tablePos), 
			THitLogicType.IHitLogicChangeByPartHit => IHitLogicChangeByPartHitVerify.Verify(verifier, tablePos), 
			THitLogicType.IHitLogicChangeCountDownState => IHitLogicChangeCountDownStateVerify.Verify(verifier, tablePos), 
			THitLogicType.IHitLogicChangeLockState => IHitLogicChangeLockStateVerify.Verify(verifier, tablePos), 
			THitLogicType.IHitLogicChangeNextAndLockTargetState => IHitLogicChangeNextAndLockTargetStateVerify.Verify(verifier, tablePos), 
			THitLogicType.IHitLogicChangeNextState => IHitLogicChangeNextStateVerify.Verify(verifier, tablePos), 
			THitLogicType.IHitLogicChangeTargetState => IHitLogicChangeTargetStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
