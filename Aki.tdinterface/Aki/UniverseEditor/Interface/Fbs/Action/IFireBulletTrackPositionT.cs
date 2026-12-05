namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFireBulletTrackPositionT
{
	public EFireBulletType Type { get; set; }

	public long BulletId { get; set; }

	public TTargetEntityUnion Launcher { get; set; }

	public int PositionEntityId { get; set; }

	public IFireBulletTrackPositionT()
	{
		Type = EFireBulletType.TrackTarget;
		BulletId = 0L;
		Launcher = null;
		PositionEntityId = 0;
	}
}
