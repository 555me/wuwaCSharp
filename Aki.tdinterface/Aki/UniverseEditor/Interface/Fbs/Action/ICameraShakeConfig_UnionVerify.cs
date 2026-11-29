using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICameraShakeConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICameraShakeConfig_Union)typeId switch
		{
			ICameraShakeConfig_Union.ICameraShakeConfig => ICameraShakeConfigVerify.Verify(verifier, tablePos), 
			ICameraShakeConfig_Union.IConstantCameraShake => IConstantCameraShakeVerify.Verify(verifier, tablePos), 
			ICameraShakeConfig_Union.ILinearOverRangeCameraShake => ILinearOverRangeCameraShakeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
