using System;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class QuestTrackAssistant : ControllerAssistantBase
{
	protected override void OnDestroy()
	{
	}

	public override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25995, (Action<IMessage, CallbackStatus>)OnTraceQuestNotify);
	}

	public override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25995);
	}

	public override void OnAddEvents()
	{
		EventSystem.Instance.Add<long, int, EBehaviorTreeSuspendType>(EEventName.GeneralLogicTreeSuspend, OnGeneralLogicTreeSuspend);
		EventSystem.Instance.Add<int, bool, int>(EEventName.TsNotifyQuestTrackState, OnTsNotifyQuestTrackState);
		InputDistributeController.Instance.BindAction("任务追踪", OnInputAction);
	}

	public override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<long, int, EBehaviorTreeSuspendType>(EEventName.GeneralLogicTreeSuspend, OnGeneralLogicTreeSuspend);
		EventSystem.Instance.Remove<int, bool, int>(EEventName.TsNotifyQuestTrackState, OnTsNotifyQuestTrackState);
		InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
	}

	private void OnTraceQuestNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TraceQuestNotify val = (TraceQuestNotify)msg;
		if (val.QuestId != 0)
		{
			QuestNewModel.Instance.SetQuestTrackState(val.QuestId, bTrack: true);
		}
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification _)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (actionType == InputDistributeDefine.EActionType.Release)
		{
			Quest curTrackedQuest = QuestNewModel.Instance.GetCurTrackedQuest();
			BtType p = (BtType)((curTrackedQuest == null || (int)curTrackedQuest.Type != 15) ? 1 : 5);
			EventSystem.Instance.Emit<BtType, long?>(EEventName.OnLogicTreeTrackUpdate, p, curTrackedQuest?.TreeId);
		}
	}

	public void RefreshCurTrackQuest()
	{
		Quest? curTrackedQuest = QuestNewModel.Instance.GetCurTrackedQuest();
		QuestNewModel.Instance.RefreshResidentQuestMapMark();
		curTrackedQuest?.SetTrack(value: false);
		curTrackedQuest?.SetTrack(value: true);
		int curShowUpdateTipsQuest = QuestNewModel.Instance.CurShowUpdateTipsQuest;
		if (curShowUpdateTipsQuest != 0)
		{
			TryChangeTrackedQuest(curShowUpdateTipsQuest);
		}
	}

	public ESetTrackResult RequestTrackQuest(int questId, bool bTrack, ERequestTrackOperate operate, ESetTrackReason reason = ESetTrackReason.None, Action? finishCallback = null)
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Invalid comparison between Unknown and I4
		QuestNewModel instance = QuestNewModel.Instance;
		if (bTrack)
		{
			Quest quest = instance.GetQuest(questId);
			if (quest == null)
			{
				Log.Instance.Error((ELogModule)104, (ELogAuthor)19, "QuestTrackAssistant.RequestTrackQuest:找不到任务", new ReadOnlySpan<(string, object)>(("任务Id", (object)questId)));
				finishCallback?.Invoke();
				return ESetTrackResult.QuestNotExist;
			}
			if (quest.IsSuspend())
			{
				ScrollingTipsController.Instance.ShowTipsById("QuestTrackOccupiedTip");
				finishCallback?.Invoke();
				return ESetTrackResult.QuestIsSuspend;
			}
			if (instance.IsInFocusMode())
			{
				if (!instance.IsInFocusOnQuest(questId))
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("FocusModeCanNotTrackOtherQuest");
					finishCallback?.Invoke();
					return ESetTrackResult.FocusModeCanNotTrackOtherQuest;
				}
			}
			else if (!quest.CanShowTrackExpression())
			{
				Log.Instance.Warn((ELogModule)104, (ELogAuthor)19, "QuestTrackAssistant.RequestTrackQuest,任务不可显示追踪表现", new ReadOnlySpan<(string, object)>(("questId", (object)questId)));
				finishCallback?.Invoke();
				return ESetTrackResult.QuestNotCanShowTrackExpression;
			}
		}
		QuestNewModel.Instance.SetQuestTrackState(questId, bTrack, reason);
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			Quest? quest2 = QuestNewModel.Instance.GetQuest(questId);
			if (quest2 == null || (int)quest2.Type != 15)
			{
				return ESetTrackResult.Success;
			}
			TraceRecallQuestRequest val = TraceRecallQuestRequest.Create();
			val.RecallQuestId = questId;
			val.TraceType = (bTrack ? 1 : 2);
			val.Operate = (int)operate;
			Net.Instance.Call((ERequestMessageId)25878, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				TraceRecallQuestResponse val3 = (TraceRecallQuestResponse)msg;
				if (val3 != null && (int)val3.ErrorId != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorId, 28806);
					finishCallback?.Invoke();
				}
			}), 0);
			return ESetTrackResult.Success;
		}
		TraceQuestRequest val2 = TraceQuestRequest.Create();
		val2.QuestId = questId;
		val2.TraceType = (bTrack ? 1 : 2);
		val2.Operate = (int)operate;
		Net.Instance.Call((ERequestMessageId)26774, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			TraceQuestResponse val3 = (TraceQuestResponse)msg;
			if (val3 != null && (int)val3.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorId, 15680);
			}
			finishCallback?.Invoke();
		}), 0);
		return ESetTrackResult.Success;
	}

	public bool TryChangeTrackedQuest(int newQuestId)
	{
		QuestNewModel instance = QuestNewModel.Instance;
		if (instance.IsInFocusMode())
		{
			Log.Instance.Info((ELogModule)104, (ELogAuthor)19, "QuestTrackAssistant.专注模式下不允许切换任务追踪", new ReadOnlySpan<(string, object)>(("newQuestId", (object)newQuestId)));
			return false;
		}
		Quest quest = instance.GetQuest(newQuestId);
		if (quest == null || !quest.IsProgressing)
		{
			return false;
		}
		Quest curTrackedQuest = instance.GetCurTrackedQuest();
		if (curTrackedQuest != null && curTrackedQuest.Id == newQuestId)
		{
			return false;
		}
		if (quest.AutoCoverCurTrack)
		{
			RequestTrackQuest(newQuestId, bTrack: true, ERequestTrackOperate.Auto);
			return true;
		}
		if (curTrackedQuest != null && curTrackedQuest.AutoTrack)
		{
			return false;
		}
		if (!quest.AutoTrack)
		{
			return false;
		}
		RequestTrackQuest(newQuestId, bTrack: true, ERequestTrackOperate.Auto);
		return true;
	}

	public bool TryChangeTrackedQuest2(int? newQuestId)
	{
		QuestNewModel instance = QuestNewModel.Instance;
		if (instance.IsInFocusMode())
		{
			Log.Instance.Info((ELogModule)104, (ELogAuthor)19, "QuestTrackAssistant.专注模式下不允许切换任务追踪2", new ReadOnlySpan<(string, object)>(("newQuestId", (object)newQuestId)));
			return false;
		}
		Quest curTrackedQuest = instance.GetCurTrackedQuest();
		if (curTrackedQuest != null && !QuestNewModel.Instance.CheckQuestFinished(curTrackedQuest.Id))
		{
			return false;
		}
		if (newQuestId.HasValue)
		{
			int? successiveQuestId = instance.GetSuccessiveQuestId(newQuestId.Value);
			if (successiveQuestId.HasValue)
			{
				RequestTrackQuest(successiveQuestId.Value, bTrack: true, ERequestTrackOperate.Auto);
				return true;
			}
		}
		int? highestPriorityProcessingQuestId = instance.GetHighestPriorityProcessingQuestId();
		if (highestPriorityProcessingQuestId.HasValue)
		{
			if (newQuestId.HasValue)
			{
				RequestTrackQuest(highestPriorityProcessingQuestId.Value, bTrack: true, ERequestTrackOperate.Auto);
				return true;
			}
			double player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.AuToTrackQuestTime, 0.0);
			double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
			if (player == 0.0 || serverTimeStamp > player)
			{
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.AuToTrackQuestTime, TimeUtil.Instance.GetNextDayTimeStamp());
				RequestTrackQuest(highestPriorityProcessingQuestId.Value, bTrack: true, ERequestTrackOperate.Auto);
				return true;
			}
		}
		return false;
	}

	private void OnGeneralLogicTreeSuspend(long treeIncId, int nodeId, EBehaviorTreeSuspendType suspendType)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		BtType val = (BtType)((!RecallQuestModel.Instance.IsInRecallInstance()) ? 1 : 5);
		if (behaviorTree == null || behaviorTree.BtType != val)
		{
			return;
		}
		Quest curTrackedQuest = QuestNewModel.Instance.GetCurTrackedQuest();
		if (curTrackedQuest != null && curTrackedQuest.TreeId == treeIncId)
		{
			switch (suspendType)
			{
			case EBehaviorTreeSuspendType.Occupation:
				RequestTrackQuest(curTrackedQuest.Id, bTrack: false, ERequestTrackOperate.Auto);
				break;
			case EBehaviorTreeSuspendType.Online:
				curTrackedQuest.SetTrack(value: false);
				break;
			}
		}
	}

	private void OnTsNotifyQuestTrackState(int questId, bool bTrack, int reason)
	{
		QuestNewModel.Instance.SetQuestTrackState(questId, bTrack, (ESetTrackReason)reason);
	}
}
