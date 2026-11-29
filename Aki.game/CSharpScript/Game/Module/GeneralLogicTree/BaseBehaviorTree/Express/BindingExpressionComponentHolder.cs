using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using UnrealEngine;

namespace CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree.Express;

public class BindingExpressionComponentHolder(Blackboard Blackboard)
{
	[Flags]
	public enum EUpdateTrackType
	{
		Text = 1,
		TrackMark = 2
	}

	private const int TICK_INTERVAL = 100;

	private readonly Dictionary<int, BehaviorTreeExpressionComponent> BindingExpressions = new Dictionary<int, BehaviorTreeExpressionComponent>();

	private readonly HashSet<int> WatchingList = new HashSet<int>();

	private readonly Dictionary<int, int> DefaultMapTrackMarkIds = new Dictionary<int, int>();

	private readonly Dictionary<int, List<ITrackData>> DefaultMapTrackData = new Dictionary<int, List<ITrackData>>();

	private readonly Dictionary<int, Vector> DefaultTrackPosCache = new Dictionary<int, Vector>();

	private readonly Dictionary<int, int> LevelPlayIdToQuestNodeId = new Dictionary<int, int>();

	public readonly Dictionary<int, Dictionary<int, List<ITrackData>>> BindingMapTrackDataCache = new Dictionary<int, Dictionary<int, List<ITrackData>>>();

	private bool IsTextExpressing;

	private bool IsTrackTextDirty;

	private bool IsTrackMarkDirty;

	private float TickTime;

	private Ticker? Ticker;

	private int CurFocusLevelPlayId;

	public void Init()
	{
		WatchingList.Clear();
		AddEvents();
		Ticker = TickSystem.Instance.Add((Action<float>)OnTick, "BindingExpressionComponentHolder", (ETickingGroup)0, false, 0, false);
	}

	public void Destroy()
	{
		BindingExpressions.Clear();
		WatchingList.Clear();
		BindingMapTrackDataCache.Clear();
		DefaultMapTrackMarkIds.Clear();
		DefaultMapTrackData.Clear();
		DefaultTrackPosCache.Clear();
		LevelPlayIdToQuestNodeId.Clear();
		RemoveEvents();
		if (Ticker != null)
		{
			TickSystem.Instance.Remove(Ticker.Id);
			Ticker = null;
		}
		Dictionary<int, HashSet<int>>? everBoundLevelPlayIds = LevelPlayModel.Instance.EverBoundLevelPlayIds;
		if (everBoundLevelPlayIds != null && everBoundLevelPlayIds.TryGetValue(Blackboard.TreeConfigId, out HashSet<int> value))
		{
			value.Clear();
		}
	}

	public void AddBindingExpression(int nodeId, int levelPlayConfigId)
	{
		LevelPlayIdToQuestNodeId[levelPlayConfigId] = nodeId;
		global::BaseBehaviorTree behaviorTreeByConfigId = GeneralLogicTreeModel.Instance.GetBehaviorTreeByConfigId((BtType)2, levelPlayConfigId);
		if (behaviorTreeByConfigId == null || behaviorTreeByConfigId.Expression?.IsValid != true)
		{
			return;
		}
		Dictionary<int, HashSet<int>> everBoundLevelPlayIds = LevelPlayModel.Instance.EverBoundLevelPlayIds;
		if (everBoundLevelPlayIds != null)
		{
			if (!everBoundLevelPlayIds.TryGetValue(Blackboard.TreeConfigId, out var value))
			{
				value = (everBoundLevelPlayIds[Blackboard.TreeConfigId] = new HashSet<int>());
			}
			value.Add(levelPlayConfigId);
		}
		behaviorTreeByConfigId.SetTrack(value: false);
		behaviorTreeByConfigId.Expression.BoundParentTreeId = Blackboard.TreeIncId;
		behaviorTreeByConfigId.Expression.BoundParentNodeId = nodeId;
		BindingExpressions[levelPlayConfigId] = behaviorTreeByConfigId.Expression;
		if (CurFocusLevelPlayId == levelPlayConfigId)
		{
			RefreshTrack();
		}
	}

