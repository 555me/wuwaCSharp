using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree.Express;

public class TrackTextExpressController
{
	private readonly Blackboard Blackboard;

	private readonly TreeTrackTextExpressionInfo UiBlackBoardTrackTextInfo;

	private readonly TreeTrackTextExpressionInfo UiCustomTrackTextInfo = new TreeTrackTextExpressionInfo();

	private readonly Dictionary<int, bool> TextExpressUse = new Dictionary<int, bool>();

	private readonly List<BtCustomUiConfig> CustomUiConfigs = new List<BtCustomUiConfig>();

	private bool TextExpressing;

	private TimerHandle? UpdateTrackTextTimerHandle;

	public TrackTextExpressController(Blackboard blackboard)
	{
		Blackboard = blackboard;
		UiBlackBoardTrackTextInfo = blackboard.UiTrackTextInfo;
	}

	public void Clear()
	{
		UiCustomTrackTextInfo.Clear();
		UiBlackBoardTrackTextInfo.Clear();
		CustomUiConfigs.Clear();
		TextExpressUse.Clear();
		LevelPlayModel.Instance.ChangeLevelPlayTrackRange(Blackboard.TreeConfigId, null);
		EndTextExpress();
	}

	public void EnableTrack(bool value, ESetTrackReason reason = ESetTrackReason.None)
	{
		if (value)
		{
			StartTextExpress();
			return;
		}
		ETreeTextExpressReason reason2 = ETreeTextExpressReason.None;
		if (reason == ESetTrackReason.QuestFinished)
		{
			reason2 = ETreeTextExpressReason.QuestFinished;
		}
		EndTextExpress(reason2);
	}

	public void StartTextExpress(ETreeTextExpressReason reason = ETreeTextExpressReason.None)
	{
		TextExpressUse[(int)reason] = true;
		if (!Blackboard.IsOccupied && !Blackboard.IsTrackBoundToParent)
		{
			StartShowTextImp(reason);
		}
	}

	private void StartShowTextImp(ETreeTextExpressReason reason)
	{
		if (!Blackboard.IsTrackBoundToParent && !TextExpressing)
		{
			bool p = Blackboard.ContainTag(EBehaviorTreeTag.SkipMissionPanelAnim) || AutoRunModel.Instance.GetAutoRunMode() != EAutoRunMode.Disabled;
			EventSystem.Instance.Emit(EEventName.GeneralLogicTreeStartShowTrackText, Blackboard.CreateShowData(), reason, p);
			TextExpressing = true;
		}
	}

	public void EndTextExpress(ETreeTextExpressReason reason = ETreeTextExpressReason.None)
	{
		if (reason == ETreeTextExpressReason.QuestFinished)
		{
			TextExpressUse.Clear();
		}
		else
		{
			TextExpressUse.Remove((int)reason);
		}
		if (TextExpressUse.Count == 0)
		{
			EndShowTextImp(reason);
		}
	}

	public void UpdateOnNodeStatusChange(BehaviorNodeBase node, NodeStatus newStatus, ENodeStatusUpdateReason reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		UpdateTrackTextData(node, newStatus);
		bool bSentUpdateTips = SendUpdateTips(node, newStatus, reason);
		UpdateTextExpress(bSentUpdateTips);
	}

	public void UpdateTextDataOnly()
	{
		SetCommonTextData();
	}

	public void OnBtApplyExpressionOccupation(bool bSelf)
	{
		if (!bSelf)
		{
			EndShowTextImp(ETreeTextExpressReason.TextOccupation);
		}
	}

	public void OnBtReleaseExpressionOccupation(bool bSelf)
	{
		if (!bSelf && TextExpressUse.Count != 0)
		{
			StartShowTextImp(ETreeTextExpressReason.TextOccupation);
		}
	}

	public void OnSuspend(int nodeId, EBehaviorTreeSuspendType suspendType)
	{
		switch (suspendType)
		{
		case EBehaviorTreeSuspendType.Occupation:
			UpdateSuspendTrackTextData(nodeId, suspendType);
			break;
		case EBehaviorTreeSuspendType.Online:
			EndShowTextImp(ETreeTextExpressReason.Online);
			break;
		}
	}

	public void OnCancelSuspend()
	{
		ProcessChallengeUi();
		if (TextExpressUse.Count != 0)
		{
			StartShowTextImp(ETreeTextExpressReason.TextOccupation);
		}
	}

