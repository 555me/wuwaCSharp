using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFireBulletTrackTarget : IFireBulletType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFireBulletTrackTarget Instance;

	private Aki.TDConfigMgr.Action.ITargetEntityType _LauncherCache;

	private bool _LauncherInited;

	private Aki.TDConfigMgr.Action.ITargetEntityType _TargetCache;

	private bool _TargetInited;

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
			_LauncherCache = ActionReadHelper.ReadIFireBulletTrackTarget_Launcher(Instance);
			return _LauncherCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ITargetEntityType Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadIFireBulletTrackTarget_Target(Instance);
			return _TargetCache;
		}
	}

	public virtual bool? WaitDestroy
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.WaitDestroy;
		}
	}

	public static IFireBulletTrackTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IFireBulletTrackTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFireBulletTrackTarget
		{
			Instance = instance.Value
		};
	}
}
