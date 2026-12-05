using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPickInteraction
{
	protected Aki.TDConfigMgr.Component.Fb.IPickInteraction? FbInstance;

	protected IPickInteraction_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _CheckedActionsCache;

	private bool _CheckedActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _UncheckedActionsCache;

	private bool _UncheckedActionsInited;

	public virtual EPickInteraction Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPickInteraction.ChessmanInteract;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? CheckedActions
	{
		get
		{
			if (_CheckedActionsInited)
			{
				return _CheckedActionsCache;
			}
			_CheckedActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> checkedActions = FbInstance.CheckedActions;
				if (checkedActions != null)
				{
					_CheckedActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(checkedActions.Count);
					for (int i = 0; i < checkedActions.Count; i++)
					{
						_CheckedActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(checkedActions[i]));
					}
				}
			}
			else
			{
				_CheckedActionsCache = PocoInterface?.CheckedActions;
			}
			return _CheckedActionsCache;
		}
		set
		{
			GetOrCreatePoco().CheckedActions = value;
			_CheckedActionsInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? UncheckedActions
	{
		get
		{
			if (_UncheckedActionsInited)
			{
				return _UncheckedActionsCache;
			}
			_UncheckedActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> uncheckedActions = FbInstance.UncheckedActions;
				if (uncheckedActions != null)
				{
					_UncheckedActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(uncheckedActions.Count);
					for (int i = 0; i < uncheckedActions.Count; i++)
					{
						_UncheckedActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(uncheckedActions[i]));
					}
				}
			}
			else
			{
				_UncheckedActionsCache = PocoInterface?.UncheckedActions;
			}
			return _UncheckedActionsCache;
		}
		set
		{
			GetOrCreatePoco().UncheckedActions = value;
			_UncheckedActionsInited = false;
		}
	}

	private IPickInteraction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPickInteraction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPickInteraction_SetValue());
	}

	public static IPickInteraction Create(Aki.TDConfigMgr.Component.Fb.IPickInteraction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPickInteraction
		{
			FbInstance = instance
		};
	}

	public static IPickInteraction CreateFromSetValue(IPickInteraction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPickInteraction
		{
			PocoInterface = value
		};
	}

	public IPickInteraction_SetValue ToSetValue()
	{
		return new IPickInteraction_SetValue
		{
			Type = Type,
			CheckedActions = CheckedActions,
			UncheckedActions = UncheckedActions
		};
	}
}
