using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneItemEventConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemEventConfig Instance;

	private List<ISceneItemSequenceEventData>? _SequenceEventsCache;

	private bool _SequenceEventsInited;

	public virtual string EntityStateTagName => Instance.EntityStateTagName;

	public virtual List<ISceneItemSequenceEventData>? SequenceEvents
	{
		get
		{
			if (_SequenceEventsInited)
			{
				return _SequenceEventsCache;
			}
			_SequenceEventsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int sequenceEventsLength = Instance.SequenceEventsLength;
			_SequenceEventsCache = new List<ISceneItemSequenceEventData>(sequenceEventsLength);
			for (int i = 0; i < sequenceEventsLength; i++)
			{
				_SequenceEventsCache.Add(ISceneItemSequenceEventData.Create(Instance.SequenceEvents(i)));
			}
			return _SequenceEventsCache;
		}
	}

	public static ISceneItemEventConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemEventConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneItemEventConfig
		{
			Instance = instance.Value
		};
	}
}
