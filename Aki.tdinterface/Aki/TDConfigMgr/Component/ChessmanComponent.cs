using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ChessmanComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ChessmanComponent? FbInstance;

	protected new ChessmanComponent_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _StartMovingActionsCache;

	private bool _StartMovingActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _EndMovingActionsCache;

	private bool _EndMovingActionsInited;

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

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? StartMovingActions
	{
		get
		{
			if (_StartMovingActionsInited)
			{
				return _StartMovingActionsCache;
			}
			_StartMovingActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> startMovingActions = FbInstance.StartMovingActions;
				if (startMovingActions != null)
				{
					_StartMovingActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(startMovingActions.Count);
					for (int i = 0; i < startMovingActions.Count; i++)
					{
						_StartMovingActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(startMovingActions[i]));
					}
				}
			}
			else
			{
				_StartMovingActionsCache = PocoInterface?.StartMovingActions;
			}
			return _StartMovingActionsCache;
		}
		set
		{
			GetOrCreatePoco().StartMovingActions = value;
			_StartMovingActionsInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? EndMovingActions
	{
		get
		{
			if (_EndMovingActionsInited)
			{
				return _EndMovingActionsCache;
			}
			_EndMovingActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> endMovingActions = FbInstance.EndMovingActions;
				if (endMovingActions != null)
				{
					_EndMovingActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(endMovingActions.Count);
					for (int i = 0; i < endMovingActions.Count; i++)
					{
						_EndMovingActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(endMovingActions[i]));
					}
				}
			}
			else
			{
				_EndMovingActionsCache = PocoInterface?.EndMovingActions;
			}
			return _EndMovingActionsCache;
		}
		set
		{
			GetOrCreatePoco().EndMovingActions = value;
			_EndMovingActionsInited = false;
		}
	}

	private ChessmanComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChessmanComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChessmanComponent_SetValue());
	}

	public static ChessmanComponent Create(Aki.TDConfigMgr.Component.Fb.ChessmanComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChessmanComponent
		{
			FbInstance = instance
		};
	}

	public static ChessmanComponent CreateFromSetValue(ChessmanComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChessmanComponent
		{
			PocoInterface = value
		};
	}

	public new ChessmanComponent_SetValue ToSetValue()
	{
		return new ChessmanComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			StartMovingActions = StartMovingActions,
			EndMovingActions = EndMovingActions
		};
	}
}
