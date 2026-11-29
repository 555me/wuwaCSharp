using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetSpineAnimation : ActionParams
{
	private ISetSpineAnimation Instance;

	private IPlaySpineAnimation? _ConfigCache;

	private bool _ConfigInited;

	public virtual IPlaySpineAnimation Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = IPlaySpineAnimation.Create(Instance.Config);
			return _ConfigCache;
		}
	}

	public static SetSpineAnimation Create(ISetSpineAnimation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetSpineAnimation
		{
			Instance = instance.Value
		};
	}
}
