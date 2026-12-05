namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBatchBulletCasterT
{
	public int BulletIndex { get; set; }

	public long BulletType { get; set; }

	public int DelayTime { get; set; }

	public int FlyTime { get; set; }

	public int FlyDistance { get; set; }

	public int WarningTime { get; set; }

	public int WarningWidth { get; set; }

	public byte NullMask { get; set; }

	public IBatchBulletCasterT()
	{
		BulletIndex = 0;
		BulletType = 0L;
		DelayTime = 0;
		FlyTime = 0;
		FlyDistance = 0;
		WarningTime = 0;
		WarningWidth = 0;
		NullMask = 0;
	}
}
