using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFireBulletForwardFront : IFireBulletType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFireBulletForwardFront Instance;

	private Aki.TDConfigMgr.Action.ITargetEntityType _LauncherCache;

	private bool _LauncherInited;

	public override EFireBulletType Type => (EFireBulletType)Instance.Type;

	public virtual long BulletId => Instance.BulletId;

	public virtual Aki.TDConfigMgr.Action.ITargetEntityType Launcher
	{
		get
		{
			if (_LauncherInited)
			{
				return _LauncherCache;
			}
			_LauncherInited = true;
			_LauncherCache = ActionReadHelper.ReadIFireBulletForwardFront_Launcher(Instance);
			return _LauncherCache;
		}
	}

	public static IFireBulletForwardFront Create(Aki.UniverseEditor.Interface.Fbs.Action.IFireBulletForwardFront? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFireBulletForwardFront
		{
			Instance = instance.Value
		};
	}
}
