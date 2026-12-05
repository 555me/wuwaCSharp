using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBatchBulletCaster
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBatchBulletCaster Instance;

	public virtual int BulletIndex => Instance.BulletIndex;

	public virtual long BulletType => Instance.BulletType;

	public virtual int? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public virtual int FlyTime => Instance.FlyTime;

	public virtual int FlyDistance => Instance.FlyDistance;

	public virtual int WarningTime => Instance.WarningTime;

	public virtual int WarningWidth => Instance.WarningWidth;

	public static IBatchBulletCaster Create(Aki.UniverseEditor.Interface.Fbs.Component.IBatchBulletCaster? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBatchBulletCaster
		{
			Instance = instance.Value
		};
	}
}
