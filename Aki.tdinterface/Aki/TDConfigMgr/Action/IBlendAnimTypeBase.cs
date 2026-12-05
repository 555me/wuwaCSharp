using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBlendAnimTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.IBlendAnimTypeBase? FbInstance;

	protected IBlendAnimTypeBase_SetValue? PocoInterface;

	public virtual EBlendAnimType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBlendAnimType.StateMachine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBlendAnimTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBlendAnimTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBlendAnimTypeBase_SetValue());
	}

	public static IBlendAnimTypeBase Create(Aki.TDConfigMgr.Action.Fb.IBlendAnimTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBlendAnimTypeBase
		{
			FbInstance = instance
		};
	}

	public static IBlendAnimTypeBase CreateFromSetValue(IBlendAnimTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBlendAnimTypeBase
		{
			PocoInterface = value
		};
	}

	public IBlendAnimTypeBase_SetValue ToSetValue()
	{
		return new IBlendAnimTypeBase_SetValue
		{
			Type = Type
		};
	}
}
