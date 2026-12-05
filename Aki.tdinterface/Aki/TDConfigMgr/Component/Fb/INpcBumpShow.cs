using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcBumpShow
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcBumpShow Instance;

	private INpcPerformBubble? _BumpBubbleCache;

	private bool _BumpBubbleInited;

	public virtual INpcPerformBubble? BumpBubble
	{
		get
		{
			if (_BumpBubbleInited)
			{
				return _BumpBubbleCache;
			}
			_BumpBubbleInited = true;
			_BumpBubbleCache = INpcPerformBubble.Create(Instance.BumpBubble);
			return _BumpBubbleCache;
		}
	}

	public static INpcBumpShow Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcBumpShow? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcBumpShow
		{
			Instance = instance.Value
		};
	}
}
