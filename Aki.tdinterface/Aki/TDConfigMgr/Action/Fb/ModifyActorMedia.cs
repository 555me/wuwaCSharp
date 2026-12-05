using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ModifyActorMedia : ActionParams
{
	private IModifyActorMedia Instance;

	private IChangeMediaPlayDa? _ConfigCache;

	private bool _ConfigInited;

	public virtual IChangeMediaPlayDa Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = IChangeMediaPlayDa.Create(Instance.Config);
			return _ConfigCache;
		}
	}

	public static ModifyActorMedia Create(IModifyActorMedia? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ModifyActorMedia
		{
			Instance = instance.Value
		};
	}
}
