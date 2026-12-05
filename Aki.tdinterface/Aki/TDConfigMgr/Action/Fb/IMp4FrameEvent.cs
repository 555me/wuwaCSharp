using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMp4FrameEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMp4FrameEvent Instance;

	private List<ActionInfo> _EventActionsCache;

	private bool _EventActionsInited;

	public virtual float Second => Instance.Second;

	public virtual List<ActionInfo> EventActions
	{
		get
		{
			if (_EventActionsInited)
			{
				return _EventActionsCache;
			}
			_EventActionsInited = true;
			int eventActionsLength = Instance.EventActionsLength;
			_EventActionsCache = new List<ActionInfo>(eventActionsLength);
			for (int i = 0; i < eventActionsLength; i++)
			{
				_EventActionsCache.Add(ActionInfo.Create(Instance.EventActions(i)));
			}
			return _EventActionsCache;
		}
	}

	public static IMp4FrameEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.IMp4FrameEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMp4FrameEvent
		{
			Instance = instance.Value
		};
	}
}
