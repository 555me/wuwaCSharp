using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEntityActionContext : IActionContextType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEntityActionContext? FbInstance;

	protected new IEntityActionContext_SetValue? PocoInterface;

	public new virtual string Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEntityActionContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityActionContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityActionContext_SetValue());
	}

	public static IEntityActionContext Create(Aki.TDConfigMgr.Action.Fb.IEntityActionContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityActionContext
		{
			FbInstance = instance
		};
	}

	public static IEntityActionContext CreateFromSetValue(IEntityActionContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityActionContext
		{
			PocoInterface = value
		};
	}

	public new IEntityActionContext_SetValue ToSetValue()
	{
		return new IEntityActionContext_SetValue
		{
			Type = Type
		};
	}
}
