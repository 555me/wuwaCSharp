using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ExtraRangeComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ExtraRangeComponent? FbInstance;

	protected new ExtraRangeComponent_SetValue? PocoInterface;

	private List<ISunSpiritBlockExtraRange> _ExtraRangeConfigsCache;

	private bool _ExtraRangeConfigsInited;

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

	public virtual List<ISunSpiritBlockExtraRange> ExtraRangeConfigs
	{
		get
		{
			if (_ExtraRangeConfigsInited)
			{
				return _ExtraRangeConfigsCache;
			}
			_ExtraRangeConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ISunSpiritBlockExtraRange> extraRangeConfigs = FbInstance.ExtraRangeConfigs;
				if (extraRangeConfigs != null)
				{
					_ExtraRangeConfigsCache = new List<ISunSpiritBlockExtraRange>(extraRangeConfigs.Count);
					for (int i = 0; i < extraRangeConfigs.Count; i++)
					{
						_ExtraRangeConfigsCache.Add(ISunSpiritBlockExtraRange.Create(extraRangeConfigs[i]));
					}
				}
			}
			else
			{
				_ExtraRangeConfigsCache = PocoInterface?.ExtraRangeConfigs;
			}
			return _ExtraRangeConfigsCache;
		}
		set
		{
			GetOrCreatePoco().ExtraRangeConfigs = value;
			_ExtraRangeConfigsInited = false;
		}
	}

	private ExtraRangeComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ExtraRangeComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ExtraRangeComponent_SetValue());
	}

	public static ExtraRangeComponent Create(Aki.TDConfigMgr.Component.Fb.ExtraRangeComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExtraRangeComponent
		{
			FbInstance = instance
		};
	}

	public static ExtraRangeComponent CreateFromSetValue(ExtraRangeComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ExtraRangeComponent
		{
			PocoInterface = value
		};
	}

	public new ExtraRangeComponent_SetValue ToSetValue()
	{
		return new ExtraRangeComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			ExtraRangeConfigs = ExtraRangeConfigs
		};
	}
}
