using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.LevelListeners;

public class LevelConditionListenerCheckEntitySelfDirection : LevelListenerBase
{
	private void EventHandle()
	{
		Callback?.Invoke(ClientEventContext.Create(EEventName.OnEntitySelfDirectionUpdate));
	}

	protected override void OnListen(object listeningInfo, TListenerCallbackFunc callback, GeneralContext? context = null, params object[] otherParams)
	{
		EntityHandle? entityHandle = LevelGamePlayUtils.GetEntityHandle(null, context);
		WorldEntity worldEntity = entityHandle?.Entity;
		if (entityHandle != null && entityHandle.Valid && worldEntity != null && ((ObjectBase)worldEntity).Valid && !EventSystem.Instance.HasWithTarget(worldEntity, EEventName.OnEntitySelfDirectionUpdate, EventHandle))
		{
			EventSystem.Instance.AddWithTargetUseHoldKey(this, worldEntity, EEventName.OnEntitySelfDirectionUpdate, EventHandle);
		}
	}

	protected override void OnUnListen()
	{
		EventSystem.Instance.RemoveAllTargetUseKey(this);
	}
}
