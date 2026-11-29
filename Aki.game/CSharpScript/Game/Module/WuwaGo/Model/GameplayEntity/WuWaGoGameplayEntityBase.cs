using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public abstract class WuWaGoGameplayEntityBase(EWuWaGoEntityType entityType, int pbDataId, Vector coordinate, Rotator rotator) : WuWaGoBaseUnit(coordinate, rotator)
{
	private WuWaGoGrid? StandGridInner;

	public readonly int EntityPbDataId = pbDataId;

	private EGameplayEntityState InitialState = EGameplayEntityState.Normal;

	private IReadOnlyList<int>? OpenAddClientTagsInner;

	public readonly EWuWaGoEntityType EntityType = entityType;

	public override bool Actionable => false;

	public override bool MoveAbility => false;

	public IReadOnlyList<int>? OpenAddClientTags => OpenAddClientTagsInner;

	public EGameplayEntityState State { get; private set; }

	public int StandGridId { get; private set; }

	public EntityHandle? EntityHandle => CreatureModel.Instance.GetEntityByPbDataId(EntityPbDataId);

	public SceneItemMoveComponent? SceneItemMoveComponent
	{
		get
		{
			EntityHandle? entityHandle = EntityHandle;
			if (entityHandle == null)
			{
				return null;
			}
			WorldEntity? entity = entityHandle.Entity;
			if (entity == null)
			{
				return null;
			}
			return ((Entity)entity).GetComponent<SceneItemMoveComponent>();
		}
	}

	public void SetOpenAddClientTags(IReadOnlyList<int>? tags)
	{
		OpenAddClientTagsInner = tags;
	}

	protected override AActor? GetActorRaw()
	{
		return CharacterController.Instance.GetActor(EntityHandle);
	}

	public void SetStandGridId(int gridId)
	{
		if (StandGridId != gridId)
		{
			MarkRollbackDirty();
			WuWaGoGrid standGridInner = StandGridInner;
			WuWaGoGrid wuWaGoGrid;
			if (gridId != 0)
			{
				wuWaGoGrid = ((standGridInner != null && standGridInner.Id == gridId) ? standGridInner : WuWaGoModel.Instance.GetGridById(gridId));
			}
			else
			{
				wuWaGoGrid = null;
			}
			OnBeforeStandGridChanged(standGridInner, wuWaGoGrid);
			StandGridId = gridId;
			StandGridInner = wuWaGoGrid;
			OnAfterStandGridChanged(standGridInner, wuWaGoGrid);
		}
	}

	public void SetInitialState(EGameplayEntityState state)
	{
		InitialState = state;
	}

	public virtual bool SetState(EGameplayEntityState newState)
	{
		if (State == newState)
		{
			return false;
		}
		MarkRollbackDirty();
		State = newState;
		OnStateChanged(newState);
		return true;
	}

	public virtual void Unlock()
	{
		State = InitialState;
	}

	public virtual void RestoreInitialStateForGameOver()
	{
		State = InitialState;
	}

	public override IRollbackCapture CaptureRollback()
	{
		return new GameplayEntityRollbackCapture<WuWaGoGameplayEntityBase>(this);
	}

	public void SetStateSilently(EGameplayEntityState newState)
	{
		if (State != newState)
		{
			MarkRollbackDirty();
			State = newState;
		}
	}

	protected virtual void OnStateChanged(EGameplayEntityState newState)
	{
	}

	protected void RestoreInitialStateWithStateChanged()
	{
		State = InitialState;
		OnStateChanged(InitialState);
	}

	protected virtual void OnBeforeStandGridChanged(WuWaGoGrid? prevGrid, WuWaGoGrid? nextGrid)
	{
	}

	protected virtual void OnAfterStandGridChanged(WuWaGoGrid? prevGrid, WuWaGoGrid? nextGrid)
	{
	}

	protected void SwitchSceneItemStateByGameplayEntityState(EGameplayEntityState newState, bool needTransition = true, bool jumpToEnd = false)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity? worldEntity = EntityHandle?.Entity;
		SceneItemActorComponent sceneItemActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<SceneItemActorComponent>() : null);
		CreatureDataComponent creatureDataComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CreatureDataComponent>() : null);
		if (sceneItemActorComponent != null && creatureDataComponent != null)
		{
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(GameplayTagUtils.GetTagIdByName(newState.ToEnumString()));
			EKuroSceneInteractionState targetState = default;
			if (gameplayTagById.HasValue && creatureDataComponent.GetModelConfig().场景交互物状态列表.TryGetValue(gameplayTagById.Value, ref targetState))
			{
				sceneItemActorComponent.SwitchToState(targetState, needTransition, jumpToEnd);
			}
		}
	}

	public virtual void Destroy()
	{
		SetStandGridId(0);
		State = EGameplayEntityState.Locked;
		StandGridId = 0;
		StandGridInner = null;
	}
}
