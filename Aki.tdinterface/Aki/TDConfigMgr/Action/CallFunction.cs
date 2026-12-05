using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class CallFunction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.CallFunction? FbInstance;

	protected CallFunction_SetValue? PocoInterface;

	public virtual string Name
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Name;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Name;
		}
		set
		{
			GetOrCreatePoco().Name = value;
		}
	}

	private CallFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CallFunction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CallFunction_SetValue());
	}

	public static CallFunction Create(Aki.TDConfigMgr.Action.Fb.CallFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CallFunction
		{
			FbInstance = instance
		};
	}

	public static CallFunction CreateFromSetValue(CallFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CallFunction
		{
			PocoInterface = value
		};
	}

	public CallFunction_SetValue ToSetValue()
	{
		return new CallFunction_SetValue
		{
			Name = Name
		};
	}
}
