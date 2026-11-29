using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInteractActions : IInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IInteractActions? FbInstance;

	protected new IInteractActions_SetValue? PocoInterface;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public override EInteractOption Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractOption.Flow;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ActionInfo> Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> actions = FbInstance.Actions;
				if (actions != null)
				{
					_ActionsCache = new List<ActionInfo>(actions.Count);
					for (int i = 0; i < actions.Count; i++)
					{
						_ActionsCache.Add(ActionInfo.Create(actions[i]));
					}
				}
			}
			else
			{
				_ActionsCache = PocoInterface?.Actions;
			}
			return _ActionsCache;
		}
		set
		{
			GetOrCreatePoco().Actions = value;
			_ActionsInited = false;
		}
	}

	private IInteractActions_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractActions 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractActions_SetValue());
	}

	public static IInteractActions Create(Aki.TDConfigMgr.Action.Fb.IInteractActions? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractActions
		{
			FbInstance = instance
		};
	}

	public static IInteractActions CreateFromSetValue(IInteractActions_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractActions
		{
			PocoInterface = value
		};
	}

	public new IInteractActions_SetValue ToSetValue()
	{
		return new IInteractActions_SetValue
		{
			Type = Type,
			Actions = Actions
		};
	}
}
