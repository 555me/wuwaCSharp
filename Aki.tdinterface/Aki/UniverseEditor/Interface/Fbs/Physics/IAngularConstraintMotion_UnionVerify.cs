using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public static class IAngularConstraintMotion_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAngularConstraintMotion_Union)typeId switch
		{
			IAngularConstraintMotion_Union.IAngularConstraintMotion => IAngularConstraintMotionVerify.Verify(verifier, tablePos), 
			IAngularConstraintMotion_Union.IAcmFree => IAcmFreeVerify.Verify(verifier, tablePos), 
			IAngularConstraintMotion_Union.IAcmLimited => IAcmLimitedVerify.Verify(verifier, tablePos), 
			IAngularConstraintMotion_Union.IAcmLocked => IAcmLockedVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
