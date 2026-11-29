using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPerformerRangeBoundaryActionTrigger
{
	protected Aki.TDConfigMgr.Action.Fb.IPerformerRangeBoundaryActionTrigger? FbInstance;

	protected IPerformerRangeBoundaryActionTrigger_SetValue? PocoInterface;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public virtual int Range
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Range;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Range;
		}
		set
		{
			GetOrCreatePoco().Range = value;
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

	private IPerformerRangeBoundaryActionTrigger_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPerformerRangeBoundaryActionTrigger 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPerformerRangeBoundaryActionTrigger_SetValue());
	}

	public static IPerformerRangeBoundaryActionTrigger Create(Aki.TDConfigMgr.Action.Fb.IPerformerRangeBoundaryActionTrigger? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPerformerRangeBoundaryActionTrigger
		{
			FbInstance = instance
		};
	}

	public static IPerformerRangeBoundaryActionTrigger CreateFromSetValue(IPerformerRangeBoundaryActionTrigger_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPerformerRangeBoundaryActionTrigger
		{
			PocoInterface = value
		};
	}

	public IPerformerRangeBoundaryActionTrigger_SetValue ToSetValue()
	{
		return new IPerformerRangeBoundaryActionTrigger_SetValue
		{
			Range = Range,
			Actions = Actions
		};
	}
}
