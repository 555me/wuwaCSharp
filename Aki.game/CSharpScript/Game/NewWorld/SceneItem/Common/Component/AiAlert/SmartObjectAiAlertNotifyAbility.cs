using System;
using System.Collections.Generic;
using Aki.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component.AiAlert;

public class SmartObjectAiAlertNotifyAbility : LevelEntityAbilityBase
{
	private RangeComponent? RangeComp;

	private SmartObjectAiAlertData? Data;

	private Entity? MoveStateEventTarget;

	private int SourceEntityId;

	public override bool NeedTickInternal => true;

	public SmartObjectAiAlertNotifyAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override bool OnAddAbility(Entity entity)
	{
		if (entity.GetComponent<SmartObjectComponent>()?.GetSmartObjectAiAlertData() != null)
		{
			return entity.GetComponent<RangeComponent>() != null;
		}
		return false;
	}

	public override void OnActivated(Entity entity)
	{
		RangeComp = entity.GetComponent<RangeComponent>();
		Data = entity.GetComponent<SmartObjectComponent>()?.GetSmartObjectAiAlertData();
		if (RangeComp == null || Data == null)
		{
			return;
		}
		SourceEntityId = ((ObjectBase)entity).Id;
		int num = entity.GetComponent<SceneItemStateComponent>()?.StateTagId ?? 0;
		Data.InitializeSelfStateAlert(num);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("SourceEntityId", SourceEntityId);
		buffer[1] = ("SourcePbDataId", entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
		buffer[2] = ("StateTagId", num);
		instance.Info((ELogModule)97, (ELogAuthor)10, "[AiAlert] 初始化状态，仅记录基准", (ReadOnlySpan<(string, object)>)buffer);
		IEnumerable<KeyValuePair<int, EntityHandle>> entitiesInRangeLocal = RangeComp.GetEntitiesInRangeLocal();
		Dictionary<int, EntityHandle> dictionary = ((entitiesInRangeLocal != null) ? NoLinq.ToDictionary<int, EntityHandle>(entitiesInRangeLocal) : null);
		if (dictionary != null)
		{
			foreach (EntityHandle value in dictionary.Values)
			{
				UpdateAlertEntity(isEnter: true, value);
			}
		}
		RangeComp.AddOnEntityOverlapCallback(OnAlertEntityOverlap);
		EventSystem.Instance.Add<bool>(EEventName.OnCharFootOnTheGround, OnCharFootOnTheGround);
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object moveStateEventTarget;
		if (baseCharacter == null)
		{
			moveStateEventTarget = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			moveStateEventTarget = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		MoveStateEventTarget = (Entity?)moveStateEventTarget;
		if (MoveStateEventTarget != null)
		{
			EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(MoveStateEventTarget, EEventName.CharOnUnifiedMoveStateChanged, OnCharacterMoveStateChanged);
		}
		EventSystem.Instance.AddWithTarget<int, bool>(entity, EEventName.OnSceneItemStateChange, OnSelfStateChanged);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		SmartObjectAiAlertData smartObjectAiAlertData = entity.GetComponent<SmartObjectComponent>()?.GetSmartObjectAiAlertData();
		if (smartObjectAiAlertData == null || smartObjectAiAlertData.GetAlertEntities().Count == 0)
		{
			return;
		}
		int alertRate = smartObjectAiAlertData.GetAlertRate();
		if (alertRate == 0)
		{
			return;
		}
		float p = (float)alertRate * deltaMilliseconds * (float)TimeUtil.Instance.Millisecond;
		foreach (Entity item in new List<Entity>(smartObjectAiAlertData.GetAlertEntities()))
		{
			EventSystem.Instance.EmitWithTarget(item, EEventName.SmartObjectAiAlterNotify, p);
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		RangeComp?.RemoveOnEntityOverlapCallback(OnAlertEntityOverlap);
		EventSystem.Instance.Remove<bool>(EEventName.OnCharFootOnTheGround, OnCharFootOnTheGround);
		if (MoveStateEventTarget != null)
		{
			EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(MoveStateEventTarget, EEventName.CharOnUnifiedMoveStateChanged, OnCharacterMoveStateChanged);
		}
		EventSystem.Instance.RemoveWithTarget<int, bool>(entity, EEventName.OnSceneItemStateChange, OnSelfStateChanged);
		if (Data != null)
		{
			foreach (Entity item in new List<Entity>(Data.GetAlertEntities()))
			{
				RemoveStateAlertRate(item);
			}
		}
		Data?.ResetRuntimeData();
		SourceEntityId = 0;
		RangeComp = null;
		Data = null;
		MoveStateEventTarget = null;
	}

	private void OnAlertEntityOverlap(bool isEnter, EntityHandle handle)
	{
		UpdateAlertEntity(isEnter, handle);
	}

	private void UpdateAlertEntity(bool isEnter, EntityHandle handle)
	{
		WorldEntity entity = handle.Entity;
		if (entity == null || Data == null)
		{
			return;
		}
		if (!isEnter)
		{
			RemoveStateAlertRate((Entity)(object)entity);
			Data.RemoveAlertEntity(((ObjectBase)entity).Id);
			return;
		}
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		if (component != null)
		{
			List<int> excludeEntities = Data.Config.ExcludeEntities;
			if ((excludeEntities == null || !excludeEntities.Contains(component.GetPbDataId())) && CharacterHasAlertConfig((Entity)(object)entity))
			{
				Data.AddAlertEntity((Entity)(object)entity);
				SyncStateAlertRate((Entity)(object)entity);
			}
		}
	}

	private void SyncStateAlertRate(Entity target)
	{
		target.GetComponent<CharacterAiComponent>()?.AiController?.AiAlert?.SetExtraStateAlertRate(SourceEntityId, Data.GetSelfStateAlertRate());
	}

	private void RemoveStateAlertRate(Entity target)
	{
		target.GetComponent<CharacterAiComponent>()?.AiController?.AiAlert?.RemoveExtraStateAlertRate(SourceEntityId);
	}

	private static bool CharacterHasAlertConfig(Entity entity)
	{
		CharacterAiComponent component = entity.GetComponent<CharacterAiComponent>();
		if (component == null)
		{
			return false;
		}
		AiController aiController = component.AiController;
		if (aiController == null)
		{
			return false;
		}
		return aiController.AiAlert?.AiAlertConfig.HasValue ?? false;
	}

	private void OnCharFootOnTheGround(bool isLeftFoot)
	{
		SmartObjectAiAlertData? data = Data;
		if (data != null && data.GetIsCharacterMoving())
		{
			string alertSound = Data.Config.AlertSound;
			if (alertSound != null)
			{
				AudioController.Instance.PostEvent(alertSound, (AActor)(object)Global.BaseCharacter, (PlayResult)null, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
			}
		}
	}

	private void OnCharacterMoveStateChanged(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		bool flag;
		switch (newMoveState)
		{
		case ECharMoveState.WalkStop:
		case ECharMoveState.RunStop:
		case ECharMoveState.SprintStop:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			Data?.SetCharacterMoving(isMoving: false);
			return;
		}
		switch (newMoveState)
		{
		case ECharMoveState.Walk:
		case ECharMoveState.Run:
		case ECharMoveState.Sprint:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			Data?.SetCharacterMoving(isMoving: true);
		}
	}

	private void OnSelfStateChanged(int stateId, bool isReady)
	{
		if (!isReady || Data == null)
		{
			return;
		}
		int selfStateAlertRate = Data.GetSelfStateAlertRate();
		if (!Data.UpdateSelfStateAlert(stateId))
		{
			return;
		}
		int selfStateAlertRate2 = Data.GetSelfStateAlertRate();
		List<Entity> list = new List<Entity>(Data.GetAlertEntities());
		foreach (Entity item in list)
		{
			SyncStateAlertRate(item);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("SourceEntityId", SourceEntityId);
		buffer[1] = ("StateTagId", stateId);
		buffer[2] = ("RateDelta", selfStateAlertRate2 - selfStateAlertRate);
		buffer[3] = ("PreviousRate", selfStateAlertRate);
		buffer[4] = ("CurrentRate", selfStateAlertRate2);
		buffer[5] = ("TargetCount", list.Count);
		instance.Info((ELogModule)97, (ELogAuthor)10, "[AiAlert] 状态切换，同步怪物增长率", (ReadOnlySpan<(string, object)>)buffer);
	}
}
