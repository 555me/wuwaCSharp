using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TFireBulletVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFireBullet)typeId switch
		{
			TFireBullet.IFireBulletForwardFront => IFireBulletForwardFrontVerify.Verify(verifier, tablePos), 
			TFireBullet.IFireBulletTrackPosition => IFireBulletTrackPositionVerify.Verify(verifier, tablePos), 
			TFireBullet.IFireBulletTrackTarget => IFireBulletTrackTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
