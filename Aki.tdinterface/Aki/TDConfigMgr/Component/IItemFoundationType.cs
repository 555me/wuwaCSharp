using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IItemFoundationType
{
	protected Aki.TDConfigMgr.Component.Fb.IItemFoundationType? FbInstance;

	protected IItemFoundationType_SetValue? PocoInterface;

	public virtual EItemFoundation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EItemFoundation.CategoryMatching;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IItemFoundationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IItemFoundationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IItemFoundationType_SetValue());
	}

	public static IItemFoundationType Create(Aki.TDConfigMgr.Component.Fb.IItemFoundationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IItemFoundationType
		{
			FbInstance = instance
		};
	}

	public static IItemFoundationType CreateFromSetValue(IItemFoundationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IItemFoundationType
		{
			PocoInterface = value
		};
	}

	public IItemFoundationType_SetValue ToSetValue()
	{
		return new IItemFoundationType_SetValue
		{
			Type = Type
		};
	}
}
