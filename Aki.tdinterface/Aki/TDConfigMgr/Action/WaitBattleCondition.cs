using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class WaitBattleCondition : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.WaitBattleCondition? FbInstance;

	protected WaitBattleCondition_SetValue? PocoInterface;

	private IDetectBattleTag _StateOptionCache;

	private bool _StateOptionInited;

	public virtual IDetectBattleTag StateOption
	{
		get
		{
			if (_StateOptionInited)
			{
				return _StateOptionCache;
			}
			_StateOptionInited = true;
			if (FbInstance != null)
			{
				_StateOptionCache = IDetectBattleTag.Create(FbInstance.StateOption);
			}
			else
			{
				_StateOptionCache = PocoInterface?.StateOption;
			}
			return _StateOptionCache;
		}
		set
		{
			GetOrCreatePoco().StateOption = value;
			_StateOptionInited = false;
		}
	}

	private WaitBattleCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("WaitBattleCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new WaitBattleCondition_SetValue());
	}

	public static WaitBattleCondition Create(Aki.TDConfigMgr.Action.Fb.WaitBattleCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new WaitBattleCondition
		{
			FbInstance = instance
		};
	}

	public static WaitBattleCondition CreateFromSetValue(WaitBattleCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new WaitBattleCondition
		{
			PocoInterface = value
		};
	}

	public WaitBattleCondition_SetValue ToSetValue()
	{
		return new WaitBattleCondition_SetValue
		{
			StateOption = StateOption
		};
	}
}