	private void EndShowTextImp(ETreeTextExpressReason reason)
	{
		if (!Blackboard.IsTrackBoundToParent && TextExpressing)
		{
			bool p = Blackboard.ContainTag(EBehaviorTreeTag.SkipMissionPanelAnim) || AutoRunModel.Instance.GetAutoRunMode() != EAutoRunMode.Disabled;
			EventSystem.Instance.Emit(EEventName.GeneralLogicTreeEndShowTrackText, Blackboard.TreeIncId, reason, p);
			GeneralLogicTreeController.Instance.TryReleaseExpressionOccupation(Blackboard.TreeIncId);
			TextExpressing = false;
			if (TimerSystem.Instance.Has(UpdateTrackTextTimerHandle))
			{
				TimerSystem.Instance.Remove(UpdateTrackTextTimerHandle);
			}
		}
	}

	private void UpdateTextExpress(bool bSentUpdateTips)
	{
		if (!Blackboard.IsTrackBoundToParent && !(!TextExpressing | bSentUpdateTips))
		{
			if (TimerSystem.Instance.Has(UpdateTrackTextTimerHandle))
			{
				TimerSystem.Instance.Remove(UpdateTrackTextTimerHandle);
			}
			UpdateTrackTextTimerHandle = DoDelayUpdate();
		}
	}

