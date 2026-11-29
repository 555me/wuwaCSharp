using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowActionContext : IActionContextType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlowActionContext? FbInstance;

	protected new IFlowActionContext_SetValue? PocoInterface;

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

	private IFlowActionContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowActionContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowActionContext_SetValue());
	}

	public static IFlowActionContext Create(Aki.TDConfigMgr.Action.Fb.IFlowActionContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowActionContext
		{
			FbInstance = instance
		};
	}

	public static IFlowActionContext CreateFromSetValue(IFlowActionContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowActionContext
		{
			PocoInterface = value
		};
	}

	public new IFlowActionContext_SetValue ToSetValue()
	{
		return new IFlowActionContext_SetValue
		{
			Type = Type
		};
	}
}
