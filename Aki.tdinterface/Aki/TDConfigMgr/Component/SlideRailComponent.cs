using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SlideRailComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SlideRailComponent? FbInstance;

	protected new SlideRailComponent_SetValue? PocoInterface;

	private List<IExchangeSlideRailConfig>? _ExchangeRailConfigsCache;

	private bool _ExchangeRailConfigsInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual int? SlideSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SlideSpeed;
			}
			return PocoInterface?.SlideSpeed;
		}
		set
		{
			GetOrCreatePoco().SlideSpeed = value;
		}
	}

	public virtual int? UpSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UpSpeed;
			}
			return PocoInterface?.UpSpeed;
		}
		set
		{
			GetOrCreatePoco().UpSpeed = value;
		}
	}

	public virtual int? DownSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DownSpeed;
			}
			return PocoInterface?.DownSpeed;
		}
		set
		{
			GetOrCreatePoco().DownSpeed = value;
		}
	}

	public virtual int RailSplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RailSplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RailSplineEntityId;
		}
		set
		{
			GetOrCreatePoco().RailSplineEntityId = value;
		}
	}

	public virtual List<IExchangeSlideRailConfig>? ExchangeRailConfigs
	{
		get
		{
			if (_ExchangeRailConfigsInited)
			{
				return _ExchangeRailConfigsCache;
			}
			_ExchangeRailConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IExchangeSlideRailConfig> exchangeRailConfigs = FbInstance.ExchangeRailConfigs;
				if (exchangeRailConfigs != null)
				{
					_ExchangeRailConfigsCache = new List<IExchangeSlideRailConfig>(exchangeRailConfigs.Count);
					for (int i = 0; i < exchangeRailConfigs.Count; i++)
					{
						_ExchangeRailConfigsCache.Add(IExchangeSlideRailConfig.Create(exchangeRailConfigs[i]));
					}
				}
			}
			else
			{
				_ExchangeRailConfigsCache = PocoInterface?.ExchangeRailConfigs;
			}
			return _ExchangeRailConfigsCache;
		}
		set
		{
			GetOrCreatePoco().ExchangeRailConfigs = value;
			_ExchangeRailConfigsInited = false;
		}
	}

	public virtual List<int>? OwnedEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OwnedEntityIds;
			}
			return PocoInterface?.OwnedEntityIds;
		}
		set
		{
			GetOrCreatePoco().OwnedEntityIds = value;
		}
	}

	private SlideRailComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new SlideRailComponent_SetValue());
	}

	public static SlideRailComponent Create(Aki.TDConfigMgr.Component.Fb.SlideRailComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SlideRailComponent
		{
			FbInstance = instance
		};
	}

	public static SlideRailComponent CreateFromSetValue(SlideRailComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SlideRailComponent
		{
			PocoInterface = value
		};
	}

	public new SlideRailComponent_SetValue ToSetValue()
	{
		return new SlideRailComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			SlideSpeed = SlideSpeed,
			UpSpeed = UpSpeed,
			DownSpeed = DownSpeed,
			RailSplineEntityId = RailSplineEntityId,
			ExchangeRailConfigs = ExchangeRailConfigs,
			OwnedEntityIds = OwnedEntityIds
		};
	}
}
