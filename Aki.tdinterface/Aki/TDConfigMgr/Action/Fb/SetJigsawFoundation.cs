using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetJigsawFoundation : ActionParams
{
	private ISetJigsawFoundation Instance;

	private ISetPieceState? _ConfigCache;

	private bool _ConfigInited;

	public virtual ISetPieceState Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ISetPieceState.Create(Instance.Config);
			return _ConfigCache;
		}
	}

	public static SetJigsawFoundation Create(ISetJigsawFoundation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetJigsawFoundation
		{
			Instance = instance.Value
		};
	}
}
