using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGmActionContext : IActionContextType
{
	protected new Aki.TDConfigMgr.Action.Fb.IGmActionContext? FbInstance;

	protected new IGmActionContext_SetValue? PocoInterface;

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

	private IGmActionContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGmActionContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGmActionContext_SetValue());
	}

	public static IGmActionContext Create(Aki.TDConfigMgr.Action.Fb.IGmActionContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGmActionContext
		{
			FbInstance = instance
		};
	}

	public static IGmActionContext CreateFromSetValue(IGmActionContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGmActionContext
		{
			PocoInterface = value
		};
	}

	public new IGmActionContext_SetValue ToSetValue()
	{
		return new IGmActionContext_SetValue
		{
			Type = Type
		};
	}
}
