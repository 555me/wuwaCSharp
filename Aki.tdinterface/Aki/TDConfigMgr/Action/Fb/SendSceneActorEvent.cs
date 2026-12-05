using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SendSceneActorEvent : ActionParams
{
	private ISendSceneActorEvent Instance;

	private Aki.TDConfigMgr.Action.ISceneActorEvent _ActorEventCache;

	private bool _ActorEventInited;

	public virtual Aki.TDConfigMgr.Action.ISceneActorEvent ActorEvent
	{
		get
		{
			if (_ActorEventInited)
			{
				return _ActorEventCache;
			}
			_ActorEventInited = true;
			_ActorEventCache = ActionReadHelper.ReadSendSceneActorEvent_ActorEvent(Instance);
			return _ActorEventCache;
		}
	}

	public static SendSceneActorEvent Create(ISendSceneActorEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SendSceneActorEvent
		{
			Instance = instance.Value
		};
	}
}
