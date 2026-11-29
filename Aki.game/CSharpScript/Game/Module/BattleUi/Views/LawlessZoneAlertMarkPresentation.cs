using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.AlertArea;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class LawlessZoneAlertMarkPresentation : IAlertMarkPresentation
{
	private readonly Dictionary<int, AlterMark> DirectionMarks = new Dictionary<int, AlterMark>();

	private readonly Dictionary<int, StalkAlertMark> AlertValueMarks = new Dictionary<int, StalkAlertMark>();

	private readonly Dictionary<int, ELawlessZoneAlertState> AlertStates = new Dictionary<int, ELawlessZoneAlertState>();

	private readonly IAlertMarkPresentationContext Context;

	public EAlertnessType AlertnessType => EAlertnessType.LawlessZone;

	public bool IsScreenSpace => true;

	public LawlessZoneAlertMarkPresentation(IAlertMarkPresentationContext context)
	{
		Context = context;
	}

	public void Initialize()
	{
		EventSystem.Instance.Add<int, ELawlessZoneAlertState, ELawlessZoneAlertState>(EEventName.OnLawlessZoneAlertStateChanged, OnLawlessZoneAlertStateChanged);
	}

	public EAlertMarkApplyResult Apply(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		BaseActorComponent obj = ((val != null) ? val.GetComponent<BaseActorComponent>() : null);
		CharacterAiComponent characterAiComponent = ((val != null) ? val.GetComponent<CharacterAiComponent>() : null);
		if (obj == null || !((EntityComponent)obj).Valid || characterAiComponent == null || !((EntityComponent)characterAiComponent).Valid)
		{
			return EAlertMarkApplyResult.Retry;
		}
		if (!DirectionMarks.ContainsKey(entityId))
		{
			DirectionMarks[entityId] = new AlterMark(Context.ParentItem, entityId);
		}
		if (!AlertValueMarks.TryGetValue(entityId, out StalkAlertMark value))
		{
			value = new StalkAlertMark(Context.ParentItem, entityId);
			AlertValueMarks[entityId] = value;
			ELawlessZoneAlertState currentAlertState = GetCurrentAlertState(entityId, val, characterAiComponent);
			AlertStates[entityId] = currentAlertState;
			ApplyAlertState(value, currentAlertState);
		}
		return EAlertMarkApplyResult.Applied;
	}

	public void Remove(int entityId)
	{
		DirectionMarks.GetValueOrDefault(entityId)?.Destroy();
		DirectionMarks.Remove(entityId);
		AlertValueMarks.GetValueOrDefault(entityId)?.Destroy();
		AlertValueMarks.Remove(entityId);
		AlertStates.Remove(entityId);
	}

	public void Tick()
	{
		foreach (AlterMark value in DirectionMarks.Values)
		{
			value.Update();
		}
		foreach (var (key, stalkAlertMark2) in AlertValueMarks)
		{
			bool forceShow = AlertStates.GetValueOrDefault(key, ELawlessZoneAlertState.Idle) == ELawlessZoneAlertState.Attracted;
			if (stalkAlertMark2.CheckShowUiCondition(forceShow))
			{
				stalkAlertMark2.Update();
			}
		}
	}

	public bool HasMarks()
	{
		if (DirectionMarks.Count <= 0)
		{
			return AlertValueMarks.Count > 0;
		}
		return true;
	}

	public void Reset()
	{
		EventSystem.Instance.Remove(EEventName.OnLawlessZoneAlertStateChanged, (Delegate)new Action<int, ELawlessZoneAlertState, ELawlessZoneAlertState>(OnLawlessZoneAlertStateChanged));
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int key in DirectionMarks.Keys)
		{
			hashSet.Add(key);
		}
		foreach (int key2 in AlertValueMarks.Keys)
		{
			hashSet.Add(key2);
		}
		foreach (int item in hashSet)
		{
			Remove(item);
		}
		AlertStates.Clear();
	}

	private void OnLawlessZoneAlertStateChanged(int entityId, ELawlessZoneAlertState state, ELawlessZoneAlertState previousState)
	{
		AlertStates[entityId] = state;
		if (AlertValueMarks.TryGetValue(entityId, out StalkAlertMark value))
		{
			ApplyAlertState(value, state);
		}
		else
		{
			Context.EnsureAlertMarkApplied(entityId);
		}
	}

	private void ApplyAlertState(StalkAlertMark mark, ELawlessZoneAlertState state)
	{
		switch (state)
		{
		case ELawlessZoneAlertState.Attracted:
			mark.SetAlertIcon("SP_ComIconQuestion");
			mark.RefreshAlertValue();
			break;
		case ELawlessZoneAlertState.Found:
			mark.SetAlertIcon("SP_ComIconSign");
			mark.RefreshAlertValue();
			mark.StopUpdateAlertValue();
			mark.ActivateFoundEffect();
			break;
		case ELawlessZoneAlertState.Idle:
		case ELawlessZoneAlertState.AlertingPlayer:
			mark.SetAlertIcon("SP_ComIconEye");
			break;
		}
	}

	private static ELawlessZoneAlertState GetCurrentAlertState(int entityId, Entity entity, CharacterAiComponent aiComponent)
	{
		bool num = entity.GetComponent<CharacterUnifiedStateComponent>()?.IsInFighting ?? false;
		float alertValue = aiComponent.AiController.AiAlert.AlertValue;
		if (num || alertValue >= 100f)
		{
			return ELawlessZoneAlertState.Found;
		}
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component != null && component.HasTag(LawlessZoneAlertAreaDefine.LawLessZoneAttractMonsterTagId))
		{
			return ELawlessZoneAlertState.Attracted;
		}
		if (!(alertValue > 0f))
		{
			return ELawlessZoneAlertState.Idle;
		}
		return ELawlessZoneAlertState.AlertingPlayer;
	}
}
