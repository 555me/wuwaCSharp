using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFireBulletTrackPosition : IFireBulletType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFireBulletTrackPosition Instance;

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
			_LauncherCache = ActionReadHelper.ReadIFireBulletTrackPosition_Launcher(Instance);
			return _LauncherCache;
		}
	}

	public virtual int PositionEntityId => Instance.PositionEntityId;

	public static IFireBulletTrackPosition Create(Aki.UniverseEditor.Interface.Fbs.Action.IFireBulletTrackPosition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFireBulletTrackPosition
		{
			Instance = instance.Value
		};
	}
}
