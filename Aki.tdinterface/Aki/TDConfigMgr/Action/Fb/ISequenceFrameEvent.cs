using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISequenceFrameEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISequenceFrameEvent Instance;

	private List<ActionInfo> _EventActionsCache;

	private bool _EventActionsInited;

	public virtual string EventKey => Instance.EventKey;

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

	public static ISequenceFrameEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.ISequenceFrameEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISequenceFrameEvent
		{
			Instance = instance.Value
		};
	}
}
