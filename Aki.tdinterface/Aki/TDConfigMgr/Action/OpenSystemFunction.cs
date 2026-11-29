using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class OpenSystemFunction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.OpenSystemFunction? FbInstance;

	protected OpenSystemFunction_SetValue? PocoInterface;

	public virtual int FunctionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FunctionId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FunctionId;
		}
		set
		{
			GetOrCreatePoco().FunctionId = value;
		}
	}

	private OpenSystemFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("OpenSystemFunction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new OpenSystemFunction_SetValue());
	}

	public static OpenSystemFunction Create(Aki.TDConfigMgr.Action.Fb.OpenSystemFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new OpenSystemFunction
		{
			FbInstance = instance
		};
	}

	public static OpenSystemFunction CreateFromSetValue(OpenSystemFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new OpenSystemFunction
		{
			PocoInterface = value
		};
	}

	public OpenSystemFunction_SetValue ToSetValue()
	{
		return new OpenSystemFunction_SetValue
		{
			FunctionId = FunctionId
		};
	}
}
