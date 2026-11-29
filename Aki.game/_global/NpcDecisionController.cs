using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.NPC.Common;
using CSharpScript.Game.Common.Event;

public class NpcDecisionController
{
	private CharacterAiComponent? AiComp;

	private HashSet<int>? CheckQuestSet;

	public bool CheckPlayerImpact;

	public bool CheckPlayerAttack;

	public bool CheckDayState;

	public bool CheckWeatherState;

	public void Init(AiController aiCtrl)
	{
		if (aiCtrl != null)
		{
			AiComp = aiCtrl.CharAiDesignComp;
			if (AiComp != null)
			{
				CheckQuestSet = new HashSet<int>();
				AddEvents();
			}
		}
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.DayStateChange, (Action)OnDayStateChanged);
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestChanged);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.DayStateChange, (Action)OnDayStateChanged);
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestChanged));
	}

	private void OnQuestChanged(int questId, QuestState state, EQuestStatusUpdateReason _)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (AiComp != null && ((int)state == 2 || (int)state == 3) && CheckQuestSet != null && CheckQuestSet.Contains(questId))
		{
			TsAiController tsAiController = AiComp.TsAiController;
			if (tsAiController != null)
			{
				(tsAiController as IBPI_NpcEcological_C)?.HandleQuestChanged();
			}
		}
	}

	private void OnDayStateChanged()
	{
		if (CheckDayState && AiComp != null)
		{
			TsAiController tsAiController = AiComp.TsAiController;
			if (tsAiController != null)
			{
				(tsAiController as IBPI_NpcEcological_C)?.HandleDayStateChanged();
			}
		}
	}

	public void AddQuestToCheckList(int questId)
	{
		CheckQuestSet?.Add(questId);
	}

	public void Destroy()
	{
		RemoveEvents();
		AiComp = null;
	}
}
