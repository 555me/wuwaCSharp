using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVarContext
{
	protected Aki.TDConfigMgr.Action.Fb.IVarContext? FbInstance;

	protected IVarContext_SetValue? PocoInterface;

	public virtual EVarContext Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EVarContext)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVarContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVarContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVarContext_SetValue());
	}

	public static IVarContext Create(Aki.TDConfigMgr.Action.Fb.IVarContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVarContext
		{
			FbInstance = instance
		};
	}

	public static IVarContext CreateFromSetValue(IVarContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVarContext
		{
			PocoInterface = value
		};
	}

	public IVarContext_SetValue ToSetValue()
	{
		return new IVarContext_SetValue
		{
			Type = Type
		};
	}
}
