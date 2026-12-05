using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ExecBpActorFunc : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ExecBpActorFunc? FbInstance;

	protected ExecBpActorFunc_SetValue? PocoInterface;

	public virtual IBpActorFuncTypeBase ExecFuncType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExecFuncType;
			}
			return PocoInterface?.ExecFuncType;
		}
		set
		{
			GetOrCreatePoco().ExecFuncType = value;
		}
	}

	private ExecBpActorFunc_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ExecBpActorFunc 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ExecBpActorFunc_SetValue());
	}

	public static ExecBpActorFunc Create(Aki.TDConfigMgr.Action.Fb.ExecBpActorFunc? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExecBpActorFunc
		{
			FbInstance = instance
		};
	}

	public static ExecBpActorFunc CreateFromSetValue(ExecBpActorFunc_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ExecBpActorFunc
		{
			PocoInterface = value
		};
	}

	public ExecBpActorFunc_SetValue ToSetValue()
	{
		return new ExecBpActorFunc_SetValue
		{
			ExecFuncType = ExecFuncType
		};
	}
}
