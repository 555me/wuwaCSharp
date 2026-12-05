using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SwitcherComponent : InteractiveComponent
{
	protected new Aki.TDConfigMgr.Component.Fb.SwitcherComponent? FbInstance;

	protected new SwitcherComponent_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _OnActionsCache;

	private bool _OnActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _OffActionsCache;

	private bool _OffActionsInited;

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

	public override string Content
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Content;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Content;
		}
		set
		{
			GetOrCreatePoco().Content = value;
		}
	}

	public override string Icon
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Icon;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Icon;
		}
		set
		{
			GetOrCreatePoco().Icon = value;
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

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> OnActions
	{
		get
		{
			if (_OnActionsInited)
			{
				return _OnActionsCache;
			}
			_OnActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> onActions = FbInstance.OnActions;
				if (onActions != null)
				{
					_OnActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(onActions.Count);
					for (int i = 0; i < onActions.Count; i++)
					{
						_OnActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(onActions[i]));
					}
				}
			}
			else
			{
				_OnActionsCache = PocoInterface?.OnActions;
			}
			return _OnActionsCache;
		}
		set
		{
			GetOrCreatePoco().OnActions = value;
			_OnActionsInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> OffActions
	{
		get
		{
			if (_OffActionsInited)
			{
				return _OffActionsCache;
			}
			_OffActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> offActions = FbInstance.OffActions;
				if (offActions != null)
				{
					_OffActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(offActions.Count);
					for (int i = 0; i < offActions.Count; i++)
					{
						_OffActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(offActions[i]));
					}
				}
			}
			else
			{
				_OffActionsCache = PocoInterface?.OffActions;
			}
			return _OffActionsCache;
		}
		set
		{
			GetOrCreatePoco().OffActions = value;
			_OffActionsInited = false;
		}
	}

	private SwitcherComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SwitcherComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SwitcherComponent_SetValue());
	}

	public static SwitcherComponent Create(Aki.TDConfigMgr.Component.Fb.SwitcherComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SwitcherComponent
		{
			FbInstance = instance
		};
	}

	public static SwitcherComponent CreateFromSetValue(SwitcherComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SwitcherComponent
		{
			PocoInterface = value
		};
	}

	public new SwitcherComponent_SetValue ToSetValue()
	{
		return new SwitcherComponent_SetValue
		{
			Disabled = Disabled,
			Content = Content,
			Icon = Icon,
			EdIsLocked = EdIsLocked,
			OnActions = OnActions,
			OffActions = OffActions
		};
	}
}
