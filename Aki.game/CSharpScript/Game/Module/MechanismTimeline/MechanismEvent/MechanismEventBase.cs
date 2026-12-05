using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.Module.MechanismTimeline.MechanismEvent;

public class MechanismEventBase(IMechanismEventInfo eventInfo, MechanismEventContext context, SceneItemEventListenerComponent eventListenerComponent, bool isServerAction)
{
	public readonly IMechanismEventInfo EventInfo = eventInfo;

	public readonly MechanismEventContext Context = context;

	public readonly SceneItemEventListenerComponent EventListenerComponent = eventListenerComponent;

	public readonly bool IsServerAction = isServerAction;

	public string Type
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return EActionExtensions.ToEnumString(EventInfo.Info.Action.Name);
		}
	}

	public string SeqGuid => EventInfo.SeqGuid;

	public string EventName => EventInfo.Info.EventName;

	public int PlayerId => EventListenerComponent.GetPlayerId();

	public long CreatureDataId => EventListenerComponent.GetCreatureDataId();

	public void Dispose()
	{
		OnDispose();
	}

	public void Trigger()
	{
		OnTrigger(EventInfo.Info.Action.Params);
		if (IsServerAction)
		{
			MechanismTimelineController.Instance.RequestSceneItemSequenceFrameStart(PlayerId, CreatureDataId, SeqGuid, EventName);
		}
	}

	public void Start()
	{
		OnStart(EventInfo.Info.Action.Params);
		if (IsServerAction)
		{
			MechanismTimelineController.Instance.RequestSceneItemSequenceFrameStart(PlayerId, CreatureDataId, SeqGuid, EventName);
		}
	}

	public void Tick()
	{
		OnTick();
	}

	public void End()
	{
		OnEnd(EventInfo.Info.Action.Params);
		if (IsServerAction)
		{
			MechanismTimelineController.Instance.RequestSceneItemSequenceFrameEnd(PlayerId, CreatureDataId, SeqGuid, EventName);
		}
	}

	protected virtual void OnTrigger(ActionParams @params)
	{
	}

	protected virtual void OnStart(ActionParams @params)
	{
	}

	protected virtual void OnTick()
	{
	}

	protected virtual void OnEnd(ActionParams @params)
	{
	}

	protected virtual void OnDispose()
	{
	}
}
