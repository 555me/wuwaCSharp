using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcPerformBubble
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcPerformBubble Instance;

	private IBubbleIndex? _BubbleCache;

	private bool _BubbleInited;

	public virtual IBubbleIndex Bubble
	{
		get
		{
			if (_BubbleInited)
			{
				return _BubbleCache;
			}
			_BubbleInited = true;
			_BubbleCache = IBubbleIndex.Create(Instance.Bubble);
			return _BubbleCache;
		}
	}

	public virtual int Rate => Instance.Rate;

	public static INpcPerformBubble Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcPerformBubble? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcPerformBubble
		{
			Instance = instance.Value
		};
	}
}
