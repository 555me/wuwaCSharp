using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.AlertArea;
using CSharpScript.Game.Module.BattleUi.Views;
using UnrealEngine;

public class LawlessZoneAlertHandler : IAiAlertTypeHandler
{
	private readonly IAiAlertTypeContext Context;

	private bool IsAlertState;

	private bool IsFoundLocked;

	private bool HasAttractTag;

	private bool IsInFight;

	private bool HasExecutionSuspicion;

	private TimerHandle? ExecutionSuspicionTimer;

	private float ExecutionSuspicionDuration = 5000f;

	private ITagTask? AttractMonsterTagTask;

	private readonly HashSet<int> ExecutionSkillIds = new HashSet<int>();

	private ELawlessZoneAlertState AlertState;

	private bool IsExecutionSuspicionEffective
	{
		get
		{
			if (HasExecutionSuspicion)
			{
				return !IsInFight;
			}
			return false;
		}
	}

	private bool IsAttractEffective
	{
		get
		{
			if (!IsInFight)
			{
				if (!HasAttractTag)
				{
					return IsExecutionSuspicionEffective;
				}
				return true;
			}
			return false;
		}
	}

	public LawlessZoneAlertHandler(IAiAlertTypeContext context)
	{
		Context = context;
		EventSystem.Instance.Add(EEventName.ResetLawlessZoneEntityAlert, (Action)OnResetLawlessZoneEntityAlert);
		EventSystem.Instance.AddWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(Context.Entity, EEventName.CharBeKilled, OnBeKilled);
		EventSystem.Instance.AddWithTarget(Context.Entity, EEventName.OnLawlessZoneExecutionSuspicion, OnExecutionSuspicion);
	}

