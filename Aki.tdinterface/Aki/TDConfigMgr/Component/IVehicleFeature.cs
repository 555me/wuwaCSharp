using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IVehicleFeature
{
	protected Aki.TDConfigMgr.Component.Fb.IVehicleFeature? FbInstance;

	protected IVehicleFeature_SetValue? PocoInterface;

	public virtual EVehicleFeatureFlag Type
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

	private IVehicleFeature_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleFeature 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleFeature_SetValue());
	}

	public static IVehicleFeature Create(Aki.TDConfigMgr.Component.Fb.IVehicleFeature? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleFeature
		{
			FbInstance = instance
		};
	}

	public static IVehicleFeature CreateFromSetValue(IVehicleFeature_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleFeature
		{
			PocoInterface = value
		};
	}

	public IVehicleFeature_SetValue ToSetValue()
	{
		return new IVehicleFeature_SetValue
		{
			Type = Type
		};
	}
}
