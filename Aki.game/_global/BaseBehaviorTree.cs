using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree;
using CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree.Express;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;
using CSharpScript.Game.Module.GeneralLogicTree.Define;
using CSharpScript.Game.Module.Sheriff;
using UnrealEngine;

public class BaseBehaviorTree
{
	protected readonly Blackboard BlackBoard = new Blackboard();

	protected DynamicFlowInfo? FlowInfo;

	public BehaviorTreeExpressionComponent? Expression;

	public BindingExpressionComponentHolder? BindingExpressionHolder;

	public ForceClosedRestrictionComponentHolder? ForceClosedRestrictionHolder;

	protected BehaviorTreeTimerCenter? TimerCenter;

	protected BehaviorTreeSuspendComponent? Suspend;

	private readonly List<int> CurrentCorrelativeEntities = new List<int>();

	private readonly Queue<BehaviorTreePendingProcess> PendingProcess = new Queue<BehaviorTreePendingProcess>(4);

	protected int InnerFailNodeId;

	public bool IsPendingDestroy;

	public BtType BtType
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return BlackBoard.BtType;
		}
	}

	public long TreeIncId => BlackBoard.TreeIncId;

	public int TreeConfigId => BlackBoard.TreeConfigId;

	public int DungeonId => BlackBoard.DungeonId;

	public int FailNodeId => InnerFailNodeId;

	public void ClearFailNodeId()
	{
		InnerFailNodeId = 0;
	}

	public BaseBehaviorTree(long id, int configId, BtType btType, int dungeonId, int taskMarkTableId, string onlineType, int showPriority, bool? bNewQuest = null, bool? bDisableExpression = null)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		BlackBoard.Init(btType, id, configId, dungeonId, taskMarkTableId, onlineType, showPriority, bDisableExpression == true);
		if (bNewQuest == true)
		{
			BlackBoard.AddTag(EBehaviorTreeTag.NewQuest);
		}
	}

	public void InitTree(TreeInfo treeInfo, bool bSleep = false)
	{
		InitComponents();
		SetSleep(bSleep);
		Recover(treeInfo);
		OnAddEvent();
	}

	public void Destroy()
	{
		OnRemoveEvent();
		ForceClosedRestrictionHolder?.Destroy();
		BlackBoard.Dispose();
		Expression?.Dispose();
		FlowInfo?.Dispose();
		TimerCenter?.Dispose();
		BindingExpressionHolder?.Destroy();
	}

	protected BehaviorNodeBase? CreateNode(ENodeStatusUpdateReason reason, NodeInfo data)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (BlackBoard.IsSleeping)
		{
			BtPendingCreateNode data2 = new BtPendingCreateNode
			{
				Reason = reason,
				NodeInfo = data
			};
			AddToPendingProcessList(data2);
			return null;
		}
		if (data == null)
		{
			return null;
		}
		IBtNode nodeConfig = BlackBoard.GetNodeConfig(data.NodeId);
		if (nodeConfig == null)
		{
			return null;
		}
		BehaviorNodeBase behaviorNodeBase = NodeTypeDefine.NewNodeObj(nodeConfig);
		if (behaviorNodeBase == null)
		{
			return null;
		}
		BlackBoard.AddNode(data.NodeId, behaviorNodeBase);
		BlackBoard.AddNodeToStatusGroup(behaviorNodeBase, data.Info.Status);
		behaviorNodeBase.Init(BlackBoard, reason, data, nodeConfig, BtType);
		ForceClosedRestrictionHolder?.RefreshNode();
		return behaviorNodeBase;
	}

	private void AddToPendingProcessList(BehaviorTreePendingProcess data)
	{
		PendingProcess.Push(data);
	}

	private void InitComponents()
	{
		FlowInfo = new DynamicFlowInfo();
		TimerCenter = new BehaviorTreeTimerCenter(TreeIncId, BlackBoard);
		Suspend = new BehaviorTreeSuspendComponent(TreeIncId, BlackBoard);
		ForceClosedRestrictionHolder = new ForceClosedRestrictionComponentHolder(BlackBoard);
		ForceClosedRestrictionHolder.Init();
		if (!BlackBoard.NoExpression)
		{
			Expression = new BehaviorTreeExpressionComponent(BlackBoard);
			Expression.Init();
			BindingExpressionHolder = new BindingExpressionComponentHolder(BlackBoard);
			BindingExpressionHolder.Init();
		}
	}

	public void Recover(TreeInfo? treeInfo)
	{
		if (treeInfo != null)
		{
			RecoverNodes((IDictionary<int, NodeInfo>)treeInfo.Nodes);
			RecoverTimers((IList<TimerInfoPb>)treeInfo.TimerInfos);
			RecoverVars((IDictionary<string, VarDefinePb>)treeInfo.Vars);
			UpdateOccupations(treeInfo.SuspendNodeId, treeInfo.SuspendType, (IReadOnlyList<OccupationPbInfo>)treeInfo.OccupationInfo);
			PerformController.Instance.RecoverTreeInfo((IList<CharacterLookAtInfo>)treeInfo.CharacterLookAtInfos);
		}
	}

	private void RecoverNodes(IDictionary<int, NodeInfo> nodes)
	{
		RecoverSceneMusicMute(nodes);
		foreach (int key in nodes.Keys)
		{
			NodeInfo nodeInfo = new NodeInfo
			{
				Info = nodes[key],
				NodeId = key
			};
			if (GetNode(nodeInfo.NodeId) != null)
			{
				Log.Instance.Warn((ELogModule)157, (ELogAuthor)19, "创建节点时：节点已存在", new ReadOnlySpan<(string, object)>(("节点Id", (object)nodeInfo.NodeId)));
			}
			else
			{
				CreateNode(ENodeStatusUpdateReason.Recover, nodeInfo);
			}
		}
	}

	private void RecoverSceneMusicMute(IDictionary<int, NodeInfo> nodes)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		if (BlackBoard.IsSleeping)
		{
			return;
		}
		foreach (var (nodeId, val2) in nodes)
		{
			if ((int)val2.Status == 2)
			{
				IBtNode? nodeConfig = BlackBoard.GetNodeConfig(nodeId);
				ILogicBtNode val3 = (ILogicBtNode)(object)((nodeConfig is ILogicBtNode) ? nodeConfig : null);
				bool flag = val3 != null && val3.DisableSceneMusic != null;
				if (flag)
				{
					EBtNode type = ((IBtNode)val3).Type;
					bool flag2 = (((int)type == 6 || (int)type == 8) ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					GameAudioController.Instance.AddSceneMusicMuteReason(LogicNodeBase.GetSceneMusicMuteReason(TreeIncId, nodeId));
				}
			}
		}
	}

	private void RecoverTimers(IList<TimerInfoPb> timerInfos)
	{
		foreach (TimerInfoPb timerInfo in timerInfos)
		{
			UpdateTimer(timerInfo);
		}
	}

	private void RecoverVars(IDictionary<string, VarDefinePb> vars)
	{
		foreach (string key in vars.Keys)
		{
			VarDefinePb varDefine = vars[key];
			BlackBoard.UpdateTreeVar(key, varDefine);
		}
	}

	private void OnAddEvent()
	{
		EventSystem.Instance.AddWithTarget(BlackBoard, EEventName.GeneralLogicTreeRollbackWaitingUpdate, OnGeneralLogicTreeRollbackWaitingUpdate);
	}

	private void OnRemoveEvent()
	{
		if (EventSystem.Instance.Has<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(EEventName.OnTeamLivingStateChange, OnTeamLivingStateChange))
		{
			EventSystem.Instance.Remove<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(EEventName.OnTeamLivingStateChange, OnTeamLivingStateChange);
		}
		if (EventSystem.Instance.HasWithTarget(BlackBoard, EEventName.GeneralLogicTreeRollbackWaitingUpdate, OnGeneralLogicTreeRollbackWaitingUpdate))
		{
			EventSystem.Instance.RemoveWithTarget(BlackBoard, EEventName.GeneralLogicTreeRollbackWaitingUpdate, OnGeneralLogicTreeRollbackWaitingUpdate);
		}
	}

	public void SetSleep(bool value)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		BlackBoard.IsSleeping = value;
		if (value || PendingProcess.Size == 0)
		{
			return;
		}
		for (BehaviorTreePendingProcess behaviorTreePendingProcess = PendingProcess.Pop(); behaviorTreePendingProcess != null; behaviorTreePendingProcess = ((PendingProcess.Size > 0) ? PendingProcess.Pop() : null))
		{
			if (!(behaviorTreePendingProcess is BtPendingCreateNode btPendingCreateNode))
			{
				if (!(behaviorTreePendingProcess is BtPendingUpdateNodeStatus btPendingUpdateNodeStatus))
				{
					if (!(behaviorTreePendingProcess is BtPendingUpdateNodeProgress btPendingUpdateNodeProgress))
					{
						if (!(behaviorTreePendingProcess is BtPendingUpdateChildQuestNodeStatus btPendingUpdateChildQuestNodeStatus))
						{
							if (!(behaviorTreePendingProcess is BtPendingUpdateSetTrack btPendingUpdateSetTrack))
							{
								if (!(behaviorTreePendingProcess is BtPendingDoAction btPendingDoAction))
								{
									if (!(behaviorTreePendingProcess is BtPendingUpdateUpdateTimer btPendingUpdateUpdateTimer))
									{
										if (!(behaviorTreePendingProcess is BtPendingUpdateOccupations btPendingUpdateOccupations))
										{
											if (behaviorTreePendingProcess is BtPendingUpdateTreeVars btPendingUpdateTreeVars)
											{
												UpdateTreeVars(btPendingUpdateTreeVars.Notify);
											}
										}
										else
										{
											UpdateOccupations(btPendingUpdateOccupations.SuspendNodeId, btPendingUpdateOccupations.SuspendType, btPendingUpdateOccupations.OccupationInfo);
										}
									}
									else
									{
										UpdateTimer(btPendingUpdateUpdateTimer.TimerInfo);
									}
								}
								else
								{
									DoAction(btPendingDoAction.Context, btPendingDoAction.NodeId, btPendingDoAction.PlayerId, btPendingDoAction.SessionId, btPendingDoAction.StartIndex, btPendingDoAction.EndIndex, btPendingDoAction.NeedFinishReq);
								}
							}
							else
							{
								SetTrack(btPendingUpdateSetTrack.Value);
							}
						}
						else
						{
							UpdateChildQuestNodeState(btPendingUpdateChildQuestNodeStatus.NodeId, btPendingUpdateChildQuestNodeStatus.NodeStatus, btPendingUpdateChildQuestNodeStatus.Reason);
						}
					}
					else
					{
						UpdateNodeProgress(btPendingUpdateNodeProgress.NodeId, btPendingUpdateNodeProgress.NodeInfo);
					}
				}
				else
				{
					UpdateNodeState(btPendingUpdateNodeStatus.Reason, btPendingUpdateNodeStatus.NodeId, btPendingUpdateNodeStatus.NodeStatus);
				}
			}
			else
			{
				CreateNode(btPendingCreateNode.Reason, btPendingCreateNode.NodeInfo);
			}
		}
	}

	public void UpdateNodeState(ENodeStatusUpdateReason reason, int nodeId, NodeStatus nodeStatus)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (BlackBoard.IsSleeping)
		{
			BtPendingUpdateNodeStatus data = new BtPendingUpdateNodeStatus
			{
				Reason = reason,
				NodeId = nodeId,
				NodeStatus = nodeStatus
			};
			AddToPendingProcessList(data);
			return;
		}
		BehaviorNodeBase node = GetNode(nodeId);
		if (node != null)
		{
			BlackBoard.UpdateNodeInStatusGroup(node, node.Status, nodeStatus);
			node.UpdateStatus(reason, nodeStatus);
			ForceClosedRestrictionHolder?.RefreshNode();
		}
		else
		{
			NodeInfo data2 = new NodeInfo
			{
				NodeId = nodeId,
				Info = new NodeInfo
				{
					Status = nodeStatus
				}
			};
			CreateNode(reason, data2);
		}
	}

	public void UpdateNodeProgress(int nodeId, ChildQuestNodeProgress? data)
	{
		if (BlackBoard.IsSleeping)
		{
			BtPendingUpdateNodeProgress data2 = new BtPendingUpdateNodeProgress
			{
				NodeId = nodeId,
				NodeInfo = data
			};
			AddToPendingProcessList(data2);
		}
		else if (data != null)
		{
			GetNode(nodeId)?.UpdateProgress(data);
		}
	}

	public void UpdateChildQuestNodeState(int nodeId, ChildQuestNodeStatus nodeStatus, ENodeStatusUpdateReason reason)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (BlackBoard.IsSleeping)
		{
			BtPendingUpdateChildQuestNodeStatus data = new BtPendingUpdateChildQuestNodeStatus
			{
				NodeId = nodeId,
				NodeStatus = nodeStatus,
				Reason = reason
			};
			AddToPendingProcessList(data);
		}
		else if (GetNode(nodeId) is ChildQuestNodeBase childQuestNodeBase)
		{
			childQuestNodeBase.UpdateChildQuestStatus(nodeStatus, reason);
		}
	}

	public BehaviorNodeBase? GetNode(int nodeId)
	{
		return BlackBoard.GetNode(nodeId);
	}

	public Dictionary<int, BehaviorNodeBase>? GetNodesByGroupId(ENodeGroup group)
	{
		return BlackBoard.GetNodesByGroupId(group);
	}

	public VarDefinePb? GetTreeVarByKey(string key)
	{
		return BlackBoard.GetTreeVar(key);
	}

	public void AddTreeVarUpdateDelegate(string key, TTreeVarUpdateDelegate delegat)
	{
		BlackBoard.AddTreeVarUpdateDelegate(key, delegat);
	}

	public void RemoveTreeVarUpdateDelegate(string key, TTreeVarUpdateDelegate @delegate)
	{
		BlackBoard.RemoveTreeVarUpdateDelegate(key, @delegate);
	}

	public bool CheckCanGiveUp()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		if (!CreatureModel.Instance.IsMyWorld())
		{
			return false;
		}
		QuestFailedBehaviorNode processingCanGiveupFailedNode = GetProcessingCanGiveupFailedNode();
		if (processingCanGiveupFailedNode == null)
		{
			return false;
		}
		if (processingCanGiveupFailedNode.CanGiveUp != true)
		{
			return false;
		}
		Dictionary<int, BehaviorNodeBase> nodesByGroupId = GetNodesByGroupId(ENodeGroup.IsProcessing);
		if (nodesByGroupId == null)
		{
			return false;
		}
		bool result = true;
		foreach (BehaviorNodeBase value in nodesByGroupId.Values)
		{
			if ((int)value.NodeType == 11 && value is ChildQuestNodeBase && !((ChildQuestNodeBase)value).CanGiveUp)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public QuestFailedBehaviorNode? GetProcessingCanGiveupFailedNode()
	{
		Dictionary<int, BehaviorNodeBase> nodesByGroupId = GetNodesByGroupId(ENodeGroup.IsProcessing);
		if (nodesByGroupId == null)
		{
			return null;
		}
		QuestFailedBehaviorNode result = null;
		foreach (BehaviorNodeBase value in nodesByGroupId.Values)
		{
			if (value is QuestFailedBehaviorNode questFailedBehaviorNode && questFailedBehaviorNode.CanGiveUp == true)
			{
				result = questFailedBehaviorNode;
				break;
			}
		}
		return result;
	}

	public QuestFailedBehaviorNode? GetProcessingFailedNode()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		Dictionary<int, BehaviorNodeBase> nodesByGroupId = GetNodesByGroupId(ENodeGroup.IsProcessing);
		if (nodesByGroupId == null)
		{
			return null;
		}
		QuestFailedBehaviorNode result = null;
		foreach (BehaviorNodeBase value in nodesByGroupId.Values)
		{
			if ((int)value.NodeType == 2)
			{
				result = value as QuestFailedBehaviorNode;
				break;
			}
		}
		return result;
	}

	public BehaviorNodeBase? GetCurrentActiveChildQuestNode(bool bIgnoreNoTrackExpression = true)
	{
		return BlackBoard.GetCurrentActiveChildQuestNode(bIgnoreNoTrackExpression);
	}

	public List<int>? GetActiveChildQuestNodesId()
	{
		return BlackBoard.GetActiveChildQuestNodesId();
	}

	public List<BehaviorNodeBase>? GetCurrentActiveChildQuestNodes()
	{
		return BlackBoard.GetActiveChildQuestNodes();
	}

	public List<BehaviorNodeBase> GetCurrentActiveLogicNodes()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		Dictionary<int, BehaviorNodeBase> nodesByGroupId = BlackBoard.GetNodesByGroupId(ENodeGroup.IsProcessing);
		if (nodesByGroupId == null)
		{
			return new List<BehaviorNodeBase>();
		}
		List<BehaviorNodeBase> list = new List<BehaviorNodeBase>();
		foreach (BehaviorNodeBase value in nodesByGroupId.Values)
		{
			if ((int)value.NodeType == 10 || (int)value.NodeType == 8 || (int)value.NodeType == 7 || (int)value.NodeType == 6)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public IReadOnlyList<int>? GetCurrentCorrelativeEntities()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		Dictionary<int, BehaviorNodeBase> nodesByGroupId = GetNodesByGroupId(ENodeGroup.IsProcessing);
		if (nodesByGroupId == null)
		{
			return null;
		}
		CurrentCorrelativeEntities.Clear();
		foreach (BehaviorNodeBase value in nodesByGroupId.Values)
		{
			if ((int)value.NodeType == 11 && value is ChildQuestNodeBase childQuestNodeBase)
			{
				List<int> correlativeEntities = childQuestNodeBase.GetCorrelativeEntities();
				if (correlativeEntities != null)
				{
					CurrentCorrelativeEntities.AddRange(correlativeEntities);
				}
			}
		}
		return CurrentCorrelativeEntities;
	}

	public bool ContainTag(EBehaviorTreeTag tag)
	{
		return BlackBoard.ContainTag(tag);
	}

	public Blackboard GetBlackBoard()
	{
		return BlackBoard;
	}

	public void AddDynamicFlowNpc(int npcPbDataId)
	{
		FlowInfo.AddDynamicFlowNpc(npcPbDataId);
	}

	public void PrepareRollback(Nullable reason = null, int? failNodeId = null)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		SetRollbackWaiting(value: true);
		InnerFailNodeId = failNodeId.GetValueOrDefault();
		foreach (int currentExecuteAction in BlackBoard.GetCurrentExecuteActions())
		{
			LevelGeneralController.Instance.StopActionsExecute(currentExecuteAction);
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		ETeamLivingState groupLivingState = SceneTeamModel.Instance.GetGroupLivingState(playerId, ETeamGroupType.Battle);
		if ((int)reason.GetValueOrDefault() == 6 && groupLivingState == ETeamLivingState.Dead)
		{
			EventSystem.Instance.Add<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(EEventName.OnTeamLivingStateChange, OnTeamLivingStateChange);
		}
		else
		{
			TryRollback(reason);
		}
	}

	public void StopCurrentActions()
	{
		foreach (int currentExecuteAction in BlackBoard.GetCurrentExecuteActions())
		{
			LevelGeneralController.Instance.StopActionsExecute(currentExecuteAction);
		}
	}

	public void ExecuteTreeGuaranteeActions(ETreeRemoveReason removeReason = ETreeRemoveReason.TreeDestroy)
	{
		List<GuaranteeActionInfo> guaranteeActions = BlackBoard.GetGuaranteeActions(reverse: true);
		if (guaranteeActions.Count != 0)
		{
			GuaranteeContext context = ((removeReason == ETreeRemoveReason.TreeRollback) ? GuaranteeContext.Create(null, EGuaranteeReason.TreeRollback) : GuaranteeContext.Create(null, EGuaranteeReason.TreeDestroy));
			GuaranteeController.Instance.ExecuteActions(guaranteeActions, context);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("treeIncId", BlackBoard.TreeConfigId);
			buffer[1] = ("保底行为列表", guaranteeActions);
			instance.Info((ELogModule)122, (ELogAuthor)40, "树保底行为已全部完成", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void OnTeamLivingStateChange(bool isMyTeam, ETeamGroupType groupType, ETeamLivingState state, ETeamLivingState oldState)
	{
		if (isMyTeam && groupType == ETeamGroupType.Battle && state == ETeamLivingState.Alive)
		{
			EventSystem.Instance.Remove<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(EEventName.OnTeamLivingStateChange, OnTeamLivingStateChange);
			TryRollback((FailReason)6);
		}
	}

	private void OnGeneralLogicTreeRollbackWaitingUpdate()
	{
		TryRollback();
	}

	private void TryRollback(Nullable reason = null)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (BlackBoard.ContainTag(EBehaviorTreeTag.RollbackWaiting))
		{
			GeneralLogicTreeController.Instance.RequestRollback(TreeIncId, reason);
		}
	}

	public void SetRollbackWaiting(bool value)
	{
		if (value && !BlackBoard.ContainTag(EBehaviorTreeTag.RollbackWaiting))
		{
			BlackBoard.AddTag(EBehaviorTreeTag.RollbackWaiting);
		}
		else if (!value && BlackBoard.ContainTag(EBehaviorTreeTag.RollbackWaiting))
		{
			BlackBoard.RemoveTag(EBehaviorTreeTag.RollbackWaiting);
		}
	}

	public bool IsTracking()
	{
		return BlackBoard.IsTracking;
	}

	public void SetTrack(bool value, ESetTrackReason reason = ESetTrackReason.None)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		if (value && BlackBoard.IsSuspend())
		{
			return;
		}
		if (BlackBoard.NoExpression)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("btType", BtType);
			buffer[1] = ("treeConfigId", TreeConfigId);
			buffer[2] = ("treeIncId", TreeIncId);
			instance.Error((ELogModule)157, (ELogAuthor)19, "没有表现的行为树设置了追踪", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (BlackBoard.IsSleeping)
		{
			BtPendingUpdateSetTrack data = new BtPendingUpdateSetTrack
			{
				Value = value
			};
			AddToPendingProcessList(data);
		}
		else if (BlackBoard.IsTracking != value)
		{
			BlackBoard.IsTracking = value;
			BindingExpressionComponentHolder? bindingExpressionHolder = BindingExpressionHolder;
			if ((bindingExpressionHolder != null && bindingExpressionHolder.IsValid()) || !value)
			{
				BindingExpressionHolder?.EnableTrack(value, reason);
			}
			BindingExpressionComponentHolder? bindingExpressionHolder2 = BindingExpressionHolder;
			if (bindingExpressionHolder2 == null || !bindingExpressionHolder2.IsValid() || !value)
			{
				Expression.UpdateLevelPlayConditionalMarks();
				Expression.EnableTrack(value, reason);
			}
			EventSystem.Instance.Emit<BtType, long?>(EEventName.OnLogicTreeTrackUpdate, BtType, TreeIncId);
		}
	}

	public void SetMapMarkResident(bool bResident)
	{
		BlackBoard.SetMapMarkResident(bResident);
	}

	public bool GetMapMarkResident()
	{
		return BlackBoard.GetMapMarkResident();
	}

	public void SetUseInnerTrackIconId(bool bUseInner)
	{
		BlackBoard.SetUseInnerTrackIconId(bUseInner);
	}

	public void StartTextExpress(ETreeTextExpressReason reason = ETreeTextExpressReason.None)
	{
		Expression?.StartTextExpress(reason);
	}

	public void EndTextExpress(ETreeTextExpressReason reason = ETreeTextExpressReason.None)
	{
		Expression?.EndTextExpress(reason);
	}

	public SilentAreaShowInfo? GetSilentAreaShowInfo()
	{
		return BlackBoard.GetSilentAreaShowInfo();
	}

	public ModifyTrackAreaConfig? GetModifyTrackAreaConfig()
	{
		return BlackBoard.GetModifyTrackAreaConfig();
	}

	public int GetTrackIconId()
	{
		return BlackBoard.TaskMarkTableId;
	}

	public bool CheckCanShow()
	{
		return Expression?.CheckCanShow() ?? false;
	}

	public bool CanShowTrackExpression()
	{
		return Expression?.CheckCanShowTrackExpression() ?? false;
	}

	public Vector? GetNodeTrackPosition(int nodeId)
	{
		BindingExpressionComponentHolder? bindingExpressionHolder = BindingExpressionHolder;
		if (bindingExpressionHolder != null && bindingExpressionHolder.IsValid())
		{
			return BindingExpressionHolder.GetNodeTrackPosition();
		}
		return Expression?.GetNodeTrackPosition(nodeId);
	}

	public int GetClosestMapMarkId()
	{
		return Expression?.GetClosestMapMarkId() ?? 0;
	}

	public int? GetTrackAreaInfo(int nodeId)
	{
		return Expression?.GetTrackAreaInfo(nodeId);
	}

	public double GetTrackDistance(int nodeId)
	{
		BindingExpressionComponentHolder? bindingExpressionHolder = BindingExpressionHolder;
		if (bindingExpressionHolder != null && bindingExpressionHolder.IsValid())
		{
			return BindingExpressionHolder.GetTrackDistance();
		}
		return Expression?.GetTrackDistance(nodeId) ?? 0.0;
	}

	public int? GetDefaultMark(int nodeId)
	{
		BindingExpressionComponentHolder? bindingExpressionHolder = BindingExpressionHolder;
		if (bindingExpressionHolder != null && bindingExpressionHolder.IsValid())
		{
			return BindingExpressionHolder.GetDefaultMark();
		}
		return Expression?.GetDefaultMark(nodeId);
	}

	public bool IsInTrackRange()
	{
		return BlackBoard.ContainTag(EBehaviorTreeTag.InTrackRange);
	}

	public bool IsRangeTrack(int nodeId)
	{
		return GetRangeMarkSize(nodeId) != 0.0;
	}

	public double GetRangeMarkSize(int nodeId)
	{
		BindingExpressionComponentHolder? bindingExpressionHolder = BindingExpressionHolder;
		if (bindingExpressionHolder != null && bindingExpressionHolder.IsValid())
		{
			return BindingExpressionHolder.GetRangeMarkSize();
		}
		return Expression?.GetRangeMarkSize(nodeId) ?? 0.0;
	}

	public double GetRangeMarkShowDis(int nodeId)
	{
		BindingExpressionComponentHolder? bindingExpressionHolder = BindingExpressionHolder;
		if (bindingExpressionHolder != null && bindingExpressionHolder.IsValid())
		{
			return BindingExpressionHolder.GetRangeMarkShowDis();
		}
		return (Expression?.GetRangeMarkShowDis(nodeId)).GetValueOrDefault();
	}

	public double GetGuideLineHideDistance(int nodeId)
	{
		if (!IsInTrackRange())
		{
			return 0.0;
		}
		return GetRangeMarkSize(nodeId);
	}

	public EActiveNodeShortcutShow GetCurrentNodeShortcutShow()
	{
		if (BlackBoard.ContainTag(EBehaviorTreeTag.CanCommunicateAgain))
		{
			return EActiveNodeShortcutShow.Communicate;
		}
		if (BlackBoard.ContainTag(EBehaviorTreeTag.CanChallengeAgain))
		{
			return EActiveNodeShortcutShow.ChallengeAgain;
		}
		if (CheckCanGiveUp())
		{
			return EActiveNodeShortcutShow.GiveUp;
		}
		ITrackCustomBoard currentNodeCustomTrackBoard = GetCurrentNodeCustomTrackBoard();
		if (((currentNodeCustomTrackBoard != null) ? currentNodeCustomTrackBoard.TrackPhoneMessageBoard : null) != null)
		{
			return EActiveNodeShortcutShow.PhoneMessage;
		}
		if (FastReturnUtil.Resolve(this) != null)
		{
			return EActiveNodeShortcutShow.FastReturn;
		}
		if (((currentNodeCustomTrackBoard != null) ? currentNodeCustomTrackBoard.TrackQuestBranchBoard : null) != null)
		{
			return EActiveNodeShortcutShow.QuestMultiLineView;
		}
		if (((currentNodeCustomTrackBoard != null) ? currentNodeCustomTrackBoard.SheriffAnomalyProgressBoard : null) != null)
		{
			return EActiveNodeShortcutShow.SheriffAnomalyProgress;
		}
		if (((currentNodeCustomTrackBoard != null) ? currentNodeCustomTrackBoard.SheriffReasoningBoard : null) != null)
		{
			return EActiveNodeShortcutShow.SheriffReasoningBoard;
		}
		if (SheriffModel.Instance.IsShortcutShowMainBoard(this))
		{
			return EActiveNodeShortcutShow.SheriffMainBoard;
		}
		if (((currentNodeCustomTrackBoard != null) ? currentNodeCustomTrackBoard.SheriffClueDetailBoard : null) != null)
		{
			return EActiveNodeShortcutShow.SheriffClueDetail;
		}
		return EActiveNodeShortcutShow.None;
	}

	public string GetGiveUpText()
	{
		QuestFailedBehaviorNode processingCanGiveupFailedNode = GetProcessingCanGiveupFailedNode();
		if (processingCanGiveupFailedNode == null || string.IsNullOrEmpty(processingCanGiveupFailedNode.GiveUpText))
		{
			return "";
		}
		return PublicUtil.Instance.GetConfigTextByKey(processingCanGiveupFailedNode.GiveUpText);
	}

	public string GetGiveUpConfirmText()
	{
		QuestFailedBehaviorNode processingCanGiveupFailedNode = GetProcessingCanGiveupFailedNode();
		if (processingCanGiveupFailedNode == null || string.IsNullOrEmpty(processingCanGiveupFailedNode.GiveUpConfirmText))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("TreeConfigId", TreeConfigId);
			buffer[1] = ("TreeIncId", TreeIncId);
			buffer[2] = ("NodeId", processingCanGiveupFailedNode?.NodeId);
			buffer[3] = ("ConfirmTextKey", processingCanGiveupFailedNode?.GiveUpConfirmText);
			instance.Info((ELogModule)157, (ELogAuthor)96, "[GiveUpConfirm] 当前失败节点未配置确认文本，使用默认正文", (ReadOnlySpan<(string, object)>)buffer);
			return "";
		}
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(processingCanGiveupFailedNode.GiveUpConfirmText);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
		buffer2[0] = ("TreeConfigId", TreeConfigId);
		buffer2[1] = ("TreeIncId", TreeIncId);
		buffer2[2] = ("NodeId", processingCanGiveupFailedNode.NodeId);
		buffer2[3] = ("ConfirmTextKey", processingCanGiveupFailedNode.GiveUpConfirmText);
		buffer2[4] = ("ResolvedText", configTextByKey);
		buffer2[5] = ("UseDbConfig", true);
		instance2.Info((ELogModule)157, (ELogAuthor)96, "[GiveUpConfirm] 读取当前失败节点的确认文本", (ReadOnlySpan<(string, object)>)buffer2);
		return configTextByKey;
	}

	public void CreateMapMarks()
	{
		Expression?.CreateMapMarks();
	}

	public ITrackCustomBoard? GetCurrentNodeCustomTrackBoard()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		List<BehaviorNodeBase> currentActiveChildQuestNodes = GetCurrentActiveChildQuestNodes();
		if (currentActiveChildQuestNodes == null || currentActiveChildQuestNodes.Count == 0)
		{
			return null;
		}
		ITrackCustomBoard val = null;
		ECustomTrackBoardPriority eCustomTrackBoardPriority = ECustomTrackBoardPriority.Undefined;
		foreach (BehaviorNodeBase item in currentActiveChildQuestNodes)
		{
			if ((int)item.NodeType == 11 && item is ChildQuestNodeBase { TrackCustomBoard: not null } childQuestNodeBase)
			{
				ECustomTrackBoardPriority nodeCustomTrackBoardPriority = GetNodeCustomTrackBoardPriority(item);
				val = (ITrackCustomBoard)((nodeCustomTrackBoardPriority > eCustomTrackBoardPriority) ? ((object)childQuestNodeBase.TrackCustomBoard) : ((object)val));
				eCustomTrackBoardPriority = ((nodeCustomTrackBoardPriority > eCustomTrackBoardPriority) ? nodeCustomTrackBoardPriority : eCustomTrackBoardPriority);
			}
		}
		return val;
	}

	public ECustomTrackBoardPriority GetNodeCustomTrackBoardPriority(BehaviorNodeBase node)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)node.NodeType != 11)
		{
			return ECustomTrackBoardPriority.Undefined;
		}
		if (!(node is ChildQuestNodeBase { TrackCustomBoard: var trackCustomBoard } childQuestNodeBase))
		{
			return ECustomTrackBoardPriority.Undefined;
		}
		if (((trackCustomBoard != null) ? trackCustomBoard.TrackReturnDungeon : null) != null)
		{
			return ECustomTrackBoardPriority.FastReturnDungeon;
		}
		ITrackCustomBoard? trackCustomBoard2 = childQuestNodeBase.TrackCustomBoard;
		if (((trackCustomBoard2 != null) ? trackCustomBoard2.TrackPhoneMessageBoard : null) != null)
		{
			return ECustomTrackBoardPriority.PhoneMessage;
		}
		ITrackCustomBoard? trackCustomBoard3 = childQuestNodeBase.TrackCustomBoard;
		if (((trackCustomBoard3 != null) ? trackCustomBoard3.SheriffAnomalyProgressBoard : null) != null)
		{
			return ECustomTrackBoardPriority.SheriffAnomalyProgress;
		}
		ITrackCustomBoard? trackCustomBoard4 = childQuestNodeBase.TrackCustomBoard;
		if (((trackCustomBoard4 != null) ? trackCustomBoard4.SheriffReasoningBoard : null) != null)
		{
			return ECustomTrackBoardPriority.SheriffReasoning;
		}
		ITrackCustomBoard? trackCustomBoard5 = childQuestNodeBase.TrackCustomBoard;
		if (((trackCustomBoard5 != null) ? trackCustomBoard5.SheriffClueDetailBoard : null) != null)
		{
			return ECustomTrackBoardPriority.SheriffClueDetail;
		}
		return ECustomTrackBoardPriority.Default;
	}

	public void DoAction(GameCtxPb context, int nodeId, int playerId, int sessionId, int startIndex, int endIndex, bool needFinishReq)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Invalid comparison between Unknown and I4
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Invalid comparison between Unknown and I4
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected I4, but got Unknown
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Invalid comparison between Unknown and I4
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Invalid comparison between Unknown and I4
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Invalid comparison between Unknown and I4
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Invalid comparison between Unknown and I4
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Invalid comparison between Unknown and I4
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Invalid comparison between Unknown and I4
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Invalid comparison between Unknown and I4
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Invalid comparison between Unknown and I4
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Invalid comparison between Unknown and I4
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Invalid comparison between Unknown and I4
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Invalid comparison between Unknown and I4
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Invalid comparison between Unknown and I4
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Invalid comparison between Unknown and I4
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Invalid comparison between Unknown and I4
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Invalid comparison between Unknown and I4
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Invalid comparison between Unknown and I4
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Invalid comparison between Unknown and I4
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Invalid comparison between Unknown and I4
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Invalid comparison between Unknown and I4
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Invalid comparison between Unknown and I4
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Invalid comparison between Unknown and I4
		if (BlackBoard.IsSleeping)
		{
			BtPendingDoAction data = new BtPendingDoAction
			{
				Context = context,
				NodeId = nodeId,
				PlayerId = playerId,
				SessionId = sessionId,
				StartIndex = startIndex,
				EndIndex = endIndex,
				NeedFinishReq = needFinishReq
			};
			AddToPendingProcessList(data);
			return;
		}
		IBtNode nodeConfig = BlackBoard.GetNodeConfig(nodeId);
		if (nodeConfig == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("context", context);
			buffer[1] = ("treeConfigId", TreeConfigId);
			buffer[2] = ("nodeId", nodeId);
			instance.Error((ELogModule)157, (ELogAuthor)19, "服务器推送执行行为时，没有找到节点配置", (ReadOnlySpan<(string, object)>)buffer);
			LevelGeneralController.Instance.ReplyServerActionUnavailable(context.CtxType, playerId, sessionId, startIndex, endIndex, needFinishReq, $"行为树节点配置不存在 TreeConfigId：{TreeConfigId}，NodeId：{nodeId}");
			return;
		}
		List<ActionInfo> list = null;
		GameCtxType ctxType = context.CtxType;
		if ((int)ctxType <= 76)
		{
			switch (ctxType - 16)
			{
			default:
			{
				if ((int)ctxType != 76 || ((int)nodeConfig.Type != 10 && (int)nodeConfig.Type != 8 && (int)nodeConfig.Type != 7 && (int)nodeConfig.Type != 6))
				{
					break;
				}
				ILogicBtNode val3 = (ILogicBtNode)(object)((nodeConfig is ILogicBtNode) ? nodeConfig : null);
				if (val3 != null)
				{
					int conditionIndex = context.CompositionConditionEnterAction.ConditionIndex;
					ISaveConfig saveConfig = val3.SaveConfig;
					object obj;
					if (saveConfig == null)
					{
						obj = null;
					}
					else
					{
						List<IInitConditionActions> initConditionActions = saveConfig.InitConditionActions;
						obj = ((initConditionActions != null) ? ListExtensions.GetValueOrDefault<IInitConditionActions>((IReadOnlyList<IInitConditionActions>)initConditionActions, conditionIndex) : null);
					}
					list = ((obj != null) ? ((IInitConditionActions)obj).Action : null);
				}
				break;
			}
			case 2:
				if ((int)nodeConfig.Type == 1)
				{
					IQuestSucceedBtNode val2 = (IQuestSucceedBtNode)(object)((nodeConfig is IQuestSucceedBtNode) ? nodeConfig : null);
					if (val2 != null)
					{
						list = val2.FinishActions;
					}
				}
				break;
			case 9:
				if ((int)nodeConfig.Type == 12)
				{
					IActionBtNode val6 = (IActionBtNode)(object)((nodeConfig is IActionBtNode) ? nodeConfig : null);
					if (val6 != null)
					{
						list = val6.Actions;
					}
				}
				break;
			case 4:
				if ((int)nodeConfig.Type == 10 || (int)nodeConfig.Type == 8 || (int)nodeConfig.Type == 7 || (int)nodeConfig.Type == 6)
				{
					ILogicBtNode val5 = (ILogicBtNode)(object)((nodeConfig is ILogicBtNode) ? nodeConfig : null);
					if (val5 != null)
					{
						ISaveConfig saveConfig2 = val5.SaveConfig;
						list = ((saveConfig2 != null) ? saveConfig2.EnterActions : null);
					}
				}
				break;
			case 3:
				if ((int)nodeConfig.Type == 2)
				{
					IQuestFailedBtNode val7 = (IQuestFailedBtNode)(object)((nodeConfig is IQuestFailedBtNode) ? nodeConfig : null);
					if (val7 != null)
					{
						list = val7.FinishActions;
					}
				}
				break;
			case 0:
				if ((int)nodeConfig.Type == 11)
				{
					IChildQuestBtNode val4 = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
					if (val4 != null)
					{
						list = val4.EnterActions;
					}
				}
				break;
			case 1:
				if ((int)nodeConfig.Type == 11)
				{
					IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
					if (val != null)
					{
						list = val.FinishActions;
					}
				}
				break;
			case 5:
			case 6:
			case 7:
			case 8:
				break;
			}
		}
		else if ((int)ctxType != 81)
		{
			if ((int)ctxType == 89 && (int)nodeConfig.Type == 11)
			{
				IChildQuestBtNode val8 = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
				if (val8 != null && (int)val8.Condition.Type == 49)
				{
					IQuestCondition condition = val8.Condition;
					IFinishRollBlock val9 = (IFinishRollBlock)(object)((condition is IFinishRollBlock) ? condition : null);
					if (val9 != null)
					{
						RollBlockGamePlayActionCtxPb rollBlockGamePlayActionCtxPb = context.RollBlockGamePlayActionCtxPb;
						if (rollBlockGamePlayActionCtxPb != null && (int)rollBlockGamePlayActionCtxPb.Type == 2)
						{
							list = val9.EnterActions;
						}
						else
						{
							RollBlockGamePlayActionCtxPb rollBlockGamePlayActionCtxPb2 = context.RollBlockGamePlayActionCtxPb;
							if (rollBlockGamePlayActionCtxPb2 != null && (int)rollBlockGamePlayActionCtxPb2.Type == 0)
							{
								list = val9.ExitActions;
							}
							else
							{
								RollBlockGamePlayActionCtxPb rollBlockGamePlayActionCtxPb3 = context.RollBlockGamePlayActionCtxPb;
								if (rollBlockGamePlayActionCtxPb3 != null && (int)rollBlockGamePlayActionCtxPb3.Type == 1)
								{
									list = val9.CompleteActions;
								}
							}
						}
					}
				}
			}
		}
		else if ((int)nodeConfig.Type == 11)
		{
			IChildQuestBtNode val10 = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
			if (val10 != null)
			{
				List<IStuckCheckCondition> stuckCheck = val10.StuckCheck;
				StuckCheckCtxPb stuckCheckCtxPb = context.StuckCheckCtxPb;
				int num = ((stuckCheckCtxPb != null) ? stuckCheckCtxPb.Index : (-1));
				if (stuckCheck != null && num >= 0 && num < stuckCheck.Count)
				{
					IStuckCheckCondition val11 = stuckCheck[num];
					list = ((val11 != null) ? val11.Actions : null);
				}
			}
		}
		if (list == null || list.Count == 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("contextType", context.CtxType);
			buffer2[1] = ("treeConfigId", TreeConfigId);
			buffer2[2] = ("nodeId", nodeId);
			instance2.Error((ELogModule)157, (ELogAuthor)19, "服务器推送执行行为时，没有找到行为配置", (ReadOnlySpan<(string, object)>)buffer2);
			LevelGeneralController.Instance.ReplyServerActionUnavailable(context.CtxType, playerId, sessionId, startIndex, endIndex, needFinishReq, $"行为树节点行为配置不存在 TreeConfigId：{TreeConfigId}，NodeId：{nodeId}");
		}
		else
		{
			BlackBoard.AddCurrentExecuteActions(sessionId);
			LevelGeneralController.Instance.ExecuteActionsByServerNotify(list, GeneralLogicTreeContext.Create(BtType, TreeIncId, TreeConfigId, nodeId, context.CtxType), playerId, sessionId, startIndex, endIndex, needFinishReq, (ELevelEventState _) =>
			{
				BlackBoard.RemoveCurrentExecuteActions(sessionId);
			});
		}
	}

	public void UpdateTimer(TimerInfoPb timerInfo)
	{
		if (BlackBoard.IsSleeping)
		{
			BtPendingUpdateUpdateTimer data = new BtPendingUpdateUpdateTimer
			{
				TimerInfo = timerInfo
			};
			AddToPendingProcessList(data);
		}
		else
		{
			TimerCenter.UpdateTimerInfo(timerInfo);
			EventSystem.Instance.Emit(EEventName.OnGeneralLogicTreeTimerUpdate, TreeIncId);
		}
	}

	public double GetChallengeRemainTime(Nullable timerType = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		ETimerType valueOrDefault = timerType.GetValueOrDefault();
		if (!timerType.HasValue)
		{
			valueOrDefault = (ETimerType)0;
			timerType = valueOrDefault;
		}
		return TimerCenter.GetRemainTime(timerType);
	}

	public bool HasRunningTimers(List<string>? includes = null, List<string>? excludes = null)
	{
		return TimerCenter.HasRunningTimers(includes, excludes);
	}

	public void UpdateTreeVars(BtVarUpdateNotify notify)
	{
		if (BlackBoard.IsSleeping)
		{
			BtPendingUpdateTreeVars data = new BtPendingUpdateTreeVars
			{
				Notify = notify
			};
			AddToPendingProcessList(data);
		}
		else
		{
			BlackBoard.UpdateTreeVar(notify.VarName, notify.VarDefine);
			EventSystem.Instance.Emit(EEventName.GeneralLogicTreeViewForceRefresh, TreeIncId);
		}
	}

	public bool IsSuspend()
	{
		return BlackBoard.IsSuspend();
	}

	public EBehaviorTreeSuspendType GetSuspendType()
	{
		return Suspend.GetSuspendType();
	}

	public string? GetSuspendText()
	{
		return Suspend.GetSuspendText();
	}

	public IReadOnlyList<IOccupationInfo> GetOccupations()
	{
		return Suspend.GetOccupations();
	}

	public void UpdateOccupations(int suspendNodeId, int suspendType, IReadOnlyList<OccupationPbInfo> occupationInfo)
	{
		if (BlackBoard.IsSleeping)
		{
			BtPendingUpdateOccupations data = new BtPendingUpdateOccupations
			{
				SuspendNodeId = suspendNodeId,
				SuspendType = suspendType,
				OccupationInfo = occupationInfo
			};
			AddToPendingProcessList(data);
		}
		else
		{
			Suspend.UpdateOccupations(suspendNodeId, suspendType, occupationInfo);
			if (suspendType == 0)
			{
				ForceClosedRestrictionHolder?.OnCancelSuspend();
			}
			else
			{
				ForceClosedRestrictionHolder?.OnSuspend();
			}
		}
	}

	public bool HasRefOccupiedEntity()
	{
		return BlackBoard.HasRefOccupiedEntity();
	}

	public string? GetRefOccupiedEntityText()
	{
		return BlackBoard.GetRefOccupiedEntityText();
	}

	public IBtNode? GetNodeConfig(int nodeId)
	{
		return BlackBoard.GetNodeConfig(nodeId);
	}

	public void AddGuaranteeActionInfo(string instigatorName, int nodeId, GuaranteeActionInfo targetActionInfo, EActionFilterMode compareMode)
	{
		BlackBoard.AddGuaranteeActionInfo(instigatorName, nodeId, targetActionInfo, compareMode);
	}

	public GuaranteeActionInfo? PopGuaranteeActionInfo(string instigatorName, GuaranteeActionInfo targetActionInfo, EActionFilterMode compareMode = EActionFilterMode.SameAction)
	{
		return BlackBoard.PopGuaranteeActionInfo(instigatorName, targetActionInfo, compareMode);
	}

	public void ClearGuaranteeActions(int nodeId = 0)
	{
		BlackBoard.ClearGuaranteeActions(nodeId);
	}

	public int GetRollbackPoint()
	{
		return BlackBoard.RollbackPoint;
	}
}
