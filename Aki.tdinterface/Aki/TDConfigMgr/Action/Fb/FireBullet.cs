using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FireBullet : ActionParams
{
	private IFireBullet Instance;

	private Aki.TDConfigMgr.Action.IFireBulletType _TypeCache;

	private bool _TypeInited;

	public virtual Aki.TDConfigMgr.Action.IFireBulletType Type
	{
		get
		{
			if (_TypeInited)
			{
				return _TypeCache;
			}
			_TypeInited = true;
			_TypeCache = ActionReadHelper.ReadFireBullet_Type(Instance);
			return _TypeCache;
		}
	}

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

	public static FireBullet Create(IFireBullet? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FireBullet
		{
			Instance = instance.Value
		};
	}
}
