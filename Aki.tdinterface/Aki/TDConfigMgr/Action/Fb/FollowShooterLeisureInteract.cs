using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FollowShooterLeisureInteract : ActionParams
{
	private IFollowShooterLeisureInteract Instance;

	private Aki.TDConfigMgr.Action.IFollowShooterLeisureInteractType _InteractTypeCache;

	private bool _InteractTypeInited;

	public virtual int Id => Instance.Id;

	public virtual Aki.TDConfigMgr.Action.IFollowShooterLeisureInteractType InteractType
	{
		get
		{
			if (_InteractTypeInited)
			{
				return _InteractTypeCache;
			}
			_InteractTypeInited = true;
			_InteractTypeCache = ActionReadHelper.ReadFollowShooterLeisureInteract_InteractType(Instance);
			return _InteractTypeCache;
		}
	}

	public static FollowShooterLeisureInteract Create(IFollowShooterLeisureInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FollowShooterLeisureInteract
		{
			Instance = instance.Value
		};
	}
}