	public void RemoveBindingExpression(int levelPlayConfigId)
	{
		if (BindingExpressions.TryGetValue(levelPlayConfigId, out BehaviorTreeExpressionComponent value))
		{
			value.BoundParentTreeId = null;
			value.BoundParentNodeId = null;
		}
		BindingExpressions.Remove(levelPlayConfigId);
		BindingMapTrackDataCache.Remove(levelPlayConfigId);
		if (CurFocusLevelPlayId == levelPlayConfigId)
		{
			RefreshTrack();
		}
	}

	public void AddWatchingLevelPlay(int levelPlayConfigId)
	{
		WatchingList.Add(levelPlayConfigId);
	}

	public void RemoveWatchingLevelPlay(int levelPlayConfigId)
	{
		WatchingList.Remove(levelPlayConfigId);
	}

	public void EnableTrack(bool value, ESetTrackReason reason = ESetTrackReason.None, EUpdateTrackType type = EUpdateTrackType.Text | EUpdateTrackType.TrackMark)
	{
		(GeneralLogicTreeModel.Instance.GetBehaviorTree(Blackboard.TreeIncId)?.Expression)?.ForceSetAllMapMarksVisible(!IsValid());
		if (!IsBinding())
		{
			return;
		}
		foreach (var (num2, behaviorTreeExpressionComponent2) in BindingExpressions)
		{
			behaviorTreeExpressionComponent2.EnableTrack(value && num2 == CurFocusLevelPlayId, reason, calledFromBoundTree: true);
		}
		if ((type & EUpdateTrackType.Text) != 0)
		{
			EnableTrackForText(value, reason);
		}
		if ((type & EUpdateTrackType.TrackMark) != 0)
		{
			EnableTrackForTrackMark(value, reason);
		}
	}

