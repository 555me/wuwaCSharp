using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExchangeSlideRailConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IExchangeSlideRailConfig? FbInstance;

	protected IExchangeSlideRailConfig_SetValue? PocoInterface;

	private List<INextSlideRail> _NextRailsCache;

	private bool _NextRailsInited;

	public virtual int? MaxExchangeDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxExchangeDistance;
			}
			return PocoInterface?.MaxExchangeDistance;
		}
		set
		{
			GetOrCreatePoco().MaxExchangeDistance = value;
		}
	}

	public virtual int? MaxExchangeHigh
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxExchangeHigh;
			}
			return PocoInterface?.MaxExchangeHigh;
		}
		set
		{
			GetOrCreatePoco().MaxExchangeHigh = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.INextSlideRail> nextRails = FbInstance.NextRails;
				if (nextRails != null)
				{
					_NextRailsCache = new List<INextSlideRail>(nextRails.Count);
					for (int i = 0; i < nextRails.Count; i++)
					{
						_NextRailsCache.Add(INextSlideRail.Create(nextRails[i]));
					}
				}
			}
			else
			{
				_NextRailsCache = PocoInterface?.NextRails;
			}
			return _NextRailsCache;
		}
		set
		{
			GetOrCreatePoco().NextRails = value;
			_NextRailsInited = false;
		}
	}

	private IExchangeSlideRailConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExchangeSlideRailConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExchangeSlideRailConfig_SetValue());
	}

	public static IExchangeSlideRailConfig Create(Aki.TDConfigMgr.Component.Fb.IExchangeSlideRailConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExchangeSlideRailConfig
		{
			FbInstance = instance
		};
	}

	public static IExchangeSlideRailConfig CreateFromSetValue(IExchangeSlideRailConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExchangeSlideRailConfig
		{
			PocoInterface = value
		};
	}

	public IExchangeSlideRailConfig_SetValue ToSetValue()
	{
		return new IExchangeSlideRailConfig_SetValue
		{
			MaxExchangeDistance = MaxExchangeDistance,
			MaxExchangeHigh = MaxExchangeHigh,
			NextRails = NextRails
		};
	}
}
