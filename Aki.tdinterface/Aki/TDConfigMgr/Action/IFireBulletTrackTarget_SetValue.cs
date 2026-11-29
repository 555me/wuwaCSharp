namespace Aki.TDConfigMgr.Action;

public class IFireBulletTrackTarget_SetValue
{
	public EFireBulletType Type;

	public long BulletId;

	public ITargetEntityType Launcher;

	public ITargetEntityType Target;

	public bool? WaitDestroy;
}
