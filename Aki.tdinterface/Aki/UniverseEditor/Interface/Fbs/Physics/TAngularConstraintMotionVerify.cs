using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public static class TAngularConstraintMotionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAngularConstraintMotion)typeId switch
		{
			TAngularConstraintMotion.IAcmFree => IAcmFreeVerify.Verify(verifier, tablePos), 
			TAngularConstraintMotion.IAcmLimited => IAcmLimitedVerify.Verify(verifier, tablePos), 
			TAngularConstraintMotion.IAcmLocked => IAcmLockedVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
