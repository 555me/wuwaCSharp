using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SlideRailComponent : IComponentBase
{
	private ISlideRailComponent Instance;

	private List<IExchangeSlideRailConfig>? _ExchangeRailConfigsCache;

	private bool _ExchangeRailConfigsInited;

	private List<int>? _OwnedEntityIdsCache;

	private bool _OwnedEntityIdsInited;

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

	public override bool? EdIsLocked => null;

	public virtual int? SlideSpeed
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

	public virtual int? UpSpeed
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

	public virtual int? DownSpeed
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

	public virtual int RailSplineEntityId => Instance.RailSplineEntityId;

	public virtual List<IExchangeSlideRailConfig>? ExchangeRailConfigs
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

	public virtual List<int>? OwnedEntityIds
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

	public static SlideRailComponent Create(ISlideRailComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SlideRailComponent
		{
			Instance = instance.Value
		};
	}
}
