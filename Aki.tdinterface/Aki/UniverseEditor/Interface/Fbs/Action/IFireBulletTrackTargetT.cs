namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFireBulletTrackTargetT
{
	public EFireBulletType Type { get; set; }

	public long BulletId { get; set; }

	public TTargetEntityUnion Launcher { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public bool WaitDestroy { get; set; }

	public byte NullMask { get; set; }

	public IFireBulletTrackTargetT()
	{
		Type = EFireBulletType.TrackTarget;
		BulletId = 0L;
		Launcher = null;
		Target = null;
		WaitDestroy = false;
		NullMask = 0;
	}
}
