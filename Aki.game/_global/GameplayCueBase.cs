using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public abstract class GameplayCueBase
{
	public long? BuffId;

	public int BuffHandleId;

	public HashSet<long> CueHandleIds = new HashSet<long>();

	public bool IsActive;

	private int HandleInternal;

	public GameplayCue CueConfig;

	public EntityHandle EntityHandle;

	protected ABaseCharacter ActorInternal;

	protected BaseGameplayCueComponent CueComp;

	protected bool IsInstant;

	protected Action? BeginCallback;

	protected Action? EndCallback;

	protected EntityHandle? Instigator;

	public GameplayCueParam InitCueParam { get; set; }

	public int Handle => HandleInternal;

	protected virtual void OnInit()
	{
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnAfterTick(float delta)
	{
	}

	protected virtual void OnCreate()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public virtual void OnEnable()
	{
	}

	public virtual void OnGameplayCueEffectOverride(IGameplayCueEffectOverride @override)
	{
	}

	public virtual void OnDisable()
	{
	}

	protected virtual void OnChangeBuffHandle(int oldHandle, int cueHandleId)
	{
	}

	public virtual void OnChangeRole(EntityHandle newEntityHandle)
	{
		EntityHandle = newEntityHandle;
		ActorInternal = (ABaseCharacter)(object)((Entity)newEntityHandle.Entity).GetComponent<CharacterActorComponent>().Actor;
	}

	public static bool IsSingleInstance()
	{
		return true;
	}

	public static GameplayCueBase Spawn(Func<GameplayCueBase> Spawner, in GameplayCueParam param)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		GameplayCueBase gameplayCueBase = Spawner();
		gameplayCueBase.CueConfig = param.CueConfig;
		gameplayCueBase.EntityHandle = param.EntityHandle;
		AActor? owner = ((Entity)param.EntityHandle.Entity).GetComponent<BaseActorComponent>().Owner;
		gameplayCueBase.ActorInternal = (ABaseCharacter)(object)((owner is ABaseCharacter) ? owner : null);
		gameplayCueBase.CueComp = param.CueComp;
		gameplayCueBase.IsInstant = param.Instant;
		gameplayCueBase.BeginCallback = param.BeginCallback;
		gameplayCueBase.EndCallback = param.EndCallback;
		gameplayCueBase.Instigator = param.Instigator;
		if (param.Buff != null)
		{
			gameplayCueBase.BuffHandleId = param.Buff.Handle;
			gameplayCueBase.BuffId = param.Buff.Id;
		}
		gameplayCueBase.InitCueParam = param;
		gameplayCueBase.OnInit();
		gameplayCueBase.Create();
		return gameplayCueBase;
	}

	private void Create()
	{
		if (!IsActive)
		{
			IsActive = true;
			OnCreate();
			EventSystem.Instance.EmitWithTarget(EntityHandle, EEventName.CharGameplayCueChanged, p1: true, CueConfig.Id);
		}
	}

	public void Destroy()
	{
		if (IsActive)
		{
			IsActive = false;
			OnDestroy();
			EventSystem.Instance.EmitWithTarget(EntityHandle, EEventName.CharGameplayCueChanged, p1: false, CueConfig.Id);
		}
	}

	public void Tick(float delta)
	{
		if (IsActive)
		{
			OnTick(delta);
		}
	}

	public void AfterTick(float delta)
	{
		if (IsActive)
		{
			OnAfterTick(delta);
		}
	}

	public void Add(long cueHandleId, int buffHandleId = 0)
	{
		CueHandleIds.Add(cueHandleId);
	}

	public void Remove(long cueHandleId)
	{
		CueHandleIds.Remove(cueHandleId);
	}

	public void ChangeBuffHandle(int newBuffHandle)
	{
		if (BuffHandleId != newBuffHandle)
		{
			int buffHandleId = BuffHandleId;
			BuffHandleId = newBuffHandle;
			OnChangeBuffHandle(buffHandleId, newBuffHandle);
		}
	}

	public bool IsActorValid()
	{
		if (ActorInternal != null)
		{
			return ((UnrealObject)ActorInternal).IsValid();
		}
		return false;
	}

	protected string GetPath()
	{
		string text = null;
		WorldEntity? entity = EntityHandle.Entity;
		BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent != null)
		{
			text = baseActorComponent.GetReplaceEffect(CueConfig.Path);
		}
		return text ?? CueConfig.Path;
	}

	protected BaseActorComponent GetActorComponent()
	{
		if (EntityHandle.EntityType == 10)
		{
			return (ActorInternal as TsBaseVehicle).VehicleActorComponent;
		}
		return (ActorInternal as TsBaseCharacter).CharacterActorComponent;
	}

	protected CharRenderingComponent? GetCharRenderingComponent()
	{
		if (ActorInternal is TsBaseCharacter tsBaseCharacter)
		{
			return tsBaseCharacter.CharRenderingComponent;
		}
		if (ActorInternal is TsBaseVehicle tsBaseVehicle)
		{
			return tsBaseVehicle.CharRenderingComponent;
		}
		return null;
	}
}
