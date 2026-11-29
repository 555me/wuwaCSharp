using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FireBulletEffect : ActionParams
{
	private IFireBulletEffect Instance;

	public virtual int Id => Instance.Id;

	public virtual int X => Instance.X;

	public virtual int Y => Instance.Y;

	public virtual int Z => Instance.Z;

	public virtual EBulletLauncher? Launcher
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EBulletLauncher)Instance.Launcher;
		}
	}

	public static FireBulletEffect Create(IFireBulletEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FireBulletEffect
		{
			Instance = instance.Value
		};
	}
}
