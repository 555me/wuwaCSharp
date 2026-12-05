using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ICheckEnterTriggerDirType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckEnterTriggerDirType_Union)typeId switch
		{
			ICheckEnterTriggerDirType_Union.ICheckEnterTriggerDirType => ICheckEnterTriggerDirTypeVerify.Verify(verifier, tablePos), 
			ICheckEnterTriggerDirType_Union.ICheckEnterTriggerDirTypeForwardAngle => ICheckEnterTriggerDirTypeForwardAngleVerify.Verify(verifier, tablePos), 
			ICheckEnterTriggerDirType_Union.ICheckEnterTriggerDirTypeVelocityDirAngle => ICheckEnterTriggerDirTypeVelocityDirAngleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
