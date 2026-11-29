using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcPerformOnMonsterCloseby
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcPerformOnMonsterCloseby Instance;

	private IMontageId? _MontageCache;

	private bool _MontageInited;

	private IBubbleIndex? _BubbleCache;

	private bool _BubbleInited;

	public virtual float Range => Instance.Range;

	public virtual IMontageId Montage
	{
		get
		{
			if (_MontageInited)
			{
				return _MontageCache;
			}
			_MontageInited = true;
			_MontageCache = IMontageId.Create(Instance.Montage);
			return _MontageCache;
		}
	}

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

	public virtual int BubbleRate => Instance.BubbleRate;

	public static INpcPerformOnMonsterCloseby Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcPerformOnMonsterCloseby? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcPerformOnMonsterCloseby
		{
			Instance = instance.Value
		};
	}
}
