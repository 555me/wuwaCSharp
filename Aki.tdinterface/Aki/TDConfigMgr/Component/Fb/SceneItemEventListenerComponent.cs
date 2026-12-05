using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SceneItemEventListenerComponent : IComponentBase
{
	private ISceneItemEventListenerComponent Instance;

	private List<ISceneItemEventConfig> _EventsCache;

	private bool _EventsInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<ISceneItemEventConfig> Events
	{
		get
		{
			if (_EventsInited)
			{
				return _EventsCache;
			}
			_EventsInited = true;
			int eventsLength = Instance.EventsLength;
			_EventsCache = new List<ISceneItemEventConfig>(eventsLength);
			for (int i = 0; i < eventsLength; i++)
			{
				_EventsCache.Add(ISceneItemEventConfig.Create(Instance.Events(i)));
			}
			return _EventsCache;
		}
	}

	public static SceneItemEventListenerComponent Create(ISceneItemEventListenerComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SceneItemEventListenerComponent
		{
			Instance = instance.Value
		};
	}
}
