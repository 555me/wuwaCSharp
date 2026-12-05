using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

internal class NpcWaitEntityTask
{
	public Entity? NpcEntity;

	public int PbDataIdToWait;

	public Nullable EntityType;

	public WaitEntityTask? WaitEntityTaskHandle;

	public ETaskPhase Phase;

	public NpcWaitEntityTask(Entity npcEntity, int pbDataId)
	{
		NpcEntity = npcEntity;
		PbDataIdToWait = pbDataId;
	}

	public void Start()
	{
		if (Phase == ETaskPhase.None && WaitEntityTaskHandle == null)
		{
			Phase = ETaskPhase.InProgress;
			WaitEntityTaskHandle = WaitEntityTask.CreateWithPbDataId("NpcWaitEntityTask.Start", PbDataIdToWait, OnEntityAdd, 30000, checkExist: false, waitUntil: true);
		}
	}

	public void Stop()
	{
		if (Phase != ETaskPhase.Succeeded)
		{
			if (Phase == ETaskPhase.InProgress)
			{
				Cancel();
			}
			return;
		}
		EntityHandle entityHandle = CreatureModel.Instance?.GetEntityByPbDataId(PbDataIdToWait);
		if (entityHandle != null && entityHandle.Valid)
		{
			TryReset((Entity)(object)entityHandle.Entity);
		}
	}

	public void Cancel()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if (WaitEntityTaskHandle != null)
		{
			WaitEntityTaskHandle.Cancel();
			return;
		}
		WorldEntity worldEntity = CreatureModel.Instance?.GetEntityByPbDataId(PbDataIdToWait)?.Entity;
		if (worldEntity != null && ((ObjectBase)worldEntity).Valid && (int)((Entity)worldEntity).GetComponent<CreatureDataComponent>().GetEntityType() == 5 && EventSystem.Instance.HasWithTarget(worldEntity, EEventName.OnSceneInteractionLoadCompleted, OnSceneItemLoadComplete))
		{
			EventSystem.Instance.RemoveWithTarget(worldEntity, EEventName.OnSceneInteractionLoadCompleted, OnSceneItemLoadComplete);
		}
	}

	protected void Finish()
	{
		Phase = ETaskPhase.Succeeded;
	}

	protected void OnEntityAdd(bool? result)
	{
		WaitEntityTaskHandle = null;
		if (result != true)
		{
			Phase = ETaskPhase.Failed;
			return;
		}
		EntityHandle entityHandle = CreatureModel.Instance?.GetEntityByPbDataId(PbDataIdToWait);
		if (entityHandle == null || !entityHandle.Valid)
		{
			Phase = ETaskPhase.Failed;
		}
		else
		{
			TryExecute((Entity)(object)entityHandle.Entity);
		}
	}

	protected void TryExecute(Entity entity)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			Phase = ETaskPhase.Failed;
			return;
		}
		EEntityType entityType = component.GetEntityType();
		if ((int)entityType != 5)
		{
			if ((int)entityType == 10)
			{
				Execute(entity);
			}
			else
			{
				Phase = ETaskPhase.Failed;
			}
		}
		else
		{
			TryExecuteWithSceneItemActor(entity);
		}
	}

	protected void TryExecuteWithSceneItemActor(Entity entity)
	{
		SceneItemActorComponent component = entity.GetComponent<SceneItemActorComponent>();
		if (component == null || !component.GetIsSceneInteractionLoadCompleted())
		{
			EventSystem.Instance.AddWithTarget(entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneItemLoadComplete);
		}
		else
		{
			Execute(entity);
		}
	}

	protected void OnSceneItemLoadComplete()
	{
		WorldEntity worldEntity = CreatureModel.Instance?.GetEntityByPbDataId(PbDataIdToWait).Entity;
		EventSystem.Instance.RemoveWithTarget(worldEntity, EEventName.OnSceneInteractionLoadCompleted, OnSceneItemLoadComplete);
		Execute((Entity)(object)worldEntity);
	}

	protected void TryReset(Entity entity)
	{
		if (entity.GetComponent<CreatureDataComponent>() != null)
		{
			Reset(entity);
		}
	}

	protected virtual void Reset(Entity entity)
	{
		_ = entity.GetComponent<SceneItemActorComponent>()?.GetIsSceneInteractionLoadCompleted() ?? false;
	}

	protected virtual void Execute(Entity entity)
	{
		Finish();
	}
}
