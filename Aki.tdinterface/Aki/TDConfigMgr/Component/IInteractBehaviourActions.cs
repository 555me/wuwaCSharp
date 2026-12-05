using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractBehaviourActions : ILevelAIBehaviourBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IInteractBehaviourActions? FbInstance;

	protected new IInteractBehaviourActions_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public override ELevelAIBehaviourType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELevelAIBehaviourType.Spline;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> Actions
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
					_ActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(actions.Count);
					for (int i = 0; i < actions.Count; i++)
					{
						_ActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(actions[i]));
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

	private IInteractBehaviourActions_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractBehaviourActions 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractBehaviourActions_SetValue());
	}

	public static IInteractBehaviourActions Create(Aki.TDConfigMgr.Component.Fb.IInteractBehaviourActions? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractBehaviourActions
		{
			FbInstance = instance
		};
	}

	public static IInteractBehaviourActions CreateFromSetValue(IInteractBehaviourActions_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractBehaviourActions
		{
			PocoInterface = value
		};
	}

	public new IInteractBehaviourActions_SetValue ToSetValue()
	{
		return new IInteractBehaviourActions_SetValue
		{
			Type = Type,
			Actions = Actions
		};
	}
}
