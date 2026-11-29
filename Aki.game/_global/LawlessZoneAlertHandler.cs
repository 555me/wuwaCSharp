using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.AlertArea;
using CSharpScript.Game.Module.BattleUi.Views;

public class LawlessZoneAlertHandler : IAiAlertTypeHandler
{
	private const float ALERT_THRESHOLD = 0f;

	private readonly IAiAlertTypeContext Context;

	private bool IsAlertState;

	private bool IsFoundLocked;

	private bool HasAttractTag;

	private bool IsInFight;

	private ITagTask? AttractMonsterTagTask;

	private ELawlessZoneAlertState AlertState;

	private bool IsAttractEffective
	{
		get
		{
			if (HasAttractTag)
			{
				return !IsInFight;
			}
			return false;
		}
	}

	public LawlessZoneAlertHandler(IAiAlertTypeContext context)
	{
		Context = context;
		EventSystem.Instance.Add(EEventName.ResetLawlessZoneEntityAlert, (Action)OnResetLawlessZoneEntityAlert);
	}

	public void Activate()
	{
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
				AlertMarkModel.Instance.SetAlertMark(Context.EntityId, EAlertnessType.LawlessZone);
			}
			else if (IsAlertState)
			{
				IsAlertState = false;
				AlertMarkModel.Instance.RemoveAlertMark(Context.EntityId, EAlertnessType.LawlessZone);
			}
			ChangeAlertState(CalculateAlertState(alertValue));
		}
	}

	public void Deactivate()
	{
		AttractMonsterTagTask?.EndTask();
		AttractMonsterTagTask = null;
		HasAttractTag = false;
		IsInFight = false;
		EventSystem.Instance.Remove(EEventName.ResetLawlessZoneEntityAlert, (Action)OnResetLawlessZoneEntityAlert);
		ResetState();
	}

	public void ResetAlertState()
	{
		if (!IsFoundLocked)
		{
			IsAlertState = false;
			ChangeAlertState(ELawlessZoneAlertState.Idle);
		}
	}

	public bool ShouldSetMaxAlertOnEnterFight()
	{
		return true;
	}

	public bool ShouldSuppressAlertUpdate()
	{
		return IsAttractEffective;
	}

	public bool ShouldDisableAlert()
	{
		return AlertAreaModel.Instance.IsLawlessZoneStealthActive;
	}

	public void DisableAlert()
	{
		Context.ResetAlertValue();
		AlertMarkModel.Instance.RemoveAlertMark(Context.EntityId, EAlertnessType.LawlessZone);
		IsAlertState = false;
		IsFoundLocked = false;
		ChangeAlertState(ELawlessZoneAlertState.Idle);
	}

	public void FightStateChanged(bool inFight, bool enteredFightBeforeMaxAlert)
	{
		IsInFight = inFight;
		if (inFight)
		{
			EnterFoundState();
			return;
		}
		IsFoundLocked = false;
		if (HasAttractTag)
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
			if (exists)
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
		AlertMarkModel.Instance.SetAlertMark(Context.EntityId, EAlertnessType.LawlessZone);
		ChangeAlertState(ELawlessZoneAlertState.Attracted);
	}

	private void ExitAttractedState()
	{
		Context.ResetAlertValue();
		IsAlertState = false;
		AlertMarkModel.Instance.RemoveAlertMark(Context.EntityId, EAlertnessType.LawlessZone);
		ChangeAlertState(ELawlessZoneAlertState.Idle);
	}

	private void EnterFoundState()
	{
		if (!IsFoundLocked)
		{
			IsAlertState = true;
			IsFoundLocked = true;
			AlertMarkModel.Instance.SetAlertMark(Context.EntityId, EAlertnessType.LawlessZone);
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
		if (AlertState != state)
		{
			ELawlessZoneAlertState alertState = AlertState;
			AlertState = state;
			EventSystem.Instance.Emit(EEventName.OnLawlessZoneAlertStateChanged, Context.EntityId, state, alertState);
		}
	}

	private void ResetState()
	{
		AlertMarkModel.Instance.RemoveAlertMark(Context.EntityId, EAlertnessType.LawlessZone);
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
