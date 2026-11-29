using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcHitShow
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcHitShow Instance;

	private IBubbleIndex? _HitBubbleCache;

	private bool _HitBubbleInited;

	public virtual string HitMontage => Instance.HitMontage;

	public virtual IBubbleIndex HitBubble
	{
		get
		{
			if (_HitBubbleInited)
			{
				return _HitBubbleCache;
			}
			_HitBubbleInited = true;
			_HitBubbleCache = IBubbleIndex.Create(Instance.HitBubble);
			return _HitBubbleCache;
		}
	}

	public virtual int BubbleRate => Instance.BubbleRate;

	public static INpcHitShow Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcHitShow? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcHitShow
		{
			Instance = instance.Value
		};
	}
}
