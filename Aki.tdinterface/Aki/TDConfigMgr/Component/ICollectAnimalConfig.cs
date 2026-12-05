using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICollectAnimalConfig : ISpecialAnimalTypeConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.ICollectAnimalConfig? FbInstance;

	protected new ICollectAnimalConfig_SetValue? PocoInterface;

	private List<ICollectAnimalPartsConfig> _PartsMapCache;

	private bool _PartsMapInited;

	public override ESpecialAnimalType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialAnimalType.CollectAnimal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ICollectAnimalPartsConfig> PartsMap
	{
		get
		{
			if (_PartsMapInited)
			{
				return _PartsMapCache;
			}
			_PartsMapInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ICollectAnimalPartsConfig> partsMap = FbInstance.PartsMap;
				if (partsMap != null)
				{
					_PartsMapCache = new List<ICollectAnimalPartsConfig>(partsMap.Count);
					for (int i = 0; i < partsMap.Count; i++)
					{
						_PartsMapCache.Add(ICollectAnimalPartsConfig.Create(partsMap[i]));
					}
				}
			}
			else
			{
				_PartsMapCache = PocoInterface?.PartsMap;
			}
			return _PartsMapCache;
		}
		set
		{
			GetOrCreatePoco().PartsMap = value;
			_PartsMapInited = false;
		}
	}

	private ICollectAnimalConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICollectAnimalConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICollectAnimalConfig_SetValue());
	}

	public static ICollectAnimalConfig Create(Aki.TDConfigMgr.Component.Fb.ICollectAnimalConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICollectAnimalConfig
		{
			FbInstance = instance
		};
	}

	public static ICollectAnimalConfig CreateFromSetValue(ICollectAnimalConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICollectAnimalConfig
		{
			PocoInterface = value
		};
	}

	public new ICollectAnimalConfig_SetValue ToSetValue()
	{
		return new ICollectAnimalConfig_SetValue
		{
			Type = Type,
			PartsMap = PartsMap
		};
	}
}
