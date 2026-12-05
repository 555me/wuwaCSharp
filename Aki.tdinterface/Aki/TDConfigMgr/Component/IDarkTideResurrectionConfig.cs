using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDarkTideResurrectionConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IDarkTideResurrectionConfig? FbInstance;

	protected IDarkTideResurrectionConfig_SetValue? PocoInterface;

	public virtual List<int>? RangeEntities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RangeEntities;
			}
			return PocoInterface?.RangeEntities;
		}
		set
		{
			GetOrCreatePoco().RangeEntities = value;
		}
	}

	private IDarkTideResurrectionConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideResurrectionConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideResurrectionConfig_SetValue());
	}

	public static IDarkTideResurrectionConfig Create(Aki.TDConfigMgr.Component.Fb.IDarkTideResurrectionConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideResurrectionConfig
		{
			FbInstance = instance
		};
	}

	public static IDarkTideResurrectionConfig CreateFromSetValue(IDarkTideResurrectionConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideResurrectionConfig
		{
			PocoInterface = value
		};
	}

	public IDarkTideResurrectionConfig_SetValue ToSetValue()
	{
		return new IDarkTideResurrectionConfig_SetValue
		{
			RangeEntities = RangeEntities
		};
	}
}
