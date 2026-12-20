using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SlidePerformComponent : SlideRailComponent
{
	private ISlidePerformComponent Instance;

	private List<IExchangeSlideRailConfig>? _ExchangeRailConfigsCache;

	private bool _ExchangeRailConfigsInited;

	private List<int>? _OwnedEntityIdsCache;

	private bool _OwnedEntityIdsInited;

	private ISlopeSlidePerform? _SlidePerformConfigCache;

	private bool _SlidePerformConfigInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override int? SlideSpeed
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.SlideSpeed;
		}
	}

	public override int? UpSpeed
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.UpSpeed;
		}
	}

	public override int? DownSpeed
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.DownSpeed;
		}
	}

	public override int RailSplineEntityId => Instance.RailSplineEntityId;

	public override List<IExchangeSlideRailConfig>? ExchangeRailConfigs
	{
		get
		{
			if (_ExchangeRailConfigsInited)
			{
				return _ExchangeRailConfigsCache;
			}
			_ExchangeRailConfigsInited = true;
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			int exchangeRailConfigsLength = Instance.ExchangeRailConfigsLength;
			_ExchangeRailConfigsCache = new List<IExchangeSlideRailConfig>(exchangeRailConfigsLength);
			for (int i = 0; i < exchangeRailConfigsLength; i++)
			{
				_ExchangeRailConfigsCache.Add(IExchangeSlideRailConfig.Create(Instance.ExchangeRailConfigs(i)));
			}
			return _ExchangeRailConfigsCache;
		}
	}

	public override List<int>? OwnedEntityIds
	{
		get
		{
			if (_OwnedEntityIdsInited)
			{
				return _OwnedEntityIdsCache;
			}
			_OwnedEntityIdsInited = true;
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			int ownedEntityIdsLength = Instance.OwnedEntityIdsLength;
			_OwnedEntityIdsCache = new List<int>(ownedEntityIdsLength);
			for (int i = 0; i < ownedEntityIdsLength; i++)
			{
				_OwnedEntityIdsCache.Add(Instance.OwnedEntityIds(i));
			}
			return _OwnedEntityIdsCache;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual ISlopeSlidePerform SlidePerformConfig
	{
		get
		{
			if (_SlidePerformConfigInited)
			{
				return _SlidePerformConfigCache;
			}
			_SlidePerformConfigInited = true;
			_SlidePerformConfigCache = ISlopeSlidePerform.Create(Instance.SlidePerformConfig);
			return _SlidePerformConfigCache;
		}
	}

	public static SlidePerformComponent Create(ISlidePerformComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SlidePerformComponent
		{
			Instance = instance.Value
		};
	}
}
