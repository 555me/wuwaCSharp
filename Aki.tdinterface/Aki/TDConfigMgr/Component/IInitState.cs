using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInitState
{
	protected Aki.TDConfigMgr.Component.Fb.IInitState? FbInstance;

	protected IInitState_SetValue? PocoInterface;

	public virtual EInitStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInitStateType.Birth;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInitState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInitState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInitState_SetValue());
	}

	public static IInitState Create(Aki.TDConfigMgr.Component.Fb.IInitState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInitState
		{
			FbInstance = instance
		};
	}

	public static IInitState CreateFromSetValue(IInitState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInitState
		{
			PocoInterface = value
		};
	}

	public IInitState_SetValue ToSetValue()
	{
		return new IInitState_SetValue
		{
			Type = Type
		};
	}
}
