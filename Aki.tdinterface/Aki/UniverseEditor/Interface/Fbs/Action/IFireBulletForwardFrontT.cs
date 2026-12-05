namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFireBulletForwardFrontT
{
	public EFireBulletType Type { get; set; }

	public long BulletId { get; set; }

	public TTargetEntityUnion Launcher { get; set; }

	public IFireBulletForwardFrontT()
	{
		Type = EFireBulletType.TrackTarget;
		BulletId = 0L;
		Launcher = null;
	}
}
