using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetJigsawItem : ActionParams
{
	private ISetJigsawItem Instance;

	private IMoveJigsawItem? _ConfigCache;

	private bool _ConfigInited;

	public virtual IMoveJigsawItem Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = IMoveJigsawItem.Create(Instance.Config);
			return _ConfigCache;
		}
	}

	public static SetJigsawItem Create(ISetJigsawItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetJigsawItem
		{
			Instance = instance.Value
		};
	}
}
