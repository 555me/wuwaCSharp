using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ReignsAddBuff : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ReignsAddBuff? FbInstance;

	protected ReignsAddBuff_SetValue? PocoInterface;

	public virtual int BuffId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BuffId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BuffId;
		}
		set
		{
			GetOrCreatePoco().BuffId = value;
		}
	}

	private ReignsAddBuff_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ReignsAddBuff 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ReignsAddBuff_SetValue());
	}

	public static ReignsAddBuff Create(Aki.TDConfigMgr.Action.Fb.ReignsAddBuff? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ReignsAddBuff
		{
			FbInstance = instance
		};
	}

	public static ReignsAddBuff CreateFromSetValue(ReignsAddBuff_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ReignsAddBuff
		{
			PocoInterface = value
		};
	}

	public ReignsAddBuff_SetValue ToSetValue()
	{
		return new ReignsAddBuff_SetValue
		{
			BuffId = BuffId
		};
	}
}
