using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TrampleUe5Component : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.TrampleUe5Component? FbInstance;

	protected new TrampleUe5Component_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _TriggerActionsCache;

	private bool _TriggerActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _RecoveryActionsCache;

	private bool _RecoveryActionsInited;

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

	public virtual bool IsDisposable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDisposable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsDisposable;
		}
		set
		{
			GetOrCreatePoco().IsDisposable = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> TriggerActions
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
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> triggerActions = FbInstance.TriggerActions;
				if (triggerActions != null)
				{
					_TriggerActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(triggerActions.Count);
					for (int i = 0; i < triggerActions.Count; i++)
					{
						_TriggerActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(triggerActions[i]));
					}
				}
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

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> RecoveryActions
	{
		get
		{
			if (_RecoveryActionsInited)
			{
				return _RecoveryActionsCache;
			}
			_RecoveryActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> recoveryActions = FbInstance.RecoveryActions;
				if (recoveryActions != null)
				{
					_RecoveryActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(recoveryActions.Count);
					for (int i = 0; i < recoveryActions.Count; i++)
					{
						_RecoveryActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(recoveryActions[i]));
					}
				}
			}
			else
			{
				_RecoveryActionsCache = PocoInterface?.RecoveryActions;
			}
			return _RecoveryActionsCache;
		}
		set
		{
			GetOrCreatePoco().RecoveryActions = value;
			_RecoveryActionsInited = false;
		}
	}

	private TrampleUe5Component_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TrampleUe5Component 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TrampleUe5Component_SetValue());
	}

	public static TrampleUe5Component Create(Aki.TDConfigMgr.Component.Fb.TrampleUe5Component? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TrampleUe5Component
		{
			FbInstance = instance
		};
	}

	public static TrampleUe5Component CreateFromSetValue(TrampleUe5Component_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TrampleUe5Component
		{
			PocoInterface = value
		};
	}

	public new TrampleUe5Component_SetValue ToSetValue()
	{
		return new TrampleUe5Component_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			IsDisposable = IsDisposable,
			TriggerActions = TriggerActions,
			RecoveryActions = RecoveryActions
		};
	}
}
