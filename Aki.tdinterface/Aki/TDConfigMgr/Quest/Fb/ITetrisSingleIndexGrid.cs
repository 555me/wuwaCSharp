using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITetrisSingleIndexGrid
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisSingleIndexGrid Instance;

	private ITetrisSingleGrid? _ValueCache;

	private bool _ValueInited;

	public virtual int Index => Instance.Index;

	public virtual ITetrisSingleGrid Value
	{
		get
		{
			if (_ValueInited)
			{
				return _ValueCache;
			}
			_ValueInited = true;
			_ValueCache = ITetrisSingleGrid.Create(Instance.Value);
			return _ValueCache;
		}
	}

	public static ITetrisSingleIndexGrid Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisSingleIndexGrid? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITetrisSingleIndexGrid
		{
			Instance = instance.Value
		};
	}
}
