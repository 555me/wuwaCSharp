using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitTimeScaleRatio
{
	protected Aki.TDConfigMgr.Component.Fb.IHitTimeScaleRatio? FbInstance;

	protected IHitTimeScaleRatio_SetValue? PocoInterface;

	public virtual float TimeRatio
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimeRatio;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TimeRatio;
		}
		set
		{
			GetOrCreatePoco().TimeRatio = value;
		}
	}

	public virtual float? MaxExtraTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxExtraTime;
			}
			return PocoInterface?.MaxExtraTime;
		}
		set
		{
			GetOrCreatePoco().MaxExtraTime = value;
		}
	}

	public virtual float ValueRatio
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ValueRatio;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.ValueRatio;
		}
		set
		{
			GetOrCreatePoco().ValueRatio = value;
		}
	}

	private IHitTimeScaleRatio_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitTimeScaleRatio 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitTimeScaleRatio_SetValue());
	}

	public static IHitTimeScaleRatio Create(Aki.TDConfigMgr.Component.Fb.IHitTimeScaleRatio? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitTimeScaleRatio
		{
			FbInstance = instance
		};
	}

	public static IHitTimeScaleRatio CreateFromSetValue(IHitTimeScaleRatio_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitTimeScaleRatio
		{
			PocoInterface = value
		};
	}

	public IHitTimeScaleRatio_SetValue ToSetValue()
	{
		return new IHitTimeScaleRatio_SetValue
		{
			TimeRatio = TimeRatio,
			MaxExtraTime = MaxExtraTime,
			ValueRatio = ValueRatio
		};
	}
}
