using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientEventTarget
{
	protected Aki.TDConfigMgr.Action.Fb.IClientEventTarget? FbInstance;

	protected IClientEventTarget_SetValue? PocoInterface;

	public virtual EClientEventTarget Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientEventTarget.Self;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IClientEventTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientEventTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientEventTarget_SetValue());
	}

	public static IClientEventTarget Create(Aki.TDConfigMgr.Action.Fb.IClientEventTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientEventTarget
		{
			FbInstance = instance
		};
	}

	public static IClientEventTarget CreateFromSetValue(IClientEventTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientEventTarget
		{
			PocoInterface = value
		};
	}

	public IClientEventTarget_SetValue ToSetValue()
	{
		return new IClientEventTarget_SetValue
		{
			Type = Type
		};
	}
}
