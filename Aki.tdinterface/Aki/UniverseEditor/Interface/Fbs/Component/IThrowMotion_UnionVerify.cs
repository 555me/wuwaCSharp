using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IThrowMotion_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IThrowMotion_Union)typeId switch
		{
			IThrowMotion_Union.IThrowMotion => IThrowMotionVerify.Verify(verifier, tablePos), 
			IThrowMotion_Union.IProjectileMotion => IProjectileMotionVerify.Verify(verifier, tablePos), 
			IThrowMotion_Union.ICircumnutation => ICircumnutationVerify.Verify(verifier, tablePos), 
			IThrowMotion_Union.IThrowMotionTrackTarget => IThrowMotionTrackTargetVerify.Verify(verifier, tablePos), 
			IThrowMotion_Union.IThrowMotionLevitate => IThrowMotionLevitateVerify.Verify(verifier, tablePos), 
			IThrowMotion_Union.IThrowMotionFreeFall => IThrowMotionFreeFallVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
