using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RequestSystemFunction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RequestSystemFunction? FbInstance;

	protected RequestSystemFunction_SetValue? PocoInterface;

	private IBuyGoods _SystemFunctionCache;

	private bool _SystemFunctionInited;

	public virtual IBuyGoods SystemFunction
	{
		get
		{
			if (_SystemFunctionInited)
			{
				return _SystemFunctionCache;
			}
			_SystemFunctionInited = true;
			if (FbInstance != null)
			{
				_SystemFunctionCache = IBuyGoods.Create(FbInstance.SystemFunction);
			}
			else
			{
				_SystemFunctionCache = PocoInterface?.SystemFunction;
			}
			return _SystemFunctionCache;
		}
		set
		{
			GetOrCreatePoco().SystemFunction = value;
			_SystemFunctionInited = false;
		}
	}

	private RequestSystemFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RequestSystemFunction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RequestSystemFunction_SetValue());
	}

	public static RequestSystemFunction Create(Aki.TDConfigMgr.Action.Fb.RequestSystemFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RequestSystemFunction
		{
			FbInstance = instance
		};
	}

	public static RequestSystemFunction CreateFromSetValue(RequestSystemFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RequestSystemFunction
		{
			PocoInterface = value
		};
	}

	public RequestSystemFunction_SetValue ToSetValue()
	{
		return new RequestSystemFunction_SetValue
		{
			SystemFunction = SystemFunction
		};
	}
}
