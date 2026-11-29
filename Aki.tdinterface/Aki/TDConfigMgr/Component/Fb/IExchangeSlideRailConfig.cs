using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExchangeSlideRailConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExchangeSlideRailConfig Instance;

	private List<INextSlideRail> _NextRailsCache;

	private bool _NextRailsInited;

	public virtual int? MaxExchangeDistance
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MaxExchangeDistance;
		}
	}

	public virtual int? MaxExchangeHigh
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.MaxExchangeHigh;
		}
	}

	public virtual List<INextSlideRail> NextRails
	{
		get
		{
			if (_NextRailsInited)
			{
				return _NextRailsCache;
			}
			_NextRailsInited = true;
			int nextRailsLength = Instance.NextRailsLength;
			_NextRailsCache = new List<INextSlideRail>(nextRailsLength);
			for (int i = 0; i < nextRailsLength; i++)
			{
				_NextRailsCache.Add(INextSlideRail.Create(Instance.NextRails(i)));
			}
			return _NextRailsCache;
		}
	}

	public static IExchangeSlideRailConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IExchangeSlideRailConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExchangeSlideRailConfig
		{
			Instance = instance.Value
		};
	}
}