	private void OnExecutionSuspicion()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		if (!IsInFight)
		{
			RemoveExecutionSuspicionTimer();
			HasExecutionSuspicion = true;
			float executionSuspicionDuration = ExecutionSuspicionDuration;
			ExecutionSuspicionTimer = TimerSystem.Instance.Delay((TTimerAction)OnExecutionSuspicionExpired, executionSuspicionDuration, (Stat)null, (string)null, true, 1f);
			Context.Entity.GetComponent<BaseTagComponent>()?.AddTag(LawlessZoneAlertAreaDefine.LawLessZoneExecutionSuspicionTagId);
			if (IsAttractEffective && AlertState != ELawlessZoneAlertState.Attracted)
			{
				EnterAttractedState();
			}
		}
	}

	private void RemoveExecutionSuspicionTimer()
	{
		if (ExecutionSuspicionTimer != null)
		{
			TimerSystem.Instance.Remove(ExecutionSuspicionTimer);
			ExecutionSuspicionTimer = null;
		}
	}

	private void ClearExecutionSuspicion()
	{
		RemoveExecutionSuspicionTimer();
		HasExecutionSuspicion = false;
	}

	private void OnExecutionSuspicionExpired(float delta)
	{
		ExecutionSuspicionTimer = null;
		HasExecutionSuspicion = false;
	}

	public void Activate()
	{
		InitExecutionSkillIds();
		ExecutionSuspicionDuration = ((float?)ConfigCommonParamById.GetIntConfig("LawlessZoneExecutionSuspicionDuration")) ?? 5000f;
		BaseTagComponent component = Context.Entity.GetComponent<BaseTagComponent>();
		int lawLessZoneAttractMonsterTagId = LawlessZoneAlertAreaDefine.LawLessZoneAttractMonsterTagId;
		IsInFight = Context.Entity.GetComponent<CharacterUnifiedStateComponent>()?.IsInFighting ?? false;
		AttractMonsterTagTask = component?.ListenForTagAddOrRemove(lawLessZoneAttractMonsterTagId, OnAttractMonsterTagChanged);
		HasAttractTag = component?.HasTag(lawLessZoneAttractMonsterTagId) ?? false;
		if (IsAttractEffective)
		{
			EnterAttractedState();
		}
	}

	public void ProcessAlert()
	{
		if (HasExecutionSuspicion && !AlertAreaModel.Instance.IsLawlessZoneStealthActive && Context.GetAlertValue() > 0f)
		{
			ClearExecutionSuspicion();
		}
		if (IsAttractEffective)
		{
			if (AlertState != ELawlessZoneAlertState.Attracted)
			{
				EnterAttractedState();
			}
		}
		else if (!IsFoundLocked)
		{
			float alertValue = Context.GetAlertValue();
			if (alertValue >= 100f)
			{
				EnterFoundState();
			}
			else if (alertValue > 0f)
			{
				IsAlertState = true;
			}
			else if (IsAlertState)
			{
				IsAlertState = false;
			}
			ChangeAlertState(CalculateAlertState(alertValue));
		}
	}

	public void Deactivate()
	{
		EventSystem.Instance.RemoveWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(Context.Entity, EEventName.CharBeKilled, OnBeKilled);
		EventSystem.Instance.RemoveWithTarget(Context.Entity, EEventName.OnLawlessZoneExecutionSuspicion, OnExecutionSuspicion);
		ExecutionSkillIds.Clear();
		AttractMonsterTagTask?.EndTask();
		AttractMonsterTagTask = null;
		HasAttractTag = false;
		IsInFight = false;
		EventSystem.Instance.Remove(EEventName.ResetLawlessZoneEntityAlert, (Action)OnResetLawlessZoneEntityAlert);
		ResetState();
	}

	private void InitExecutionSkillIds()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		ExecutionSkillIds.Clear();
		MonsterComponent val = Context.Entity.GetComponent<CreatureDataComponent>()?.GetMonsterComponent();
		if (val == null)
		{
			return;
		}
		Nullable config = ConfigMonsterBattleConfById.GetConfig(val.FightConfigId, true);
		if (!config.HasValue)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			MonsterBattleConf value = config.Value;
			if (num2 >= value.ExecutionIdLength)
			{
				break;
			}
			value = config.Value;
			Nullable config2 = ConfigExecutionConfById.GetConfig(value.ExecutionId(num), true);
			if (config2.HasValue)
			{
				ExecutionConf val2 = config2.GetValueOrDefault();
				if (val2.ExecutionSkillId > 0)
				{
					HashSet<int> executionSkillIds = ExecutionSkillIds;
					val2 = config2.Value;
					executionSkillIds.Add(val2.ExecutionSkillId);
				}
			}
			num++;
		}
	}

	private void OnBeKilled(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble damagePosition)
	{
		if (victim != Context.Entity || !damageResult.IsTargetKilled || (object)attacker != SceneTeamModel.Instance.GetCurrentEntity?.Entity || !AlertAreaModel.Instance.IsLawlessZoneStealthActive)
		{
			return;
		}
		int? skillId = requirements.SkillId;
		if (skillId.HasValue)
		{
			int valueOrDefault = skillId.GetValueOrDefault();
			if (ExecutionSkillIds.Contains(valueOrDefault))
			{
				NotifyHatredGroupExecutionSuspicion();
			}
		}
	}

	private void NotifyHatredGroupExecutionSuspicion()
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Invalid comparison between Unknown and I4
		AiController aiController = Context.Entity.GetComponent<CharacterAiComponent>()?.AiController;
		CharacterActorComponent component = Context.Entity.GetComponent<CharacterActorComponent>();
		long? num = aiController?.HatredGroupId;
		if (!num.HasValue)
		{
			return;
		}
		long valueOrDefault = num.GetValueOrDefault();
		if (valueOrDefault == 0L || component == null || !((EntityComponent)component).Valid || !AiModel.Instance.HatredGroups.TryGetValue((int)component.Actor.Camp, out Dictionary<long, HashSet<AiController>> value) || !value.TryGetValue(valueOrDefault, out var value2))
		{
			return;
		}
		foreach (AiController item in new List<AiController>(value2))
		{
			CharacterActorComponent? charActorComp = item.CharActorComp;
			Entity val = ((charActorComp != null) ? ((EntityComponent)charActorComp).Entity : null);
			if (item == aiController || val == null || !((ObjectBase)val).Valid || !val.Active)
			{
				continue;
			}
			CreatureDataComponent component2 = val.GetComponent<CreatureDataComponent>();
			if (component2 == null || (int)component2.GetLivingStatus().GetValueOrDefault() != 1)
			{
				BaseDeathComponent component3 = val.GetComponent<BaseDeathComponent>();
				if (component3 == null || !component3.IsDeadOrDying())
				{
					EventSystem.Instance.EmitWithTarget(val, EEventName.OnLawlessZoneExecutionSuspicion);
				}
			}
		}
	}

	public void ResetAlertState()
	{
		Context.ResetAlertValue();
		ResetState();
	}

	public bool ShouldSetMaxAlertOnEnterFight()
	{
		return true;
	}

	public bool ShouldSuppressAlertUpdate()
	{
		if (!IsInFight)
		{
			if (!HasAttractTag)
			{
				if (HasExecutionSuspicion)
				{
					return AlertAreaModel.Instance.IsLawlessZoneStealthActive;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public bool ShouldDisableAlert()
	{
		if (AlertAreaModel.Instance.IsLawlessZoneStealthActive)
		{
			return !HasExecutionSuspicion;
		}
		return false;
	}

	public void DisableAlert()
	{
		Context.ResetAlertValue();
		IsAlertState = false;
		IsFoundLocked = false;
		ChangeAlertState(ELawlessZoneAlertState.Idle);
	}

	public void FightStateChanged(bool inFight, bool enteredFightBeforeMaxAlert)
	{
		IsInFight = inFight;
		if (inFight)
		{
			ClearExecutionSuspicion();
			EnterFoundState();
			return;
		}
		IsFoundLocked = false;
		if (IsAttractEffective)
		{
			EnterAttractedState();
		}
	}

	private void OnAttractMonsterTagChanged(int tagId, bool exists)
	{
		if (tagId != LawlessZoneAlertAreaDefine.LawLessZoneAttractMonsterTagId)
		{
			return;
		}
		HasAttractTag = exists;
		if (!IsInFight)
		{
			if (!exists && HasExecutionSuspicion)
			{
				ProcessAlert();
			}
			else if (IsAttractEffective)
			{
				EnterAttractedState();
			}
			else
			{
				ExitAttractedState();
			}
		}
	}

	private void EnterAttractedState()
	{
		IsFoundLocked = false;
		IsAlertState = true;
		Context.ResetAlertValue();
		ChangeAlertState(ELawlessZoneAlertState.Attracted);
	}

	private void ExitAttractedState()
	{
		Context.ResetAlertValue();
		IsAlertState = false;
		ChangeAlertState(ELawlessZoneAlertState.Idle);
	}

	private void EnterFoundState()
	{
		if (!IsFoundLocked)
		{
			IsAlertState = true;
			IsFoundLocked = true;
			ChangeAlertState(ELawlessZoneAlertState.Found);
		}
	}

	private ELawlessZoneAlertState CalculateAlertState(float alertValue)
	{
		if (IsFoundLocked)
		{
			return ELawlessZoneAlertState.Found;
		}
		if (alertValue <= 0f)
		{
			return ELawlessZoneAlertState.Idle;
		}
		return ELawlessZoneAlertState.AlertingPlayer;
	}

	private void ChangeAlertState(ELawlessZoneAlertState state)
	{
		AlertMarkModel.Instance.SetLawlessZoneAlertMark(Context.EntityId, state);
		if (AlertState != state)
		{
			ELawlessZoneAlertState alertState = AlertState;
			AlertState = state;
			EventSystem.Instance.Emit(EEventName.OnLawlessZoneAlertStateChanged, Context.EntityId, state, alertState);
		}
	}

	private void ResetState()
	{
		ClearExecutionSuspicion();
		IsAlertState = false;
		IsFoundLocked = false;
		ChangeAlertState(ELawlessZoneAlertState.Idle);
	}

	private void OnResetLawlessZoneEntityAlert()
	{
		Context.ResetAlertValue();
		ResetState();
	}
}
