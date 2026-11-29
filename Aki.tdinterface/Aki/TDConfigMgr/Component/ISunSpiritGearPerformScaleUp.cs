using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISunSpiritGearPerformScaleUp : ISunSpiritGearPerformConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.ISunSpiritGearPerformScaleUp? FbInstance;

	protected new ISunSpiritGearPerformScaleUp_SetValue? PocoInterface;

	private IScaleUpSpiritPerformConfig _ScaleUpPerformConfigCache;

	private bool _ScaleUpPerformConfigInited;

	public override ESunSpiritGearPerformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESunSpiritGearPerformType.ToGearRelativePos;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Scale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Scale;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Scale;
		}
		set
		{
			GetOrCreatePoco().Scale = value;
		}
	}

	public virtual IScaleUpSpiritPerformConfig? ScaleUpPerformConfig
	{
		get
		{
			if (_ScaleUpPerformConfigInited)
			{
				return _ScaleUpPerformConfigCache;
			}
			_ScaleUpPerformConfigInited = true;
			if (FbInstance != null)
			{
				_ScaleUpPerformConfigCache = IScaleUpSpiritPerformConfig.Create(FbInstance.ScaleUpPerformConfig);
			}
			else
			{
				_ScaleUpPerformConfigCache = PocoInterface?.ScaleUpPerformConfig;
			}
			return _ScaleUpPerformConfigCache;
		}
		set
		{
			GetOrCreatePoco().ScaleUpPerformConfig = value;
			_ScaleUpPerformConfigInited = false;
		}
	}

	private ISunSpiritGearPerformScaleUp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISunSpiritGearPerformScaleUp 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISunSpiritGearPerformScaleUp_SetValue());
	}

	public static ISunSpiritGearPerformScaleUp Create(Aki.TDConfigMgr.Component.Fb.ISunSpiritGearPerformScaleUp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISunSpiritGearPerformScaleUp
		{
			FbInstance = instance
		};
	}

	public static ISunSpiritGearPerformScaleUp CreateFromSetValue(ISunSpiritGearPerformScaleUp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISunSpiritGearPerformScaleUp
		{
			PocoInterface = value
		};
	}

	public new ISunSpiritGearPerformScaleUp_SetValue ToSetValue()
	{
		return new ISunSpiritGearPerformScaleUp_SetValue
		{
			Type = Type,
			Scale = Scale,
			ScaleUpPerformConfig = ScaleUpPerformConfig
		};
	}
}
