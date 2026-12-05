using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemTimeStopMachineComponent : EntityComponent
{
	private const int TOLERANCE_TIME = 3;

	private const int TIME_STOP_BUFF_ID = 600000009;

	private TimeStopComponent? Config;

	private int? TargetState;

	private CreatureDataComponent? CreatureDataComponent;

	private readonly Dictionary<EntityHandle, TimeStopData> CurrentAffectedEntity = new Dictionary<EntityHandle, TimeStopData>();

	private readonly HashSet<int> WaitAddEntitiesSet = new HashSet<int>();

	private bool IsStopping;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemTimeStopMachineComponent>();
		TimeStopComponent config = (TimeStopComponent)((param is TimeStopComponent) ? param : null);
		Config = config;
		TargetState = GameplayTagUtils.GetTagIdByName(Config.ActiveState);
		return true;
	}

	protected override bool OnStart()
	{
		CreatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		AddEventListener();
		CurrentAffectedEntity.Clear();
		WaitAddEntitiesSet.Clear();
		return true;
	}

	protected override bool OnEnd()
	{
		RemoveEventListener();
		CurrentAffectedEntity.Clear();
		WaitAddEntitiesSet.Clear();
		return true;
	}

	private void AddEventListener()
	{
		EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		if (EventSystem.Instance.Has<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, WaitCreateEntity))
		{
			EventSystem.Instance.Remove<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, WaitCreateEntity);
		}
	}

	private void OnSceneItemStateChange(int stateId, bool isReady)
	{
		if (stateId != TargetState && IsStopping)
		{
			IsStopping = false;
			EndTimeStop();
		}
		else if (stateId == TargetState && !IsStopping)
		{
			IsStopping = true;
			StartTimeStop();
		}
	}

	private void OnEntityRemove(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (CurrentAffectedEntity.ContainsKey(handle))
		{
			EndTimeStopInternal(handle);
			CurrentAffectedEntity.Remove(handle);
			EventSystem.Instance.RemoveWithTargetUseKey((object)this, (object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnEntityRemove));
		}
	}

	private void StartTimeStop()
	{
		TimeStopComponent? config = Config;
		List<int> list = ((config != null) ? config.Target.EntityIds : null);
		if (list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(item);
			if (entityByPbDataId != null && entityByPbDataId.Valid)
			{
				StartTimeStopInternal(entityByPbDataId);
				continue;
			}
			WaitAddEntitiesSet.Add(item);
			TryListenAddEntityEvent();
		}
	}

	private void StartTimeStopInternal(EntityHandle entityHandle)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Invalid comparison between Unknown and I4
		WorldEntity? entity = entityHandle.Entity;
		PawnTimeScaleComponent pawnTimeScaleComponent = ((entity != null) ? ((Entity)entity).GetComponent<PawnTimeScaleComponent>() : null);
		if (pawnTimeScaleComponent != null)
		{
			int timeScaleId = pawnTimeScaleComponent.SetTimeScale(1, 0f, null, Config.StopTime + 3, ETimeScaleSourceType.TimeStopMachine);
			EEntityType entityType = ((Entity)entityHandle.Entity).GetComponent<CreatureDataComponent>().GetEntityType();
			if ((int)entityType == 5)
			{
				((Entity)entityHandle.Entity).GetComponent<LevelTagComponent>()?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.时停中"]);
			}
			else
			{
				((Entity)entityHandle.Entity).GetComponent<BaseBuffComponent>()?.AddBuff(600000009L, new AddBuffParam
				{
					InstigatorId = CreatureDataComponent.GetCreatureDataId(),
					Level = 1,
					Reason = "TimeStopMachine"
				});
			}
			EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, entityHandle, EEventName.RemoveEntity, OnEntityRemove);
			CurrentAffectedEntity[entityHandle] = new TimeStopData(pawnTimeScaleComponent, timeScaleId, (int)entityType == 5);
		}
	}

	private void EndTimeStop()
	{
		foreach (KeyValuePair<EntityHandle, TimeStopData> item in CurrentAffectedEntity)
		{
			EndTimeStopInternal(item.Key);
		}
		CurrentAffectedEntity.Clear();
		if (EventSystem.Instance.Has<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, WaitCreateEntity))
		{
			EventSystem.Instance.Remove<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, WaitCreateEntity);
			WaitAddEntitiesSet.Clear();
		}
	}

	private void EndTimeStopInternal(EntityHandle entityHandle)
	{
		if (CurrentAffectedEntity.TryGetValue(entityHandle, out TimeStopData value))
		{
			value.TimeScaleComponent.RemoveTimeScale(value.TimeScaleId.Value);
			if (value.IsSceneItem)
			{
				((Entity)entityHandle.Entity).GetComponent<LevelTagComponent>()?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.时停中"]);
			}
			else
			{
				((Entity)entityHandle.Entity).GetComponent<BaseBuffComponent>()?.RemoveBuff(600000009L, -1, "TimeStopMachine");
			}
		}
	}

	private void TryListenAddEntityEvent()
	{
		if (!EventSystem.Instance.Has<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, WaitCreateEntity))
		{
			EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, WaitCreateEntity);
		}
	}

	private void WaitCreateEntity(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		int pbDataId = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>().GetPbDataId();
		if (WaitAddEntitiesSet.Contains(pbDataId))
		{
			WaitAddEntitiesSet.Remove(pbDataId);
			StartTimeStopInternal(handle);
			if (WaitAddEntitiesSet.Count == 0)
			{
				EventSystem.Instance.Remove<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, WaitCreateEntity);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemTimeStopMachineComponent sceneItemTimeStopMachineComponent = (SceneItemTimeStopMachineComponent)(object)componentTemplate;
		if (sceneItemTimeStopMachineComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		TargetState = sceneItemTimeStopMachineComponent.TargetState;
		if (sceneItemTimeStopMachineComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		if (sceneItemTimeStopMachineComponent.CurrentAffectedEntity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentAffectedEntity), "CurrentAffectedEntity"))
		{
			return false;
		}
		if (sceneItemTimeStopMachineComponent.WaitAddEntitiesSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(WaitAddEntitiesSet), "WaitAddEntitiesSet"))
		{
			return false;
		}
		IsStopping = sceneItemTimeStopMachineComponent.IsStopping;
		return true;
	}
}
