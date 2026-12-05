using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFunction
{
	protected Aki.TDConfigMgr.Action.Fb.IFunction? FbInstance;

	protected IFunction_SetValue? PocoInterface;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public virtual string Name
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Name;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Name;
		}
		set
		{
			GetOrCreatePoco().Name = value;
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

	private IFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFunction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFunction_SetValue());
	}

	public static IFunction Create(Aki.TDConfigMgr.Action.Fb.IFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFunction
		{
			FbInstance = instance
		};
	}

	public static IFunction CreateFromSetValue(IFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFunction
		{
			PocoInterface = value
		};
	}

	public IFunction_SetValue ToSetValue()
	{
		return new IFunction_SetValue
		{
			Name = Name,
			Actions = Actions
		};
	}
}
