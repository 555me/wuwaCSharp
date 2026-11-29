using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IScaleUpSpiritPerformConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IScaleUpSpiritPerformConfig? FbInstance;

	protected IScaleUpSpiritPerformConfig_SetValue? PocoInterface;

	public virtual bool? IsInitHide
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsInitHide;
			}
			return PocoInterface?.IsInitHide;
		}
		set
		{
			GetOrCreatePoco().IsInitHide = value;
		}
	}

	public virtual string? AppearEffectDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AppearEffectDa;
			}
			return PocoInterface?.AppearEffectDa;
		}
		set
		{
			GetOrCreatePoco().AppearEffectDa = value;
		}
	}

	public virtual string? ScaleUpEffectDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScaleUpEffectDa;
			}
			return PocoInterface?.ScaleUpEffectDa;
		}
		set
		{
			GetOrCreatePoco().ScaleUpEffectDa = value;
		}
	}

	public virtual int? ScaleUpPerformTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScaleUpPerformTag;
			}
			return PocoInterface?.ScaleUpPerformTag;
		}
		set
		{
			GetOrCreatePoco().ScaleUpPerformTag = value;
		}
	}

	private IScaleUpSpiritPerformConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IScaleUpSpiritPerformConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IScaleUpSpiritPerformConfig_SetValue());
	}

	public static IScaleUpSpiritPerformConfig Create(Aki.TDConfigMgr.Component.Fb.IScaleUpSpiritPerformConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IScaleUpSpiritPerformConfig
		{
			FbInstance = instance
		};
	}

	public static IScaleUpSpiritPerformConfig CreateFromSetValue(IScaleUpSpiritPerformConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IScaleUpSpiritPerformConfig
		{
			PocoInterface = value
		};
	}

	public IScaleUpSpiritPerformConfig_SetValue ToSetValue()
	{
		return new IScaleUpSpiritPerformConfig_SetValue
		{
			IsInitHide = IsInitHide,
			AppearEffectDa = AppearEffectDa,
			ScaleUpEffectDa = ScaleUpEffectDa,
			ScaleUpPerformTag = ScaleUpPerformTag
		};
	}
}
