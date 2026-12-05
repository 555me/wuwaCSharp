using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TCameraShakeConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCameraShakeConfig)typeId switch
		{
			TCameraShakeConfig.IConstantCameraShake => IConstantCameraShakeVerify.Verify(verifier, tablePos), 
			TCameraShakeConfig.ILinearOverRangeCameraShake => ILinearOverRangeCameraShakeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