	public bool IsValid()
	{
		foreach (int key in BindingExpressions.Keys)
		{
			if (IsBindingValid(key))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsBinding()
	{
		foreach (BehaviorTreeExpressionComponent value in BindingExpressions.Values)
		{
			if (value != null && value.IsValid)
			{
				return true;
			}
		}
		return false;
	}

	public void OnBindingNodeTextUpdate()
	{
		IsTrackTextDirty = true;
	}

	public void OnBindingNodeTrackMarkUpdate()
	{
		IsTrackMarkDirty = true;
	}

	public BehaviorTreeViewShowData GetShowData(bool bTrackText)
	{
		return BuildBehaviorTreeViewShowData();
	}

	public int GetNodeIdByLevelPlayConfigId(int levelPlayConfigId)
	{
		return LevelPlayIdToQuestNodeId.GetValueOrDefault(levelPlayConfigId, 0);
	}

	public int GetCurFocusLevelPlayId()
	{
		return CurFocusLevelPlayId;
	}

	private bool IsBindingValid(int levelPlayConfigId)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (!BindingExpressions.TryGetValue(levelPlayConfigId, out BehaviorTreeExpressionComponent value) || !value.IsValid)
		{
			return false;
		}
		int valueOrDefault = LevelPlayIdToQuestNodeId.GetValueOrDefault(levelPlayConfigId, 0);
		BehaviorNodeBase? node = Blackboard.GetNode(valueOrDefault);
		object obj;
		if (node == null)
		{
			obj = null;
		}
		else
		{
			ITrackTarget? trackTarget = node.TrackTarget;
			obj = ((trackTarget != null) ? trackTarget.TrackType : null);
		}
		ITrackLevelPlay val = (ITrackLevelPlay)((obj is ITrackLevelPlay) ? obj : null);
		LevelPlayInfo? levelPlayInfo = LevelPlayModel.Instance.GetLevelPlayInfo(levelPlayConfigId);
		if ((levelPlayInfo == null || !levelPlayInfo.IsInTrackRange()) && (int)((val != null) ? val.TrackSwitchRule : ((Nullable)null)).GetValueOrDefault() == 0)
		{
			return false;
		}
		return true;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<long>(EEventName.OnCreateBehaviorTree, OnTreeCreate);
		EventSystem.Instance.Add<long, ETreeRemoveReason>(EEventName.OnGeneralLogicTreeRemove, OnTreeRemove);
		EventSystem.Instance.Add<int>(EEventName.OnEnterLevelPlayNotify, OnEnterLevelPlayRange);
		EventSystem.Instance.Add<int>(EEventName.OnLeaveLevelPlayNotify, OnLeaveLevelPlayRange);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove<long>(EEventName.OnCreateBehaviorTree, OnTreeCreate);
		EventSystem.Instance.Remove<long, ETreeRemoveReason>(EEventName.OnGeneralLogicTreeRemove, OnTreeRemove);
		EventSystem.Instance.Remove<int>(EEventName.OnEnterLevelPlayNotify, OnEnterLevelPlayRange);
		EventSystem.Instance.Remove<int>(EEventName.OnLeaveLevelPlayNotify, OnLeaveLevelPlayRange);
	}

	private void EnableTrackForText(bool enable, ESetTrackReason reason)
	{
		ETreeTextExpressReason p = ETreeTextExpressReason.None;
		if (reason == ESetTrackReason.QuestFinished)
		{
			p = ETreeTextExpressReason.QuestFinished;
		}
		bool flag = Blackboard.ContainTag(EBehaviorTreeTag.SkipMissionPanelAnim) || AutoRunModel.Instance.GetAutoRunMode() != EAutoRunMode.Disabled;
		if (enable)
		{
			BehaviorTreeViewShowData behaviorTreeViewShowData = BuildBehaviorTreeViewShowData();
			if (behaviorTreeViewShowData.MainStepInfo != null || (behaviorTreeViewShowData.SubStepInfos != null && behaviorTreeViewShowData.SubStepInfos.Count != 0))
			{
				if (IsTextExpressing)
				{
					EventSystem.Instance.Emit(EEventName.GeneralLogicTreeUpdateShowTrackText, behaviorTreeViewShowData, flag);
					return;
				}
				EventSystem.Instance.Emit(EEventName.GeneralLogicTreeStartShowTrackText, behaviorTreeViewShowData, p, flag);
				IsTextExpressing = true;
			}
		}
		else if (IsTextExpressing)
		{
			EventSystem.Instance.Emit(EEventName.GeneralLogicTreeEndShowTrackText, Blackboard.TreeIncId, p, flag);
			IsTextExpressing = false;
		}
	}

	private void EnableTrackForTrackMark(bool enable, ESetTrackReason reason)
	{
		if (!enable)
		{
			return;
		}
		foreach (ITrackData item in BuildTrackData())
		{
			TrackController.Instance.StartTrack(item);
		}
	}

	private BehaviorTreeViewShowData BuildBehaviorTreeViewShowData(bool bTrackText = true)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		BehaviorTreeViewShowData behaviorTreeViewShowData = Blackboard.CreateOriginalShowData(bTrackText);
		BtType btType = behaviorTreeViewShowData.BtType;
		long id = behaviorTreeViewShowData.Id;
		int treeConfigId = behaviorTreeViewShowData.TreeConfigId;
		long value = 0L;
		int trackIconConfigId = behaviorTreeViewShowData.TrackIconConfigId;
		string titleTextKey = behaviorTreeViewShowData.TitleTextKey;
		bool flag = behaviorTreeViewShowData.IsInChallenge;
		int num = behaviorTreeViewShowData.ShowPriority;
		BehaviorTreeStepTextInfo mainStepInfo = behaviorTreeViewShowData.MainStepInfo;
		List<BehaviorTreeStepTextInfo> subStepText = new List<BehaviorTreeStepTextInfo>();
		if (BindingExpressions.TryGetValue(CurFocusLevelPlayId, out BehaviorTreeExpressionComponent value2))
		{
			BehaviorTreeViewShowData behaviorTreeViewShowData2 = value2.CreateShowData();
			if (behaviorTreeViewShowData2.MainStepInfo != null || (behaviorTreeViewShowData2.SubStepInfos?.Count ?? 0) > 0)
			{
				btType = behaviorTreeViewShowData2.BtType;
				id = behaviorTreeViewShowData2.Id;
				treeConfigId = behaviorTreeViewShowData2.TreeConfigId;
				flag = behaviorTreeViewShowData2.IsInChallenge | flag;
				num = Math.Max(behaviorTreeViewShowData2.ShowPriority, num);
				mainStepInfo = behaviorTreeViewShowData2.MainStepInfo;
				subStepText = behaviorTreeViewShowData2.SubStepInfos ?? new List<BehaviorTreeStepTextInfo>();
			}
			value = behaviorTreeViewShowData.Id;
		}
		return BehaviorTreeViewShowData.Create(btType, id, treeConfigId, flag, trackIconConfigId, num, titleTextKey, mainStepInfo, subStepText, value);
	}

