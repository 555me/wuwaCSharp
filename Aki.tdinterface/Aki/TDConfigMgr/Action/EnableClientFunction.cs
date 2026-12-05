using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableClientFunction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableClientFunction? FbInstance;

	protected EnableClientFunction_SetValue? PocoInterface;

	public virtual EEnableClientFunctionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableClientFunctionType.HealthBarDisplay;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private EnableClientFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnableClientFunction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnableClientFunction_SetValue());
	}

	public static EnableClientFunction Create(Aki.TDConfigMgr.Action.Fb.EnableClientFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableClientFunction
		{
			FbInstance = instance
		};
	}

	public static EnableClientFunction CreateFromSetValue(EnableClientFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableClientFunction
		{
			PocoInterface = value
		};
	}

	public EnableClientFunction_SetValue ToSetValue()
	{
		return new EnableClientFunction_SetValue
		{
			Type = Type
		};
	}
}
