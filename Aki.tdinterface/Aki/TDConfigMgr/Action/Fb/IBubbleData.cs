using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBubbleData : ActionParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBubbleData Instance;

	private IBubbleIndex? _FlowIndexCache;

	private bool _FlowIndexInited;

	public virtual IBubbleIndex FlowIndex
	{
		get
		{
			if (_FlowIndexInited)
			{
				return _FlowIndexCache;
			}
			_FlowIndexInited = true;
			_FlowIndexCache = IBubbleIndex.Create(Instance.FlowIndex);
			return _FlowIndexCache;
		}
	}

	public virtual int WaitTime => Instance.WaitTime;

	public static IBubbleData Create(Aki.UniverseEditor.Interface.Fbs.Action.IBubbleData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBubbleData
		{
			Instance = instance.Value
		};
	}
}
