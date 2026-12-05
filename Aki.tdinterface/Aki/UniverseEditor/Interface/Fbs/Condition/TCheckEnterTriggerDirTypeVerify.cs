using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TCheckEnterTriggerDirTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCheckEnterTriggerDirType)typeId switch
		{
			TCheckEnterTriggerDirType.ICheckEnterTriggerDirTypeForwardAngle => ICheckEnterTriggerDirTypeForwardAngleVerify.Verify(verifier, tablePos), 
			TCheckEnterTriggerDirType.ICheckEnterTriggerDirTypeVelocityDirAngle => ICheckEnterTriggerDirTypeVelocityDirAngleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
