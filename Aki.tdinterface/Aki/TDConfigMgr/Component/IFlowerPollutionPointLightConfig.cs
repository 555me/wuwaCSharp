using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFlowerPollutionPointLightConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IFlowerPollutionPointLightConfig? FbInstance;

	protected IFlowerPollutionPointLightConfig_SetValue? PocoInterface;

	private List<IPointLightOperations> _PointLightConfigCache;

	private bool _PointLightConfigInited;

	public virtual List<int> PointLightEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PointLightEntityIds;
			}
			return PocoInterface?.PointLightEntityIds;
		}
		set
		{
			GetOrCreatePoco().PointLightEntityIds = value;
		}
	}

	public virtual List<IPointLightOperations> PointLightConfig
	{
		get
		{
			if (_PointLightConfigInited)
			{
				return _PointLightConfigCache;
			}
			_PointLightConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPointLightOperations> pointLightConfig = FbInstance.PointLightConfig;
				if (pointLightConfig != null)
				{
					_PointLightConfigCache = new List<IPointLightOperations>(pointLightConfig.Count);
					for (int i = 0; i < pointLightConfig.Count; i++)
					{
						_PointLightConfigCache.Add(IPointLightOperations.Create(pointLightConfig[i]));
					}
				}
			}
			else
			{
				_PointLightConfigCache = PocoInterface?.PointLightConfig;
			}
			return _PointLightConfigCache;
		}
		set
		{
			GetOrCreatePoco().PointLightConfig = value;
			_PointLightConfigInited = false;
		}
	}

	private IFlowerPollutionPointLightConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowerPollutionPointLightConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowerPollutionPointLightConfig_SetValue());
	}

	public static IFlowerPollutionPointLightConfig Create(Aki.TDConfigMgr.Component.Fb.IFlowerPollutionPointLightConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowerPollutionPointLightConfig
		{
			FbInstance = instance
		};
	}

	public static IFlowerPollutionPointLightConfig CreateFromSetValue(IFlowerPollutionPointLightConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowerPollutionPointLightConfig
		{
			PocoInterface = value
		};
	}

	public IFlowerPollutionPointLightConfig_SetValue ToSetValue()
	{
		return new IFlowerPollutionPointLightConfig_SetValue
		{
			PointLightEntityIds = PointLightEntityIds,
			PointLightConfig = PointLightConfig
		};
	}
}