	private TimerHandle? DoDelayUpdate()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		return TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (TextExpressing)
			{
				bool p = Blackboard.ContainTag(EBehaviorTreeTag.SkipMissionPanelAnim) || AutoRunModel.Instance.GetAutoRunMode() != EAutoRunMode.Disabled;
				EventSystem.Instance.Emit(EEventName.GeneralLogicTreeUpdateShowTrackText, Blackboard.CreateShowData(), p);
			}
		}), 100f, (Stat)null, (string)null, true, 1f);
	}

	private bool SendUpdateTips(BehaviorNodeBase node, NodeStatus newStatus, ENodeStatusUpdateReason reason)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (reason != ENodeStatusUpdateReason.ServerUpdateNodeStatus || (int)newStatus != 2 || ((int)Blackboard.BtType != 1 && (int)Blackboard.BtType != 5))
		{
			return false;
		}
		int? num = QuestNewModel.Instance.GetCurTrackedQuest()?.Id;
		if (Blackboard.TreeConfigId == num)
		{
			return false;
		}
		if (!node.ContainTag(EBehaviorTreeTag.CanShow) || node.ContainTag(EBehaviorTreeTag.HideQuestUpdateTips))
		{
			return false;
		}
		if (string.IsNullOrEmpty(GeneralLogicTreeController.Instance.GetNodeTrackText(Blackboard.TreeIncId, node.NodeId)))
		{
			return false;
		}
		GeneralLogicTreeModel.Instance.SaveUpdateInfo(Blackboard.TreeIncId, node.NodeId);
		return true;
	}

	private void UpdateTrackTextData(BehaviorNodeBase node, NodeStatus newStatus)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected I4, but got Unknown
		if (node is LogicNodeBase logicNodeBase)
		{
			switch (newStatus - 2)
			{
			case 0:
				if (logicNodeBase.ContainTag(EBehaviorTreeTag.CanShow))
				{
					SetCustomUiConfig(logicNodeBase.NodeId, logicNodeBase.CustomUiConfig);
				}
				break;
			case 2:
			case 3:
			case 5:
				SetCustomUiConfig(logicNodeBase.NodeId, null);
				break;
			case 1:
			case 4:
				break;
			}
		}
		else if (!Blackboard.ContainTag(EBehaviorTreeTag.CustomUi))
		{
			SetCommonTextData();
		}
	}

	private void SetCustomUiConfig(int nodeId, IQuestScheduleConfig? config)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Invalid comparison between Unknown and I4
		int num = CustomUiConfigs.FindIndex((BtCustomUiConfig value) => value.SourceOfAdd == nodeId);
		if (config != null)
		{
			if (num < 0)
			{
				CustomUiConfigs.Add(new BtCustomUiConfig(nodeId, config));
			}
			else
			{
				CustomUiConfigs[num].CustomUiConfig = config;
			}
		}
		else
		{
			if (num < 0)
			{
				return;
			}
			CustomUiConfigs.RemoveAt(num);
		}
		Blackboard.RemoveTag(EBehaviorTreeTag.CustomUi);
		Blackboard.RemoveTag(EBehaviorTreeTag.ChallengeUi);
		int? trackRadius = null;
		if (CustomUiConfigs.Count != 0)
		{
			Blackboard.AddTag(EBehaviorTreeTag.CustomUi);
			List<BtCustomUiConfig> customUiConfigs = CustomUiConfigs;
			IQuestScheduleConfig customUiConfig = customUiConfigs[customUiConfigs.Count - 1].CustomUiConfig;
			UiCustomTrackTextInfo.CopyConfig(customUiConfig);
			ILevelPlayTrackRadius trackRadius2 = customUiConfig.TrackRadius;
			trackRadius = ((trackRadius2 != null) ? new int?(trackRadius2.TrackRadius) : ((int?)null));
			if ((int)customUiConfig.UiType == 1)
			{
				Blackboard.AddTag(EBehaviorTreeTag.ChallengeUi);
			}
			UiBlackBoardTrackTextInfo.Clear();
			UiBlackBoardTrackTextInfo.CopyConfig(customUiConfig);
		}
		else
		{
			SetCommonTextData();
		}
		LevelPlayModel.Instance.ChangeLevelPlayTrackRange(Blackboard.TreeConfigId, trackRadius);
	}

	private void SetCommonTextData()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00e2: Expected Obj, but got Unknown
		UiBlackBoardTrackTextInfo.Clear();
		Dictionary<int, BehaviorNodeBase> nodesByGroupId = Blackboard.GetNodesByGroupId(ENodeGroup.IsProcessing);
		if (nodesByGroupId == null)
		{
			return;
		}
		int num = 0;
		foreach (var (childQuestId, behaviorNodeBase2) in nodesByGroupId)
		{
			if (behaviorNodeBase2.ContainTag(EBehaviorTreeTag.CanShow) && behaviorNodeBase2.TrackTextConfig != null)
			{
				UiBlackBoardTrackTextInfo.SetMainTitle(new IQuestScheduleMainTitle
				{
					TidTitle = behaviorNodeBase2.TrackTextConfig,
					QuestScheduleType = (IQuestScheduleType)new IQuestScheduleChildQuestCompleted
					{
						Type = (EQuestScheduleType)1,
						ChildQuestId = childQuestId,
						ShowTracking = true
					}
				});
				UiBlackBoardTrackTextInfo.AddSubTitle(new IQuestScheduleSubTitle
				{
					TidTitle = behaviorNodeBase2.TrackTextConfig,
					QuestScheduleType = (IQuestScheduleType)new IQuestScheduleChildQuestCompleted
					{
						Type = (EQuestScheduleType)1,
						ChildQuestId = childQuestId,
						ShowTracking = true
					}
				});
				num++;
			}
		}
		if (num == 1)
		{
			UiBlackBoardTrackTextInfo.ClearSubTitle();
		}
		else
		{
			UiBlackBoardTrackTextInfo.SetMainTitle((IQuestScheduleMainTitle?)null);
		}
	}

	private void UpdateSuspendTrackTextData(int nodeId, EBehaviorTreeSuspendType suspendType)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0052: Expected Obj, but got Unknown
		UiBlackBoardTrackTextInfo.Clear();
		if (suspendType == EBehaviorTreeSuspendType.Occupation && !StringUtils.IsBlank(PublicUtil.Instance.GetConfigTextByKey("TaskOccupyGeneralDes_1001")))
		{
			UiBlackBoardTrackTextInfo.SetMainTitle(new IQuestScheduleMainTitle
			{
				TidTitle = "TaskOccupyGeneralDes_1001",
				QuestScheduleType = new IQuestScheduleType
				{
					Type = (EQuestScheduleType)0
				}
			});
			UiBlackBoardTrackTextInfo.ClearSubTitle();
			Blackboard.AddTag(EBehaviorTreeTag.SuspendingCanShow);
		}
	}

	private void ProcessChallengeUi()
	{
		if (Blackboard.ContainTag(EBehaviorTreeTag.CustomUi))
		{
			UiBlackBoardTrackTextInfo.Clear();
			UiBlackBoardTrackTextInfo.CopyConfig(UiCustomTrackTextInfo);
		}
	}
}
