using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISystemOption
{
	protected Aki.TDConfigMgr.Action.Fb.ISystemOption? FbInstance;

	protected ISystemOption_SetValue? PocoInterface;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public virtual int? OptionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OptionId;
			}
			return PocoInterface?.OptionId;
		}
		set
		{
			GetOrCreatePoco().OptionId = value;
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

	private ISystemOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISystemOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISystemOption_SetValue());
	}

	public static ISystemOption Create(Aki.TDConfigMgr.Action.Fb.ISystemOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISystemOption
		{
			FbInstance = instance
		};
	}

	public static ISystemOption CreateFromSetValue(ISystemOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISystemOption
		{
			PocoInterface = value
		};
	}

	public ISystemOption_SetValue ToSetValue()
	{
		return new ISystemOption_SetValue
		{
			OptionId = OptionId,
			Actions = Actions
		};
	}
}
