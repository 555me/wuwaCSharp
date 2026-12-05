using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IShowTalkFrameEvent
{
	protected Aki.TDConfigMgr.Action.Fb.IShowTalkFrameEvent? FbInstance;

	protected IShowTalkFrameEvent_SetValue? PocoInterface;

	private ISequenceFrameEvent _FrameEventCache;

	private bool _FrameEventInited;

	private IShowTalkFrameEventPosition _PositionCache;

	private bool _PositionInited;

	public virtual ISequenceFrameEvent FrameEvent
	{
		get
		{
			if (_FrameEventInited)
			{
				return _FrameEventCache;
			}
			_FrameEventInited = true;
			if (FbInstance != null)
			{
				_FrameEventCache = ISequenceFrameEvent.Create(FbInstance.FrameEvent);
			}
			else
			{
				_FrameEventCache = PocoInterface?.FrameEvent;
			}
			return _FrameEventCache;
		}
		set
		{
			GetOrCreatePoco().FrameEvent = value;
			_FrameEventInited = false;
		}
	}

	public virtual IShowTalkFrameEventPosition Position
	{
		get
		{
			if (_PositionInited)
			{
				return _PositionCache;
			}
			_PositionInited = true;
			if (FbInstance != null)
			{
				_PositionCache = IShowTalkFrameEventPosition.Create(FbInstance.Position);
			}
			else
			{
				_PositionCache = PocoInterface?.Position;
			}
			return _PositionCache;
		}
		set
		{
			GetOrCreatePoco().Position = value;
			_PositionInited = false;
		}
	}

	private IShowTalkFrameEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowTalkFrameEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowTalkFrameEvent_SetValue());
	}

	public static IShowTalkFrameEvent Create(Aki.TDConfigMgr.Action.Fb.IShowTalkFrameEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowTalkFrameEvent
		{
			FbInstance = instance
		};
	}

	public static IShowTalkFrameEvent CreateFromSetValue(IShowTalkFrameEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowTalkFrameEvent
		{
			PocoInterface = value
		};
	}

	public IShowTalkFrameEvent_SetValue ToSetValue()
	{
		return new IShowTalkFrameEvent_SetValue
		{
			FrameEvent = FrameEvent,
			Position = Position
		};
	}
}