	private List<ITrackData> BuildTrackData()
	{
		string questMarkIconPathByQuestId = QuestUtil.Instance.GetQuestMarkIconPathByQuestId(Blackboard.TreeConfigId);
		List<ITrackData> list = new List<ITrackData>();
		foreach (int key in BindingExpressions.Keys)
		{
			if (!IsBindingValid(key) || key != CurFocusLevelPlayId || !BindingMapTrackDataCache.TryGetValue(key, out Dictionary<int, List<ITrackData>> value))
			{
				continue;
			}
			foreach (List<ITrackData> value2 in value.Values)
			{
				foreach (ITrackData item in value2)
				{
					if (item.MarkViewConfig is TrackMarkViewConfig_Common { IsCustomIcon: false } trackMarkViewConfig_Common)
					{
						trackMarkViewConfig_Common.IconPath = questMarkIconPathByQuestId;
					}
					list.Add(item);
				}
			}
		}
		return list;
	}

	private void RefreshTrack()
	{
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(Blackboard.TreeIncId);
		if (behaviorTree != null && Blackboard.IsTracking)
		{
			behaviorTree.SetTrack(value: false);
			behaviorTree.SetTrack(value: true);
		}
	}

	private void OnTreeCreate(long treeIncId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree != null && (int)behaviorTree.BtType == 2 && WatchingList.Contains(behaviorTree.TreeConfigId))
		{
			if (!WatchingList.Contains(CurFocusLevelPlayId))
			{
				CurFocusLevelPlayId = behaviorTree.TreeConfigId;
			}
			int valueOrDefault = LevelPlayIdToQuestNodeId.GetValueOrDefault(behaviorTree.TreeConfigId, 0);
			AddBindingExpression(valueOrDefault, behaviorTree.TreeConfigId);
		}
	}

	private void OnTreeRemove(long treeIncId, ETreeRemoveReason eTreeRemoveReason)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree != null && (int)behaviorTree.BtType == 2 && WatchingList.Contains(behaviorTree.TreeConfigId))
		{
			if (behaviorTree.GetBlackBoard().GetCurrentActiveChildQuestNode() == null)
			{
				bool p = Blackboard.ContainTag(EBehaviorTreeTag.SkipMissionPanelAnim) || AutoRunModel.Instance.GetAutoRunMode() != EAutoRunMode.Disabled;
				BehaviorTreeViewShowData p2 = BuildBehaviorTreeViewShowData();
				EventSystem.Instance.Emit(EEventName.GeneralLogicTreeUpdateShowTrackText, p2, p);
			}
			RemoveBindingExpression(behaviorTree.TreeConfigId);
		}
	}

	private void OnEnterLevelPlayRange(int levelPlayId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		global::BaseBehaviorTree behaviorTreeByConfigId = GeneralLogicTreeModel.Instance.GetBehaviorTreeByConfigId((BtType)2, levelPlayId);
		if (behaviorTreeByConfigId != null && (int)behaviorTreeByConfigId.BtType == 2 && WatchingList.Contains(behaviorTreeByConfigId.TreeConfigId))
		{
			if (!WatchingList.Contains(CurFocusLevelPlayId))
			{
				CurFocusLevelPlayId = behaviorTreeByConfigId.TreeConfigId;
			}
			int valueOrDefault = LevelPlayIdToQuestNodeId.GetValueOrDefault(behaviorTreeByConfigId.TreeConfigId, 0);
			AddBindingExpression(valueOrDefault, behaviorTreeByConfigId.TreeConfigId);
		}
	}

	private void OnLeaveLevelPlayRange(int levelPlayId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		global::BaseBehaviorTree behaviorTreeByConfigId = GeneralLogicTreeModel.Instance.GetBehaviorTreeByConfigId((BtType)2, levelPlayId);
		if (behaviorTreeByConfigId != null && (int)behaviorTreeByConfigId.BtType == 2 && WatchingList.Contains(behaviorTreeByConfigId.TreeConfigId))
		{
			RemoveBindingExpression(behaviorTreeByConfigId.TreeConfigId);
		}
	}

	private void OnTick(float deltaTime)
	{
		TickFocusExpression(deltaTime);
		TickTrackUpdate(deltaTime);
	}

	private void TickTrackUpdate(float deltaTime)
	{
		if (!IsValid())
		{
			return;
		}
		TickTime += deltaTime;
		if (!(TickTime < 100f))
		{
			TickTime = 0f;
			EUpdateTrackType eUpdateTrackType = (EUpdateTrackType)0;
			eUpdateTrackType = (EUpdateTrackType)((int)eUpdateTrackType | (IsTrackTextDirty ? 1 : 0));
			eUpdateTrackType = (EUpdateTrackType)((int)eUpdateTrackType | (IsTrackMarkDirty ? 2 : 0));
			if (eUpdateTrackType != 0 && Blackboard.IsTracking)
			{
				IsTrackTextDirty = false;
				IsTrackMarkDirty = false;
				EnableTrack(value: true, ESetTrackReason.None, eUpdateTrackType);
			}
		}
	}

	private void TickFocusExpression(float deltaTime)
	{
		int curFocusLevelPlayId = CurFocusLevelPlayId;
		int trackBoundLevelPlayId = LevelPlayModel.Instance.GetTrackBoundLevelPlayId();
		if (curFocusLevelPlayId != trackBoundLevelPlayId)
		{
			CurFocusLevelPlayId = trackBoundLevelPlayId;
			if (CurFocusLevelPlayId == 0 || curFocusLevelPlayId == 0)
			{
				RefreshTrack();
			}
			else if (IsBindingValid(trackBoundLevelPlayId) && Blackboard.IsTracking)
			{
				EnableTrack(value: true);
			}
		}
	}

	public double GetTrackDistance()
	{
		BehaviorNodeBase curTrackNode = GetCurTrackNode();
		if (BindingExpressions.TryGetValue(CurFocusLevelPlayId, out BehaviorTreeExpressionComponent value))
		{
			return value.GetTrackDistance(curTrackNode?.NodeId ?? 0);
		}
		return 0.0;
	}

	public int GetDefaultMark()
	{
		BehaviorNodeBase curTrackNode = GetCurTrackNode();
		if (BindingExpressions.TryGetValue(CurFocusLevelPlayId, out BehaviorTreeExpressionComponent value))
		{
			return value.GetDefaultMark(curTrackNode?.NodeId ?? 0).GetValueOrDefault();
		}
		return 0;
	}

	public double GetRangeMarkSize()
	{
		BehaviorNodeBase curTrackNode = GetCurTrackNode();
		if (BindingExpressions.TryGetValue(CurFocusLevelPlayId, out BehaviorTreeExpressionComponent value))
		{
			return value.GetRangeMarkSize(curTrackNode?.NodeId ?? 0);
		}
		return 0.0;
	}

	public double GetRangeMarkShowDis()
	{
		BehaviorNodeBase curTrackNode = GetCurTrackNode();
		if (BindingExpressions.TryGetValue(CurFocusLevelPlayId, out BehaviorTreeExpressionComponent value))
		{
			return value.GetRangeMarkShowDis(curTrackNode?.NodeId ?? 0).GetValueOrDefault();
		}
		return 0.0;
	}

	public Vector? GetNodeTrackPosition()
	{
		BehaviorNodeBase curTrackNode = GetCurTrackNode();
		if (BindingExpressions.TryGetValue(CurFocusLevelPlayId, out BehaviorTreeExpressionComponent value))
		{
			return value.GetNodeTrackPosition(curTrackNode?.NodeId ?? 0);
		}
		return null;
	}

	private BehaviorNodeBase? GetCurTrackNode()
	{
		BehaviorTreeViewShowData behaviorTreeViewShowData = BuildBehaviorTreeViewShowData();
		int titleTrackNodeId = GeneralLogicTreeController.Instance.GetTitleTrackNodeId(behaviorTreeViewShowData.MainStepInfo?.QuestScheduleType);
		if (BindingExpressions.TryGetValue(CurFocusLevelPlayId, out BehaviorTreeExpressionComponent value))
		{
			if (titleTrackNodeId != 0)
			{
				return value.GetBlackBoard().GetNode(titleTrackNodeId);
			}
			return value.GetBlackBoard().GetCurrentActiveChildQuestNode();
		}
		return null;
	}
}
