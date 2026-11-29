using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DarkTideRecoverHpPotion : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DarkTideRecoverHpPotion? FbInstance;

	protected DarkTideRecoverHpPotion_SetValue? PocoInterface;

	private IDarkTideHpPotionRecoverRefillFull _RecoverConfigCache;

	private bool _RecoverConfigInited;

	public virtual IDarkTideHpPotionRecoverRefillFull RecoverConfig
	{
		get
		{
			if (_RecoverConfigInited)
			{
				return _RecoverConfigCache;
			}
			_RecoverConfigInited = true;
			if (FbInstance != null)
			{
				_RecoverConfigCache = IDarkTideHpPotionRecoverRefillFull.Create(FbInstance.RecoverConfig);
			}
			else
			{
				_RecoverConfigCache = PocoInterface?.RecoverConfig;
			}
			return _RecoverConfigCache;
		}
		set
		{
			GetOrCreatePoco().RecoverConfig = value;
			_RecoverConfigInited = false;
		}
	}

	private DarkTideRecoverHpPotion_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DarkTideRecoverHpPotion 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DarkTideRecoverHpPotion_SetValue());
	}

	public static DarkTideRecoverHpPotion Create(Aki.TDConfigMgr.Action.Fb.DarkTideRecoverHpPotion? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DarkTideRecoverHpPotion
		{
			FbInstance = instance
		};
	}

	public static DarkTideRecoverHpPotion CreateFromSetValue(DarkTideRecoverHpPotion_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DarkTideRecoverHpPotion
		{
			PocoInterface = value
		};
	}

	public DarkTideRecoverHpPotion_SetValue ToSetValue()
	{
		return new DarkTideRecoverHpPotion_SetValue
		{
			RecoverConfig = RecoverConfig
		};
	}
}
