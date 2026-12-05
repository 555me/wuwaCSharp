using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITetrisSingleGrid
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisSingleGrid Instance;

	private ITetrisSingleBlock? _BlockCache;

	private bool _BlockInited;

	public virtual ITetrisSingleBlock? Block
	{
		get
		{
			if (_BlockInited)
			{
				return _BlockCache;
			}
			_BlockInited = true;
			_BlockCache = ITetrisSingleBlock.Create(Instance.Block);
			return _BlockCache;
		}
	}

	public static ITetrisSingleGrid Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisSingleGrid? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITetrisSingleGrid
		{
			Instance = instance.Value
		};
	}
}
