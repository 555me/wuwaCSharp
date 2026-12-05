using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBpActorFuncTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.IBpActorFuncTypeBase? FbInstance;

	protected IBpActorFuncTypeBase_SetValue? PocoInterface;

	public virtual EBpActorFuncType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBpActorFuncType.CarPaintChange;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBpActorFuncTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBpActorFuncTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBpActorFuncTypeBase_SetValue());
	}

	public static IBpActorFuncTypeBase Create(Aki.TDConfigMgr.Action.Fb.IBpActorFuncTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBpActorFuncTypeBase
		{
			FbInstance = instance
		};
	}

	public static IBpActorFuncTypeBase CreateFromSetValue(IBpActorFuncTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBpActorFuncTypeBase
		{
			PocoInterface = value
		};
	}

	public IBpActorFuncTypeBase_SetValue ToSetValue()
	{
		return new IBpActorFuncTypeBase_SetValue
		{
			Type = Type
		};
	}
}
