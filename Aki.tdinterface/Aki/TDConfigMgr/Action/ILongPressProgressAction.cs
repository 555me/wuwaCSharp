using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILongPressProgressAction
{
	protected Aki.TDConfigMgr.Action.Fb.ILongPressProgressAction? FbInstance;

	protected ILongPressProgressAction_SetValue? PocoInterface;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public virtual float Percentage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Percentage;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Percentage;
		}
		set
		{
			GetOrCreatePoco().Percentage = value;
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

	private ILongPressProgressAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILongPressProgressAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILongPressProgressAction_SetValue());
	}

	public static ILongPressProgressAction Create(Aki.TDConfigMgr.Action.Fb.ILongPressProgressAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILongPressProgressAction
		{
			FbInstance = instance
		};
	}

	public static ILongPressProgressAction CreateFromSetValue(ILongPressProgressAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILongPressProgressAction
		{
			PocoInterface = value
		};
	}

	public ILongPressProgressAction_SetValue ToSetValue()
	{
		return new ILongPressProgressAction_SetValue
		{
			Percentage = Percentage,
			Actions = Actions
		};
	}
}
