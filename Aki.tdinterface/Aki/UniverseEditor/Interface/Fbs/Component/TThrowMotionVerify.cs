using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TThrowMotionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TThrowMotion)typeId switch
		{
			TThrowMotion.ICircumnutation => ICircumnutationVerify.Verify(verifier, tablePos), 
			TThrowMotion.IProjectileMotion => IProjectileMotionVerify.Verify(verifier, tablePos), 
			TThrowMotion.IThrowMotionFreeFall => IThrowMotionFreeFallVerify.Verify(verifier, tablePos), 
			TThrowMotion.IThrowMotionLevitate => IThrowMotionLevitateVerify.Verify(verifier, tablePos), 
			TThrowMotion.IThrowMotionTrackTarget => IThrowMotionTrackTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
