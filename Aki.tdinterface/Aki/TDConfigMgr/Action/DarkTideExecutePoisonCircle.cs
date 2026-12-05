using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DarkTideExecutePoisonCircle : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DarkTideExecutePoisonCircle? FbInstance;

	protected DarkTideExecutePoisonCircle_SetValue? PocoInterface;

	public virtual EPoisonCircleOperationType OperationType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OperationType;
			}
			if (PocoInterface == null)
			{
				return EPoisonCircleOperationType.Start;
			}
			return PocoInterface.OperationType;
		}
		set
		{
			GetOrCreatePoco().OperationType = value;
		}
	}

	private DarkTideExecutePoisonCircle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DarkTideExecutePoisonCircle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DarkTideExecutePoisonCircle_SetValue());
	}

	public static DarkTideExecutePoisonCircle Create(Aki.TDConfigMgr.Action.Fb.DarkTideExecutePoisonCircle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DarkTideExecutePoisonCircle
		{
			FbInstance = instance
		};
	}

	public static DarkTideExecutePoisonCircle CreateFromSetValue(DarkTideExecutePoisonCircle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DarkTideExecutePoisonCircle
		{
			PocoInterface = value
		};
	}

	public DarkTideExecutePoisonCircle_SetValue ToSetValue()
	{
		return new DarkTideExecutePoisonCircle_SetValue
		{
			OperationType = OperationType
		};
	}
}
