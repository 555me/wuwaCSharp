using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMp4FrameEvent
{
	protected Aki.TDConfigMgr.Action.Fb.IMp4FrameEvent? FbInstance;

	protected IMp4FrameEvent_SetValue? PocoInterface;

	private List<ActionInfo> _EventActionsCache;

	private bool _EventActionsInited;

	public virtual float Second
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Second;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Second;
		}
		set
		{
			GetOrCreatePoco().Second = value;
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

	private IMp4FrameEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMp4FrameEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMp4FrameEvent_SetValue());
	}

	public static IMp4FrameEvent Create(Aki.TDConfigMgr.Action.Fb.IMp4FrameEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMp4FrameEvent
		{
			FbInstance = instance
		};
	}

	public static IMp4FrameEvent CreateFromSetValue(IMp4FrameEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMp4FrameEvent
		{
			PocoInterface = value
		};
	}

	public IMp4FrameEvent_SetValue ToSetValue()
	{
		return new IMp4FrameEvent_SetValue
		{
			Second = Second,
			EventActions = EventActions
		};
	}
}
