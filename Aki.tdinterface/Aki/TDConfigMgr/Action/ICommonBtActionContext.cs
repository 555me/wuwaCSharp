using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonBtActionContext : IActionContextType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonBtActionContext? FbInstance;

	protected new ICommonBtActionContext_SetValue? PocoInterface;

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

	private ICommonBtActionContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonBtActionContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonBtActionContext_SetValue());
	}

	public static ICommonBtActionContext Create(Aki.TDConfigMgr.Action.Fb.ICommonBtActionContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonBtActionContext
		{
			FbInstance = instance
		};
	}

	public static ICommonBtActionContext CreateFromSetValue(ICommonBtActionContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonBtActionContext
		{
			PocoInterface = value
		};
	}

	public new ICommonBtActionContext_SetValue ToSetValue()
	{
		return new ICommonBtActionContext_SetValue
		{
			Type = Type
		};
	}
}
