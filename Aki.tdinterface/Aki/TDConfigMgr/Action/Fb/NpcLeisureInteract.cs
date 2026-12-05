using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class NpcLeisureInteract : ActionParams
{
	private INpcLeisureInteract Instance;

	private Aki.TDConfigMgr.Action.INpcLeisureInteractType _OptionCache;

	private bool _OptionInited;

	public virtual Aki.TDConfigMgr.Action.INpcLeisureInteractType Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = ActionReadHelper.ReadNpcLeisureInteract_Option(Instance);
			return _OptionCache;
		}
	}

	public static NpcLeisureInteract Create(INpcLeisureInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new NpcLeisureInteract
		{
			Instance = instance.Value
		};
	}
}
