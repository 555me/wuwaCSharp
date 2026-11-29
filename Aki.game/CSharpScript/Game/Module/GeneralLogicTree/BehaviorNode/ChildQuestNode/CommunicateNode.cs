using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class CommunicateNode : ChildQuestNodeBase
{
	public int CommunicateId;

	private bool TriggerTrack;

	private bool AddedRedDot;

	private bool? AutoAnswer;

	public CommunicateNode(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		IQuestCondition condition = val.Condition;
		IReceiveTelecomChildQuestCondition val2 = (IReceiveTelecomChildQuestCondition)(object)((condition is IReceiveTelecomChildQuestCondition) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		CommunicateId = val2.TelecomId;
		AutoAnswer = val2.IsAutoAnswer;
		return true;
	}

	protected override void OnStart(ENodeStatusUpdateReason reason)
	{
		base.OnStart(reason);
		AddedRedDot = false;
		EventSystem.Instance.Add<int>(EEventName.CommunicateFinished, OnCommunicateFinished);
		EventSystem.Instance.Add<int>(EEventName.CommunicateAgain, OnCommunicateAgain);
		EventSystem.Instance.Add<BtType, long?>(EEventName.OnLogicTreeTrackUpdate, OnLogicTreeTrackUpdate);
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnBattleViewShow);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add(EEventName.ChangeMode, (Action)OnChangeMode);
		if (CheckCanSubmitAboutFocusMode())
		{
			OpenCommunicate();
		}
	}

	protected override void OnEnd(bool bFinished)
	{
		EventSystem.Instance.Remove<int>(EEventName.CommunicateFinished, OnCommunicateFinished);
		EventSystem.Instance.Remove<int>(EEventName.CommunicateAgain, OnCommunicateAgain);
		EventSystem.Instance.Remove<BtType, long?>(EEventName.OnLogicTreeTrackUpdate, OnLogicTreeTrackUpdate);
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnBattleViewShow);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Remove(EEventName.ChangeMode, (Action)OnChangeMode);
		base.OnEnd(bFinished);
	}

	private void OnCommunicateFinished(int communicateId)
	{
		if (communicateId == CommunicateId)
		{
			Blackboard.RemoveTag(EBehaviorTreeTag.CanCommunicateAgain);
			SubmitNode();
		}
	}

	private void OnCommunicateAgain(int communicateId)
	{
		if (communicateId == CommunicateId)
		{
			OpenCommunicate();
		}
	}

	private void OnLogicTreeTrackUpdate(BtType btType, long? treeIncId)
	{
		if (treeIncId == TreeIncId && !UiManager.Instance.IsViewShow(EUiViewName.BattleView))
		{
			TriggerTrack = Blackboard.IsTracking;
		}
	}

	private void OnBattleViewShow()
	{
		if (TriggerTrack && !UiManager.Instance.IsViewShow(EUiViewName.CommunicateView))
		{
			OpenCommunicate();
			TriggerTrack = false;
		}
	}

	private void OnCloseView(EUiViewName viewName, int _)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		if (!(viewName != EUiViewName.CommunicateView) && (int)ChildQuestStatus == 3)
		{
			Blackboard.AddTag(EBehaviorTreeTag.CanCommunicateAgain);
			if (!AddedRedDot && (int)BtType == 1)
			{
				AddedRedDot = true;
				QuestNewController.Instance.RedDotRequest(TreeConfigId, EQuestRedDotOperate.Add);
			}
		}
	}

	private void OpenCommunicate()
	{
		Blackboard.RemoveTag(EBehaviorTreeTag.CanCommunicateAgain);
		CommunicateViewOpenParam param = new CommunicateViewOpenParam(CommunicateId, AutoAnswer == true);
		UiManager.Instance.OpenView(EUiViewName.CommunicateView, param);
	}

	private void OnChangeMode()
	{
		UiManager.Instance.CloseView(EUiViewName.CommunicateView);
	}

	protected override bool CheckCanSubmitAboutFocusMode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)BtType != 1)
		{
			return true;
		}
		return !QuestNewModel.Instance.CheckNeedBanQuestPushByFocusMode(TreeConfigId);
	}

	protected override void BecauseOfFocusModeNoSubmit()
	{
		TriggerTrack = Blackboard.IsTracking;
	}
}
