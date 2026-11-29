using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISequenceFrameEvent
{
	protected Aki.TDConfigMgr.Action.Fb.ISequenceFrameEvent? FbInstance;

	protected ISequenceFrameEvent_SetValue? PocoInterface;

	private List<ActionInfo> _EventActionsCache;

	private bool _EventActionsInited;

	public virtual string EventKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EventKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EventKey;
		}
		set
		{
			GetOrCreatePoco().EventKey = value;
		}
	}

	public virtual List<ActionInfo> EventActions
	{
		get
		{
			if (_EventActionsInited)
			{
				return _EventActionsCache;
			}
			_EventActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> eventActions = FbInstance.EventActions;
				if (eventActions != null)
				{
					_EventActionsCache = new List<ActionInfo>(eventActions.Count);
					for (int i = 0; i < eventActions.Count; i++)
					{
						_EventActionsCache.Add(ActionInfo.Create(eventActions[i]));
					}
				}
			}
			else
			{
				_EventActionsCache = PocoInterface?.EventActions;
			}
			return _EventActionsCache;
		}
		set
		{
			GetOrCreatePoco().EventActions = value;
			_EventActionsInited = false;
		}
	}

	private ISequenceFrameEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISequenceFrameEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISequenceFrameEvent_SetValue());
	}

	public static ISequenceFrameEvent Create(Aki.TDConfigMgr.Action.Fb.ISequenceFrameEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISequenceFrameEvent
		{
			FbInstance = instance
		};
	}

	public static ISequenceFrameEvent CreateFromSetValue(ISequenceFrameEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISequenceFrameEvent
		{
			PocoInterface = value
		};
	}

	public ISequenceFrameEvent_SetValue ToSetValue()
	{
		return new ISequenceFrameEvent_SetValue
		{
			EventKey = EventKey,
			EventActions = EventActions
		};
	}
}
