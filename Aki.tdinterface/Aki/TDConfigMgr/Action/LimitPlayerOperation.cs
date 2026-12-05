using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class LimitPlayerOperation : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.LimitPlayerOperation? FbInstance;

	protected LimitPlayerOperation_SetValue? PocoInterface;

	public virtual ILimitPlayerOption Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			return PocoInterface?.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private LimitPlayerOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("LimitPlayerOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new LimitPlayerOperation_SetValue());
	}

	public static LimitPlayerOperation Create(Aki.TDConfigMgr.Action.Fb.LimitPlayerOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LimitPlayerOperation
		{
			FbInstance = instance
		};
	}

	public static LimitPlayerOperation CreateFromSetValue(LimitPlayerOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LimitPlayerOperation
		{
			PocoInterface = value
		};
	}

	public LimitPlayerOperation_SetValue ToSetValue()
	{
		return new LimitPlayerOperation_SetValue
		{
			Type = Type
		};
	}
}
