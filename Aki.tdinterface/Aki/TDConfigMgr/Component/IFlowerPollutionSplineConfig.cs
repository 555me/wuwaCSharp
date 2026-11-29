using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFlowerPollutionSplineConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IFlowerPollutionSplineConfig? FbInstance;

	protected IFlowerPollutionSplineConfig_SetValue? PocoInterface;

	public virtual List<int> SplineEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityIds;
			}
			return PocoInterface?.SplineEntityIds;
		}
		set
		{
			GetOrCreatePoco().SplineEntityIds = value;
		}
	}

	private IFlowerPollutionSplineConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowerPollutionSplineConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowerPollutionSplineConfig_SetValue());
	}

	public static IFlowerPollutionSplineConfig Create(Aki.TDConfigMgr.Component.Fb.IFlowerPollutionSplineConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowerPollutionSplineConfig
		{
			FbInstance = instance
		};
	}

	public static IFlowerPollutionSplineConfig CreateFromSetValue(IFlowerPollutionSplineConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowerPollutionSplineConfig
		{
			PocoInterface = value
		};
	}

	public IFlowerPollutionSplineConfig_SetValue ToSetValue()
	{
		return new IFlowerPollutionSplineConfig_SetValue
		{
			SplineEntityIds = SplineEntityIds
		};
	}
}
