using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableKey4Func : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableKey4Func? FbInstance;

	protected EnableKey4Func_SetValue? PocoInterface;

	public virtual bool IsEnable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsEnable;
		}
		set
		{
			GetOrCreatePoco().IsEnable = value;
		}
	}

	public virtual EEnableKey4FuncKey FuncKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FuncKey;
			}
			if (PocoInterface == null)
			{
				return EEnableKey4FuncKey.TimeScaled;
			}
			return PocoInterface.FuncKey;
		}
		set
		{
			GetOrCreatePoco().FuncKey = value;
		}
	}

	private EnableKey4Func_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnableKey4Func 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnableKey4Func_SetValue());
	}

	public static EnableKey4Func Create(Aki.TDConfigMgr.Action.Fb.EnableKey4Func? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableKey4Func
		{
			FbInstance = instance
		};
	}

	public static EnableKey4Func CreateFromSetValue(EnableKey4Func_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableKey4Func
		{
			PocoInterface = value
		};
	}

	public EnableKey4Func_SetValue ToSetValue()
	{
		return new EnableKey4Func_SetValue
		{
			IsEnable = IsEnable,
			FuncKey = FuncKey
		};
	}
}
