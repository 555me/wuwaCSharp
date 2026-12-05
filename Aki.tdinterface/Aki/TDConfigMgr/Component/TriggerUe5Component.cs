using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TriggerUe5Component : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.TriggerUe5Component? FbInstance;

	protected new TriggerUe5Component_SetValue? PocoInterface;

	private ITriggerActions _TriggerActionsCache;

	private bool _TriggerActionsInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual int MaxTriggerTimes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxTriggerTimes;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxTriggerTimes;
		}
		set
		{
			GetOrCreatePoco().MaxTriggerTimes = value;
		}
	}

	public virtual bool IsNotLoad
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsNotLoad;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsNotLoad;
		}
		set
		{
			GetOrCreatePoco().IsNotLoad = value;
		}
	}

	public virtual ITriggerActions TriggerActions
	{
		get
		{
			if (_TriggerActionsInited)
			{
				return _TriggerActionsCache;
			}
			_TriggerActionsInited = true;
			if (FbInstance != null)
			{
				_TriggerActionsCache = ITriggerActions.Create(FbInstance.TriggerActions);
			}
			else
			{
				_TriggerActionsCache = PocoInterface?.TriggerActions;
			}
			return _TriggerActionsCache;
		}
		set
		{
			GetOrCreatePoco().TriggerActions = value;
			_TriggerActionsInited = false;
		}
	}

	private TriggerUe5Component_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TriggerUe5Component 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TriggerUe5Component_SetValue());
	}

	public static TriggerUe5Component Create(Aki.TDConfigMgr.Component.Fb.TriggerUe5Component? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TriggerUe5Component
		{
			FbInstance = instance
		};
	}

	public static TriggerUe5Component CreateFromSetValue(TriggerUe5Component_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TriggerUe5Component
		{
			PocoInterface = value
		};
	}

	public new TriggerUe5Component_SetValue ToSetValue()
	{
		return new TriggerUe5Component_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			MaxTriggerTimes = MaxTriggerTimes,
			IsNotLoad = IsNotLoad,
			TriggerActions = TriggerActions
		};
	}
}
