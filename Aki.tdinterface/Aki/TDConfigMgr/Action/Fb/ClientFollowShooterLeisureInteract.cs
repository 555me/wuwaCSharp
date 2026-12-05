using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClientFollowShooterLeisureInteract : ActionParams
{
	private IClientFollowShooterLeisureInteract Instance;

	private Aki.TDConfigMgr.Action.IClientFollowShooterLeisureInteractType _InteractTypeCache;

	private bool _InteractTypeInited;

	public virtual int Id => Instance.Id;

	public virtual Aki.TDConfigMgr.Action.IClientFollowShooterLeisureInteractType InteractType
	{
		get
		{
			if (_InteractTypeInited)
			{
				return _InteractTypeCache;
			}
			_InteractTypeInited = true;
			_InteractTypeCache = ActionReadHelper.ReadClientFollowShooterLeisureInteract_InteractType(Instance);
			return _InteractTypeCache;
		}
	}

	public static ClientFollowShooterLeisureInteract Create(IClientFollowShooterLeisureInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClientFollowShooterLeisureInteract
		{
			Instance = instance.Value
		};
	}
}
