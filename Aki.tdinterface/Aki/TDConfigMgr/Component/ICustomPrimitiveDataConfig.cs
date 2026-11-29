using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICustomPrimitiveDataConfig : IProceduralMaterialType
{
	protected new Aki.TDConfigMgr.Component.Fb.ICustomPrimitiveDataConfig? FbInstance;

	protected new ICustomPrimitiveDataConfig_SetValue? PocoInterface;

	private List<ICustomPrimitiveMapping> _PrimitiveConfigsCache;

	private bool _PrimitiveConfigsInited;

	public override EProceduralMaterialType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EProceduralMaterialType.CustomPrimitiveData;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ICustomPrimitiveMapping> PrimitiveConfigs
	{
		get
		{
			if (_PrimitiveConfigsInited)
			{
				return _PrimitiveConfigsCache;
			}
			_PrimitiveConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ICustomPrimitiveMapping> primitiveConfigs = FbInstance.PrimitiveConfigs;
				if (primitiveConfigs != null)
				{
					_PrimitiveConfigsCache = new List<ICustomPrimitiveMapping>(primitiveConfigs.Count);
					for (int i = 0; i < primitiveConfigs.Count; i++)
					{
						_PrimitiveConfigsCache.Add(ICustomPrimitiveMapping.Create(primitiveConfigs[i]));
					}
				}
			}
			else
			{
				_PrimitiveConfigsCache = PocoInterface?.PrimitiveConfigs;
			}
			return _PrimitiveConfigsCache;
		}
		set
		{
			GetOrCreatePoco().PrimitiveConfigs = value;
			_PrimitiveConfigsInited = false;
		}
	}

	public virtual bool? IsChildEffective
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsChildEffective;
			}
			return PocoInterface?.IsChildEffective;
		}
		set
		{
			GetOrCreatePoco().IsChildEffective = value;
		}
	}

	private ICustomPrimitiveDataConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomPrimitiveDataConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomPrimitiveDataConfig_SetValue());
	}

	public static ICustomPrimitiveDataConfig Create(Aki.TDConfigMgr.Component.Fb.ICustomPrimitiveDataConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomPrimitiveDataConfig
		{
			FbInstance = instance
		};
	}

	public static ICustomPrimitiveDataConfig CreateFromSetValue(ICustomPrimitiveDataConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomPrimitiveDataConfig
		{
			PocoInterface = value
		};
	}

	public new ICustomPrimitiveDataConfig_SetValue ToSetValue()
	{
		return new ICustomPrimitiveDataConfig_SetValue
		{
			Type = Type,
			PrimitiveConfigs = PrimitiveConfigs,
			IsChildEffective = IsChildEffective
		};
	}
}
