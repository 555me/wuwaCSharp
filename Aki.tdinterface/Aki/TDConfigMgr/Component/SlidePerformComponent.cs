using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SlidePerformComponent : SlideRailComponent
{
	protected new Aki.TDConfigMgr.Component.Fb.SlidePerformComponent? FbInstance;

	protected new SlidePerformComponent_SetValue? PocoInterface;

	private List<IExchangeSlideRailConfig>? _ExchangeRailConfigsCache;

	private bool _ExchangeRailConfigsInited;

	private ISlopeSlidePerform _SlidePerformConfigCache;

	private bool _SlidePerformConfigInited;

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

	public override int? SlideSpeed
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

	public override int? UpSpeed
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

	public override int? DownSpeed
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

	public override int RailSplineEntityId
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

	public override List<IExchangeSlideRailConfig>? ExchangeRailConfigs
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

	public override List<int>? OwnedEntityIds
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

	public virtual ISlopeSlidePerform SlidePerformConfig
	{
		get
		{
			if (_SlidePerformConfigInited)
			{
				return _SlidePerformConfigCache;
			}
			_SlidePerformConfigInited = true;
			if (FbInstance != null)
			{
				_SlidePerformConfigCache = ISlopeSlidePerform.Create(FbInstance.SlidePerformConfig);
			}
			else
			{
				_SlidePerformConfigCache = PocoInterface?.SlidePerformConfig;
			}
			return _SlidePerformConfigCache;
		}
		set
		{
			GetOrCreatePoco().SlidePerformConfig = value;
			_SlidePerformConfigInited = false;
		}
	}

	private SlidePerformComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new SlidePerformComponent_SetValue());
	}

	public static SlidePerformComponent Create(Aki.TDConfigMgr.Component.Fb.SlidePerformComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SlidePerformComponent
		{
			FbInstance = instance
		};
	}

	public static SlidePerformComponent CreateFromSetValue(SlidePerformComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SlidePerformComponent
		{
			PocoInterface = value
		};
	}

	public new SlidePerformComponent_SetValue ToSetValue()
	{
		return new SlidePerformComponent_SetValue
		{
			Disabled = Disabled,
			SlideSpeed = SlideSpeed,
			UpSpeed = UpSpeed,
			DownSpeed = DownSpeed,
			RailSplineEntityId = RailSplineEntityId,
			ExchangeRailConfigs = ExchangeRailConfigs,
			OwnedEntityIds = OwnedEntityIds,
			EdIsLocked = EdIsLocked,
			SlidePerformConfig = SlidePerformConfig
		};
	}
}
