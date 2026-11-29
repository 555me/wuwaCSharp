using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICsvActionContext : IActionContextType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICsvActionContext? FbInstance;

	protected new ICsvActionContext_SetValue? PocoInterface;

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

	private ICsvActionContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICsvActionContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICsvActionContext_SetValue());
	}

	public static ICsvActionContext Create(Aki.TDConfigMgr.Action.Fb.ICsvActionContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICsvActionContext
		{
			FbInstance = instance
		};
	}

	public static ICsvActionContext CreateFromSetValue(ICsvActionContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICsvActionContext
		{
			PocoInterface = value
		};
	}

	public new ICsvActionContext_SetValue ToSetValue()
	{
		return new ICsvActionContext_SetValue
		{
			Type = Type
		};
	}
}
