using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPerformanceVehicleFeature : IVehicleFeature
{
	protected new Aki.TDConfigMgr.Component.Fb.IPerformanceVehicleFeature? FbInstance;

	protected new IPerformanceVehicleFeature_SetValue? PocoInterface;

	public override EVehicleFeatureFlag Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EVehicleFeatureFlag)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string PerformConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformConfig;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.PerformConfig;
		}
		set
		{
			GetOrCreatePoco().PerformConfig = value;
		}
	}

	private IPerformanceVehicleFeature_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPerformanceVehicleFeature 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPerformanceVehicleFeature_SetValue());
	}

	public static IPerformanceVehicleFeature Create(Aki.TDConfigMgr.Component.Fb.IPerformanceVehicleFeature? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPerformanceVehicleFeature
		{
			FbInstance = instance
		};
	}

	public static IPerformanceVehicleFeature CreateFromSetValue(IPerformanceVehicleFeature_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPerformanceVehicleFeature
		{
			PocoInterface = value
		};
	}

	public new IPerformanceVehicleFeature_SetValue ToSetValue()
	{
		return new IPerformanceVehicleFeature_SetValue
		{
			Type = Type,
			PerformConfig = PerformConfig
		};
	}
}
