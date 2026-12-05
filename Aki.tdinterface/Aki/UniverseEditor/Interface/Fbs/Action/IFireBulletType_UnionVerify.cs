using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IFireBulletType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFireBulletType_Union)typeId switch
		{
			IFireBulletType_Union.IFireBulletType => IFireBulletTypeVerify.Verify(verifier, tablePos), 
			IFireBulletType_Union.IFireBulletTrackTarget => IFireBulletTrackTargetVerify.Verify(verifier, tablePos), 
			IFireBulletType_Union.IFireBulletForwardFront => IFireBulletForwardFrontVerify.Verify(verifier, tablePos), 
			IFireBulletType_Union.IFireBulletTrackPosition => IFireBulletTrackPositionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
