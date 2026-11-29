using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDynamicLevelPlayTypeBase
{
	protected Aki.TDConfigMgr.Component.Fb.IDynamicLevelPlayTypeBase? FbInstance;

	protected IDynamicLevelPlayTypeBase_SetValue? PocoInterface;

	public virtual EDynamicLevelPlayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDynamicLevelPlayType.DarkTide;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDynamicLevelPlayTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDynamicLevelPlayTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicLevelPlayTypeBase_SetValue());
	}

	public static IDynamicLevelPlayTypeBase Create(Aki.TDConfigMgr.Component.Fb.IDynamicLevelPlayTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicLevelPlayTypeBase
		{
			FbInstance = instance
		};
	}

	public static IDynamicLevelPlayTypeBase CreateFromSetValue(IDynamicLevelPlayTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicLevelPlayTypeBase
		{
			PocoInterface = value
		};
	}

	public IDynamicLevelPlayTypeBase_SetValue ToSetValue()
	{
		return new IDynamicLevelPlayTypeBase_SetValue
		{
			Type = Type
		};
	}
}
