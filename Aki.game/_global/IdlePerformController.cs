using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;

[Controller(0)]
[TickController(0)]
public class IdlePerformController : ControllerBase
{
	private EntityHandle? CurrentPlayerHandle;

	private readonly HashSet<ECharMoveState> StopIdleMoveStates = new HashSet<ECharMoveState>
	{
		ECharMoveState.Stand,
		ECharMoveState.Walk,
		ECharMoveState.WalkStop,
		ECharMoveState.RunStop,
		ECharMoveState.SprintStop
	};

	private static IdlePerformController? _Instance;

	public static IdlePerformController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		return ((ControllerBase)this).OnInit();
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		UnbindPlayerEvents(CurrentPlayerHandle);
		CurrentPlayerHandle = null;
		return true;
	}

	protected override void OnTick(float delta)
	{
		EntityHandle currentPlayerHandle = CurrentPlayerHandle;
		if (currentPlayerHandle == null || !currentPlayerHandle.Valid)
		{
			return;
		}
		CharacterActorComponent component = ((Entity)currentPlayerHandle.Entity).GetComponent<CharacterActorComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			IdlePerformModel.Instance.OnTick(delta);
			if (component.InputDirectProxy.SizeSquared2D() > 1E-08)
			{
				IdlePerformModel.Instance.ResetIdleTime();
			}
		}
	}

	public void ClearIdle()
	{
		Log.Instance.Info((ELogModule)148, (ELogAuthor)104, "[IdlePerform] 外部主动清空闲置时长", default(ReadOnlySpan<(string, object)>));
		IdlePerformModel.Instance?.ResetIdleTime();
	}

	private void UnbindPlayerEvents(EntityHandle? handle)
	{
		if (handle != null)
		{
			EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(handle, EEventName.RemoveEntity, OnRemoveEntity);
			WorldEntity entity = handle.Entity;
			if (entity != null)
			{
				EventSystem.Instance.RemoveWithTarget<int, int, bool>(entity, EEventName.CharUseSkill, OnUseSkill);
				EventSystem.Instance.RemoveWithTarget<HitInformation, HitContext>(entity, EEventName.CharBeHitLocal, OnBeHit);
				EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(entity, EEventName.CharOnUnifiedMoveStateChanged, OnUnifiedMoveStateChanged);
			}
		}
	}

	private void BindPlayerEvents(EntityHandle handle)
	{
		WorldEntity entity = handle.Entity;
		EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(handle, EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.AddWithTarget<int, int, bool>(entity, EEventName.CharUseSkill, OnUseSkill);
		EventSystem.Instance.AddWithTarget<HitInformation, HitContext>(entity, EEventName.CharBeHitLocal, OnBeHit);
		EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(entity, EEventName.CharOnUnifiedMoveStateChanged, OnUnifiedMoveStateChanged);
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		UnbindPlayerEvents(CurrentPlayerHandle);
		CurrentPlayerHandle = null;
		IdlePerformModel.Instance?.ResetIdleTime();
		if (newEntity != null && newEntity.Valid)
		{
			CharacterActorComponent component = ((Entity)newEntity.Entity).GetComponent<CharacterActorComponent>();
			if (component != null && ((EntityComponent)component).Valid && component.IsAutonomousProxy)
			{
				CurrentPlayerHandle = newEntity;
				BindPlayerEvents(newEntity);
				Log.Instance.Info((ELogModule)148, (ELogAuthor)104, "[IdlePerform] 绑定本地受控玩家闲置事件", new ReadOnlySpan<(string, object)>(("EntityId", (object)newEntity.Id)));
			}
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle removedEntity)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle currentPlayerHandle = CurrentPlayerHandle;
		if (currentPlayerHandle != null && currentPlayerHandle.Id == removedEntity.Id)
		{
			UnbindPlayerEvents(removedEntity);
			CurrentPlayerHandle = null;
			IdlePerformModel.Instance?.ResetIdleTime();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", removedEntity.Id);
			buffer[1] = ("RemoveType", removeType);
			instance.Info((ELogModule)148, (ELogAuthor)104, "[IdlePerform] 本地受控玩家实体移除，解绑闲置事件", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void OnUseSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		IdlePerformModel.Instance?.ResetIdleTime();
	}

	private void OnBeHit(HitInformation hitData, HitContext _)
	{
		IdlePerformModel.Instance?.ResetIdleTime();
	}

	private void OnUnifiedMoveStateChanged(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		if (!StopIdleMoveStates.Contains(newMoveState))
		{
			IdlePerformModel.Instance?.ResetIdleTime();
		}
	}

	public static IdlePerformController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new IdlePerformController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static IdlePerformController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
