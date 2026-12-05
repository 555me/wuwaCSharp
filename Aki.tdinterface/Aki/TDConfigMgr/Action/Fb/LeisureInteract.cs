using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class LeisureInteract : ActionParams
{
	private ILeisureInteract Instance;

	private Aki.TDConfigMgr.Action.ILeisureInteractType _OptionCache;

	private bool _OptionInited;

	public virtual Aki.TDConfigMgr.Action.ILeisureInteractType Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = ActionReadHelper.ReadLeisureInteract_Option(Instance);
			return _OptionCache;
		}
	}

	public virtual int? SceneEntity
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.SceneEntity;
		}
	}

	public static LeisureInteract Create(ILeisureInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new LeisureInteract
		{
			Instance = instance.Value
		};
	}
}
