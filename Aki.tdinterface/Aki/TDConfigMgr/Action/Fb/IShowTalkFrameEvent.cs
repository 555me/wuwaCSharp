using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IShowTalkFrameEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkFrameEvent Instance;

	private ISequenceFrameEvent? _FrameEventCache;

	private bool _FrameEventInited;

	private IShowTalkFrameEventPosition? _PositionCache;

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
			_FrameEventCache = ISequenceFrameEvent.Create(Instance.FrameEvent);
			return _FrameEventCache;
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
			_PositionCache = IShowTalkFrameEventPosition.Create(Instance.Position);
			return _PositionCache;
		}
	}

	public static IShowTalkFrameEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkFrameEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowTalkFrameEvent
		{
			Instance = instance.Value
		};
	}
}
