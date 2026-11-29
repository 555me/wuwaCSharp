using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IHitLogicType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IHitLogicType_Union)typeId switch
		{
			IHitLogicType_Union.IHitLogicType => IHitLogicTypeVerify.Verify(verifier, tablePos), 
			IHitLogicType_Union.IHitLogicChangeNextState => IHitLogicChangeNextStateVerify.Verify(verifier, tablePos), 
			IHitLogicType_Union.IHitLogicChangeLockState => IHitLogicChangeLockStateVerify.Verify(verifier, tablePos), 
			IHitLogicType_Union.IHitLogicChangeCountDownState => IHitLogicChangeCountDownStateVerify.Verify(verifier, tablePos), 
			IHitLogicType_Union.IHitLogicChangeNextAndLockTargetState => IHitLogicChangeNextAndLockTargetStateVerify.Verify(verifier, tablePos), 
			IHitLogicType_Union.IHitLogicChangeTargetState => IHitLogicChangeTargetStateVerify.Verify(verifier, tablePos), 
			IHitLogicType_Union.IHitLogicChangeByPartHit => IHitLogicChangeByPartHitVerify.Verify(verifier, tablePos), 
			IHitLogicType_Union.IHitLogicActionByHitType => IHitLogicActionByHitTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
