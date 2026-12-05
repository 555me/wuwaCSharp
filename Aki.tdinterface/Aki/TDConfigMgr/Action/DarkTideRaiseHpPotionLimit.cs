using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DarkTideRaiseHpPotionLimit : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DarkTideRaiseHpPotionLimit? FbInstance;

	protected DarkTideRaiseHpPotionLimit_SetValue? PocoInterface;

	public virtual int RaiseValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RaiseValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RaiseValue;
		}
		set
		{
			GetOrCreatePoco().RaiseValue = value;
		}
	}

	private DarkTideRaiseHpPotionLimit_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DarkTideRaiseHpPotionLimit 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DarkTideRaiseHpPotionLimit_SetValue());
	}

	public static DarkTideRaiseHpPotionLimit Create(Aki.TDConfigMgr.Action.Fb.DarkTideRaiseHpPotionLimit? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DarkTideRaiseHpPotionLimit
		{
			FbInstance = instance
		};
	}

	public static DarkTideRaiseHpPotionLimit CreateFromSetValue(DarkTideRaiseHpPotionLimit_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DarkTideRaiseHpPotionLimit
		{
			PocoInterface = value
		};
	}

	public DarkTideRaiseHpPotionLimit_SetValue ToSetValue()
	{
		return new DarkTideRaiseHpPotionLimit_SetValue
		{
			RaiseValue = RaiseValue
		};
	}
}
