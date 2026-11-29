using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SunSpiritGearComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SunSpiritGearComponent? FbInstance;

	protected new SunSpiritGearComponent_SetValue? PocoInterface;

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

	public virtual ISunSpiritGearPerformConfig PerformConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformConfig;
			}
			return PocoInterface?.PerformConfig;
		}
		set
		{
			GetOrCreatePoco().PerformConfig = value;
		}
	}

	private SunSpiritGearComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SunSpiritGearComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SunSpiritGearComponent_SetValue());
	}

	public static SunSpiritGearComponent Create(Aki.TDConfigMgr.Component.Fb.SunSpiritGearComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SunSpiritGearComponent
		{
			FbInstance = instance
		};
	}

	public static SunSpiritGearComponent CreateFromSetValue(SunSpiritGearComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SunSpiritGearComponent
		{
			PocoInterface = value
		};
	}

	public new SunSpiritGearComponent_SetValue ToSetValue()
	{
		return new SunSpiritGearComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			PerformConfig = PerformConfig
		};
	}
}
