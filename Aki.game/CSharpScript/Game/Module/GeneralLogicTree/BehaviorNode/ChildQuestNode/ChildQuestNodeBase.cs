using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public abstract class ChildQuestNodeBase(int nodeId) : BehaviorNodeBase(nodeId)
{
	public EChildQuest ChildQuestType = (EChildQuest)15;

	public int CustomTrackIconId;

	public int CustomTrackUiPrefabId;

	protected bool Submitting;

	protected ChildQuestNodeStatus ChildQuestStatus;

	public ITrackAreaText? ModifyTrackAreaTextConfig;

	public ITrackCustomBoard? TrackCustomBoard;

	public override EBtNode NodeType => (EBtNode)11;

	protected virtual List<int>? CorrelativeEntities => null;

	public bool CanGiveUp
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)ChildQuestStatus == 3;
		}
	}

	public bool InProgress
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)ChildQuestStatus == 3;
		}
	}

	public bool IsFinished
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)ChildQuestStatus == 4;
		}
	}

	public ITrackLevelPlay? TrackLevelPlay
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			ITrackTarget? trackTarget = TrackTarget;
			if (trackTarget != null && (int)trackTarget.TrackType.Type == 4)
			{
				ITrackType trackType = TrackTarget.TrackType;
				return (ITrackLevelPlay?)(object)((trackType is ITrackLevelPlay) ? trackType : null);
			}
			return null;
		}
	}

	public override void Init(Blackboard blackBoard, ENodeStatusUpdateReason reason, NodeInfo data, IBtNode config, BtType btType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((config is IChildQuestBtNode) ? config : null);
		if (val != null)
		{
			base.Init(blackBoard, reason, data, config, btType);
			ChildQuestStatus = (ChildQuestNodeStatus)0;
			CustomTrackIconId = val.CustomIcon.GetValueOrDefault();
			CustomTrackUiPrefabId = val.CustomTrackUiPrefabId.GetValueOrDefault();
			ChildQuestNodeInfo childQuestNodeInfo = data.Info.ChildQuestNodeInfo;
			if (childQuestNodeInfo != null)
			{
				UpdateChildQuestStatus(childQuestNodeInfo.Status, reason);
				UpdateProgress(childQuestNodeInfo.Progress, reason);
			}
		}
	}

	public void UpdateChildQuestStatus(ChildQuestNodeStatus status, ENodeStatusUpdateReason reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		ChildQuestNodeStatus childQuestStatus = ChildQuestStatus;
		ChildQuestStatus = status;
		if (childQuestStatus == ChildQuestStatus)
		{
			return;
		}
		if ((int)status != 3)
		{
			if ((int)status == 4)
			{
				Finish();
			}
		}
		else
		{
			Start(reason);
		}
		EventSystem.Instance.Emit<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeChildQuestNodeStatusChange, Context, childQuestStatus, status, reason);
		EventSystem.Instance.EmitWithTarget<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus, ENodeStatusUpdateReason>(Blackboard, EEventName.OnLogicTreeChildQuestNodeStatusChange, Context, childQuestStatus, status, reason);
		EventSystem.Instance.Emit<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus>(EEventName.AfterLogicTreeChildQuestNodeStatusChange, Context, childQuestStatus, status);
	}

	protected override void OnNodeActive()
	{
		AddTag(EBehaviorTreeTag.CanShow, NodeId.ToString());
		if (ModifyTrackAreaTextConfig != null)
		{
			Blackboard?.AddModifyTrackAreaConfig(NodeId, ModifyTrackAreaTextConfig);
		}
		ITrackLevelPlay trackLevelPlay = TrackLevelPlay;
		if (trackLevelPlay != null)
		{
			GeneralLogicTreeModel.Instance.AddLevelPlayTrackBinding(NodeId, TreeIncId, trackLevelPlay.LevelPlayId);
			Blackboard?.AddTag(EBehaviorTreeTag.BindingLevelPlayTrack, NodeId.ToString());
		}
	}

	private void Start(ENodeStatusUpdateReason reason)
	{
		AddEventsOnChildQuestStart();
		OnStart(reason);
	}

	private void Finish()
	{
		End(bFinished: true);
	}

	protected override void OnNodeDeActive(bool success)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		RemoveTag(EBehaviorTreeTag.CanShow, NodeId.ToString());
		if (!success)
		{
			End(bFinished: false);
			ChildQuestStatus = (ChildQuestNodeStatus)0;
		}
		if (ModifyTrackAreaTextConfig != null)
		{
			Blackboard?.RemoveModifyTrackAreaConfig(NodeId);
		}
		ITrackLevelPlay trackLevelPlay = TrackLevelPlay;
		if (trackLevelPlay != null)
		{
			GeneralLogicTreeModel.Instance.RemoveLevelPlayTrackBinding(TreeIncId, trackLevelPlay.LevelPlayId);
			Blackboard?.RemoveTag(EBehaviorTreeTag.BindingLevelPlayTrack, NodeId.ToString());
		}
	}

	private void End(bool bFinished)
	{
		RemoveEventsOnChildQuestEnd();
		OnEnd(bFinished);
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		ChildQuestType = val.Condition.Type;
		if (val.HideTip == true)
		{
			AddTag(EBehaviorTreeTag.HideQuestUpdateTips);
		}
		if (val.HideUiExceptTaskList == true)
		{
			AddTag(EBehaviorTreeTag.HideTrackExpression);
			AddTag(EBehaviorTreeTag.HideQuestUpdateTips);
		}
		if (val.HideUi == true)
		{
			AddTag(EBehaviorTreeTag.HideTrackExpression);
			AddTag(EBehaviorTreeTag.HideQuestUpdateTips);
			AddTag(EBehaviorTreeTag.HideInAllView);
		}
		if (val.ShowNavigation == true)
		{
			AddTag(EBehaviorTreeTag.ShowNavigation);
			NavigationStyle = val.NavigationStyle.GetValueOrDefault();
		}
		if (val.AlwaysShowNavigation == true)
		{
			AddTag(EBehaviorTreeTag.AlwaysShowNavigation);
		}
		TrackTarget = val.TrackTarget;
		TrackTextConfig = val.TidTip;
		MultiTrackText = PublicUtil.Instance.GetConfigTextByKey(TrackTextConfig);
		ModifyTrackAreaTextConfig = val.ModifyTrackAreaText;
		ShowTipBeforeEnterActions = val.ShowTipBeforeEnterActions == true;
		TrackCustomBoard = val.TrackCustomBoard;
		return true;
	}

	protected virtual void OnStart(ENodeStatusUpdateReason reason)
	{
	}

	protected virtual void OnEnd(bool bFinished)
	{
	}

	protected virtual void AddEventsOnChildQuestStart()
	{
	}

	protected virtual void RemoveEventsOnChildQuestEnd()
	{
	}

	protected virtual void SubmitNode(GeneralLogicTreeNodeExtraInfo? parkourInfo = null)
	{
		if (!Blackboard.ContainTag(EBehaviorTreeTag.RollbackWaiting) && !Submitting && !Blackboard.IsSuspend())
		{
			if (!CheckCanSubmitAboutFocusMode())
			{
				BecauseOfFocusModeNoSubmit();
				return;
			}
			OnBeforeSubmit();
			GeneralLogicTreeController.Instance.RequestSubmitNode(Context, OnAfterSubmit, parkourInfo);
		}
	}

	protected virtual void OnBeforeSubmit()
	{
		Submitting = true;
	}

	protected virtual void OnAfterSubmit(bool submitSuccess)
	{
		Submitting = false;
	}

	protected virtual bool CheckCanSubmitAboutFocusMode()
	{
		return true;
	}

	protected virtual void BecauseOfFocusModeNoSubmit()
	{
	}

	public List<int>? GetCorrelativeEntities()
	{
		return CorrelativeEntities;
	}
}
