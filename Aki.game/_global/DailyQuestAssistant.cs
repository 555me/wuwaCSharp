using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;

public class DailyQuestAssistant : ControllerAssistantBase
{
	private bool WorldDoneOnce;

	protected override void OnDestroy()
	{
	}

	public override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Add(EEventName.OnEnterDailyQuestNotifyRange, (Delegate)new Action<int, int, EEnterDailyQuestRangeParam>(OnEnterDailyQuestRange));
		EventSystem.Instance.Add(EEventName.OnAddNewQuest, (Delegate)new Action<TQuest>(OnAddNewQuest));
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
	}

	public override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.OnEnterDailyQuestNotifyRange, (Delegate)new Action<int, int, EEnterDailyQuestRangeParam>(OnEnterDailyQuestRange));
		EventSystem.Instance.Remove(EEventName.OnAddNewQuest, (Delegate)new Action<TQuest>(OnAddNewQuest));
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
	}

	private void OnWorldDoneAndCloseLoading()
	{
		if (!LoginModel.Instance.GetTodayFirstTimeLogin() || WorldDoneOnce)
		{
			return;
		}
		WorldDoneOnce = true;
		foreach (int dailyTaskCorrelativeEntity in DailyTaskModel.Instance.GetDailyTaskCorrelativeEntities())
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(dailyTaskCorrelativeEntity);
			if (DetectPlayerDistanceSquared(entityByPbDataId))
			{
				return;
			}
		}
		foreach (DailyQuest value in DailyTaskModel.Instance.GetAllDailyQuest().Values)
		{
			BehaviorNodeBase currentActiveChildQuestNode = value.GetCurrentActiveChildQuestNode();
			if (currentActiveChildQuestNode != null)
			{
				GeneralLogicTreeModel.Instance.SaveUpdateInfo(value.TreeId.GetValueOrDefault(), currentActiveChildQuestNode.NodeId);
			}
		}
	}

	private void OnEnterDailyQuestRange(int questId, int nodeId, EEnterDailyQuestRangeParam type)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Quest quest = QuestNewModel.Instance.GetQuest(questId);
		if (quest == null || (int)quest.Type != 4 || !(quest is DailyQuest dailyQuest) || ((int)dailyQuest.OnlineType == 0 && GameModeModel.Instance.IsMulti))
		{
			return;
		}
		switch (type)
		{
		case EEnterDailyQuestRangeParam.Enter:
			if (dailyQuest.IsRangeTrack(nodeId))
			{
				dailyQuest.StartTextExpress(ETreeTextExpressReason.InRange);
			}
			else
			{
				TryShowQuestUpdateTips(dailyQuest);
			}
			TryShowDailyQuestPrompt(dailyQuest);
			dailyQuest.TriggerQuestTips = true;
			break;
		case EEnterDailyQuestRangeParam.Leave:
			if (dailyQuest.IsRangeTrack(nodeId))
			{
				dailyQuest.EndTextExpress(ETreeTextExpressReason.InRange);
			}
			break;
		}
	}

	private void OnAddNewQuest(TQuest quest)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)quest.Type == 4)
		{
			DailyTaskModel.Instance.AddDailyQuest(quest as DailyQuest);
		}
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason _)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (state - 3 <= 1)
		{
			DailyTaskModel.Instance.RemoveDailyQuest(questId);
		}
	}

	private bool DetectPlayerDistanceSquared(EntityHandle handle)
	{
		if (handle == null)
		{
			return false;
		}
		BaseActorComponent component = ((Entity)handle.Entity).GetComponent<BaseActorComponent>();
		if (component == null)
		{
			return false;
		}
		return Vector.Distance(component.ActorLocationProxy, GeneralLogicTreeUtil.Instance.GetPlayerLocation()) < (double?)ConfigCommonParamById.GetIntConfig("dailyquest_trackinfo_mini");
	}

	private void TryShowDailyQuestPrompt(DailyQuest quest)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (quest != null && (int)quest.Type == 4 && !quest.TriggerQuestTips)
		{
			string questName = QuestNewModel.Instance.GetQuestName(quest.Id);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("TriggerMission"), (string)null);
			GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.TaskBeginPrompt, null, null, new _003C_003Ez__ReadOnlySingleElementList<object>(questName), new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
		}
	}

	private void TryShowQuestUpdateTips(DailyQuest quest)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (quest != null && (int)quest.Type == 4 && !quest.TriggerQuestTips)
		{
			GeneralLogicTreeModel.Instance.SaveUpdateInfo(quest.TreeId.GetValueOrDefault(), quest.GetCurrentActiveChildQuestNode().NodeId);
		}
	}

	public void CreateMarksOnWakeUp()
	{
		Dictionary<int, DailyQuest> allDailyQuest = DailyTaskModel.Instance.GetAllDailyQuest();
		if (allDailyQuest == null)
		{
			return;
		}
		foreach (DailyQuest value in allDailyQuest.Values)
		{
			value.CreateMapMarks();
		}
	}
}
