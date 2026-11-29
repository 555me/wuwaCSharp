using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

public class Blackboard : BehaviorTreeTagContainer
{
	private int OriginalDungeonId;

	private int TaskMarkTableIdInner;

	public readonly EMarkType MarkType = EMarkType.Quest;

	public ETrackSource TrackSource;

	public bool MapMarkResident;

	public bool UseInnerTrackIconId;

	public string OnlineType = "";

	private int ShowPriority;

	protected int CurrentDungeonId;

	protected int ChangeCurrentDungeonIdNodeId;

	public bool IsTracking;

	public bool IsSleeping;

	public BtType BtType;

	public long TreeIncId;

	public int TreeConfigId;

	public long? BoundParentTreeId;

	public int? BoundParentNodeId;

	private readonly LinkedList<(int NodeId, GuaranteeActionInfo ActionInfo)> GuaranteeActions = new LinkedList<(int, GuaranteeActionInfo)>();

	private readonly Dictionary<int, List<LinkedListNode<(int NodeId, GuaranteeActionInfo ActionInfo)>>> GuaranteeActionsGroupByNodeId = new Dictionary<int, List<LinkedListNode<(int, GuaranteeActionInfo)>>>();

	private readonly HashSet<int> CurrentExecuteActionsId = new HashSet<int>();

	private readonly Dictionary<int, BehaviorNodeBase> Nodes = new Dictionary<int, BehaviorNodeBase>();

	private readonly Dictionary<int, Dictionary<int, BehaviorNodeBase>> NodesGroupByStatus = new Dictionary<int, Dictionary<int, BehaviorNodeBase>>();

	private readonly Dictionary<string, VarDefinePb> TreeVars = new Dictionary<string, VarDefinePb>();

	private readonly Dictionary<string, HashSet<TTreeVarUpdateDelegate>> TreeVarsUpdateDelegate = new Dictionary<string, HashSet<TTreeVarUpdateDelegate>>();

	private readonly Dictionary<string, List<int>> RefOccupationIds = new Dictionary<string, List<int>>();

	public readonly TreeTrackTextExpressionInfo UiTrackTextInfo = new TreeTrackTextExpressionInfo();

	public readonly List<SilentAreaShowInfo> SilentAreaShowInfo = new List<SilentAreaShowInfo>();

	public readonly List<ModifyTrackAreaConfig> ModifyTrackAreaConfig = new List<ModifyTrackAreaConfig>();

	public int RollbackPoint;

	public bool NoExpression;

	public ETrackViewMode TrackViewModel;

	public int TaskMarkTableId
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Invalid comparison between Unknown and I4
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Invalid comparison between Unknown and I4
			if (IsTrackBoundToParent)
			{
				BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(BoundParentTreeId);
				if (behaviorTree != null)
				{
					return behaviorTree.GetBlackBoard().TaskMarkTableId;
				}
			}
			if (UseInnerTrackIconId)
			{
				return TaskMarkTableIdInner;
			}
			if ((int)BtType == 1 || (int)BtType == 5)
			{
				return TaskMarkTableIdInner;
			}
			if (!IsChallengeUi())
			{
				return TaskMarkTableIdInner;
			}
			return 9;
		}
	}

	public bool IsTrackBoundToParent => BoundParentTreeId.HasValue;

	public ITrackLevelPlay? BoundTrackLevelPlayConfig
	{
		get
		{
			if (!IsTrackBoundToParent)
			{
				return null;
			}
			BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(BoundParentTreeId);
			if (behaviorTree == null)
			{
				return null;
			}
			BehaviorNodeBase node = behaviorTree.GetBlackBoard().GetNode(BoundParentNodeId);
			if (node == null)
			{
				return null;
			}
			ITrackTarget? trackTarget = node.TrackTarget;
			ITrackType obj = ((trackTarget != null) ? trackTarget.TrackType : null);
			return (ITrackLevelPlay?)(object)((obj is ITrackLevelPlay) ? obj : null);
		}
	}

	public bool IsBindingLevelPlayTrack => GeneralLogicTreeModel.Instance.GetBehaviorTree(TreeIncId)?.BindingExpressionHolder?.IsValid() == true;

	public int DungeonId
	{
		get
		{
			return CurrentDungeonId;
		}
		set
		{
			CurrentDungeonId = ((value != 0) ? value : OriginalDungeonId);
		}
	}

	public int ChangeDungeonIdNodeId
	{
		get
		{
			return ChangeCurrentDungeonIdNodeId;
		}
		set
		{
			ChangeCurrentDungeonIdNodeId = value;
		}
	}

	public bool IsOccupied
	{
		get
		{
			GeneralLogicTreeModel instance = GeneralLogicTreeModel.Instance;
			if (!instance.IsExpressionInOccupying())
			{
				return false;
			}
			return !instance.IsExpressionOccupyingByTree(TreeIncId);
		}
	}

	public void Init(BtType btType, long treeIncId, int treeConfigId, int dungeonId, int taskMarkTableId, string onlineType, int showPriority, bool bNoExpression)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected I4, but got Unknown
		BtType = btType;
		TreeIncId = treeIncId;
		TreeConfigId = treeConfigId;
		OriginalDungeonId = dungeonId;
		CurrentDungeonId = dungeonId;
		OnlineType = onlineType;
		ShowPriority = showPriority;
		NoExpression = bNoExpression;
		TaskMarkTableIdInner = taskMarkTableId;
		BtType btType2 = BtType;
		switch (btType2 - 1)
		{
		case 0:
		case 4:
			TrackSource = ETrackSource.Quest;
			break;
		case 1:
			TrackSource = ETrackSource.SceneGameplay;
			break;
		case 2:
			TrackSource = ETrackSource.Instance;
			break;
		case 3:
			break;
		}
	}

	public void Dispose()
	{
		ClearNodes();
		TreeVars.Clear();
		TreeVarsUpdateDelegate.Clear();
		RefOccupationIds.Clear();
		GuaranteeActions.Clear();
		GuaranteeActionsGroupByNodeId.Clear();
		CurrentExecuteActionsId.Clear();
	}

	public void AddNode(int nodeId, BehaviorNodeBase node)
	{
		Nodes[nodeId] = node;
	}

	public void AddNodeToStatusGroup(BehaviorNodeBase node, NodeStatus newStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ENodeGroup groupIdByStatus = GetGroupIdByStatus(newStatus);
		if (!NodesGroupByStatus.TryGetValue((int)groupIdByStatus, out Dictionary<int, BehaviorNodeBase> value))
		{
			value = (NodesGroupByStatus[(int)groupIdByStatus] = new Dictionary<int, BehaviorNodeBase>());
		}
		value[node.NodeId] = node;
	}

	public void AddTreeVarUpdateDelegate(string varName, TTreeVarUpdateDelegate @delegate)
	{
		if (!TreeVarsUpdateDelegate.TryGetValue(varName, out HashSet<TTreeVarUpdateDelegate> value))
		{
			value = (TreeVarsUpdateDelegate[varName] = new HashSet<TTreeVarUpdateDelegate>());
		}
		value.Add(@delegate);
	}

	public void RemoveTreeVarUpdateDelegate(string varName, TTreeVarUpdateDelegate @delegate)
	{
		if (TreeVarsUpdateDelegate.TryGetValue(varName, out HashSet<TTreeVarUpdateDelegate> value))
		{
			value.Remove(@delegate);
		}
	}

	public void UpdateTreeVar(string varName, VarDefinePb varDefine)
	{
		VarDefinePb valueOrDefault = TreeVars.GetValueOrDefault(varName);
		TreeVars[varName] = varDefine;
		if (!TreeVarsUpdateDelegate.TryGetValue(varName, out HashSet<TTreeVarUpdateDelegate> value))
		{
			return;
		}
		foreach (TTreeVarUpdateDelegate item in value)
		{
			item(valueOrDefault, varDefine);
		}
	}

	public VarDefinePb? GetTreeVar(string varName)
	{
		return TreeVars.GetValueOrDefault(varName);
	}

	public void UpdateNodeInStatusGroup(BehaviorNodeBase node, NodeStatus oldStatus, NodeStatus newStatus)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (oldStatus != newStatus)
		{
			ENodeGroup groupIdByStatus = GetGroupIdByStatus(oldStatus);
			if (NodesGroupByStatus.TryGetValue((int)groupIdByStatus, out Dictionary<int, BehaviorNodeBase> value))
			{
				value.Remove(node.NodeId);
			}
			AddNodeToStatusGroup(node, newStatus);
		}
	}

	public IReadOnlyDictionary<int, BehaviorNodeBase> GetAllNodes()
	{
		return Nodes;
	}

	public BehaviorNodeBase? GetNode(int? nodeId)
	{
		if (!nodeId.HasValue)
		{
			return null;
		}
		return Nodes.GetValueOrDefault(nodeId.Value);
	}

	public Dictionary<int, BehaviorNodeBase>? GetNodesByGroupId(ENodeGroup group)
	{
		return NodesGroupByStatus.GetValueOrDefault((int)group);
	}

	public BehaviorNodeBase? GetCurrentActiveChildQuestNode(bool bIgnoreNoTrackExpression = true)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		Dictionary<int, BehaviorNodeBase> nodesByGroupId = GetNodesByGroupId(ENodeGroup.IsProcessing);
		if (nodesByGroupId == null)
		{
			return null;
		}
		BehaviorNodeBase result = null;
		foreach (BehaviorNodeBase value in nodesByGroupId.Values)
		{
			if ((int)value.NodeType == 11 && !(value.ContainTag(EBehaviorTreeTag.HideTrackExpression) & bIgnoreNoTrackExpression))
			{
				result = value;
			}
		}
		return result;
	}

	public List<int>? GetActiveChildQuestNodesId()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		Dictionary<int, BehaviorNodeBase> nodesByGroupId = GetNodesByGroupId(ENodeGroup.IsProcessing);
		if (nodesByGroupId == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (BehaviorNodeBase value in nodesByGroupId.Values)
		{
			if ((int)value.NodeType == 11)
			{
				list.Add(value.NodeId);
			}
		}
		return list;
	}

	public List<BehaviorNodeBase>? GetActiveChildQuestNodes()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		Dictionary<int, BehaviorNodeBase> nodesByGroupId = GetNodesByGroupId(ENodeGroup.IsProcessing);
		if (nodesByGroupId == null)
		{
			return null;
		}
		List<BehaviorNodeBase> list = new List<BehaviorNodeBase>();
		foreach (BehaviorNodeBase value in nodesByGroupId.Values)
		{
			if ((int)value.NodeType == 11)
			{
				list.Add(value);
			}
		}
		return list;
	}

	private void ClearNodes()
	{
		foreach (BehaviorNodeBase value in Nodes.Values)
		{
			value.Destroy();
		}
		Nodes.Clear();
		NodesGroupByStatus.Clear();
	}

	public ENodeGroup GetGroupIdByStatus(NodeStatus status)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected I4, but got Unknown
		ENodeGroup result = ENodeGroup.NotActive;
		switch ((int)status)
		{
		case 2:
		case 3:
			result = ENodeGroup.IsProcessing;
			break;
		case 4:
			result = ENodeGroup.IsSuccess;
			break;
		case 5:
		case 7:
			result = ENodeGroup.IsFailure;
			break;
		case 6:
			result = ENodeGroup.Suspend;
			break;
		}
		return result;
	}

	public IBtNode? GetNodeConfig(int nodeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		IBtNode? nodeConfig = GeneralLogicTreeUtil.Instance.GetNodeConfig(BtType, TreeConfigId, nodeId);
		if (nodeConfig == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("行为树类型", GeneralLogicTreeDefine.btTypeLogString[BtType]);
			buffer[1] = ("行为树Id", TreeConfigId);
			buffer[2] = ("节点Id", nodeId);
			instance.Error((ELogModule)157, (ELogAuthor)19, "找不到节点配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		return nodeConfig;
	}

	public void SetMapMarkResident(bool bResident)
	{
		MapMarkResident = bResident;
	}

	public bool GetMapMarkResident()
	{
		return MapMarkResident;
	}

	public void SetUseInnerTrackIconId(bool bResident)
	{
		UseInnerTrackIconId = bResident;
	}

	public bool IsSuspend()
	{
		return ContainTag(EBehaviorTreeTag.Suspending);
	}

	public int? GetCurrentCommunicateId()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		BehaviorNodeBase currentActiveChildQuestNode = GetCurrentActiveChildQuestNode();
		if (!(currentActiveChildQuestNode is ChildQuestNodeBase childQuestNodeBase) || (int)childQuestNodeBase.ChildQuestType != 29)
		{
			return null;
		}
		return (currentActiveChildQuestNode as CommunicateNode)?.CommunicateId;
	}

	public bool IsChallengeUi()
	{
		return ContainTag(EBehaviorTreeTag.ChallengeUi);
	}

	public bool IsCustomUi()
	{
		return ContainTag(EBehaviorTreeTag.CustomUi);
	}

	public BehaviorTreeViewShowData CreateShowData(bool bTrackText = true)
	{
		if (!ContainTag(EBehaviorTreeTag.BindingLevelPlayTrack))
		{
			return CreateOriginalShowData(bTrackText);
		}
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(TreeIncId);
		if (behaviorTree == null || behaviorTree.BindingExpressionHolder?.IsValid() != true)
		{
			return CreateOriginalShowData(bTrackText);
		}
		return behaviorTree.BindingExpressionHolder.GetShowData(bTrackText);
	}

	public BehaviorTreeViewShowData CreateOriginalShowData(bool bTrackText = true)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		string titleTextKey = (((int)BtType != 1 && (int)BtType != 5) ? null : QuestNewModel.Instance.GetQuest(TreeConfigId)?.NameKey);
		if (!bTrackText)
		{
			return BehaviorTreeViewShowData.Create(BtType, TreeIncId, TreeConfigId, IsChallengeUi(), TaskMarkTableId, ShowPriority, titleTextKey, UiTrackTextInfo.MainTitle, UiTrackTextInfo.SubTitles, BoundParentTreeId);
		}
		BehaviorTreeStepTextInfo behaviorTreeStepTextInfo = null;
		BehaviorTreeStepTextInfo mainTitle = UiTrackTextInfo.MainTitle;
		if (mainTitle != null && !IsTrackTextNeedHide(mainTitle) && !StringUtils.IsBlank(PublicUtil.Instance.GetConfigTextByKey(mainTitle.TidTitle)))
		{
			behaviorTreeStepTextInfo = mainTitle;
		}
		List<BehaviorTreeStepTextInfo> list = null;
		if (UiTrackTextInfo.SubTitles.Count > 0)
		{
			list = new List<BehaviorTreeStepTextInfo>();
			foreach (BehaviorTreeStepTextInfo subTitle in UiTrackTextInfo.SubTitles)
			{
				if (IsTrackTextNeedHide(subTitle))
				{
					continue;
				}
				if (!StringUtils.IsBlank(PublicUtil.Instance.GetConfigTextByKey(subTitle.TidTitle)))
				{
					list.Add(subTitle);
				}
				else
				{
					if (subTitle.ConditionText == null)
					{
						continue;
					}
					foreach (IConditionText item in subTitle.ConditionText)
					{
						if (!StringUtils.IsBlank(PublicUtil.Instance.GetConfigTextByKey(item.TidTitle)))
						{
							list.Add(subTitle);
							break;
						}
					}
				}
			}
			if (list.Count == 1 && behaviorTreeStepTextInfo == null)
			{
				behaviorTreeStepTextInfo = list[0];
				list.Clear();
			}
		}
		return BehaviorTreeViewShowData.Create(BtType, TreeIncId, TreeConfigId, IsChallengeUi(), TaskMarkTableId, ShowPriority, titleTextKey, behaviorTreeStepTextInfo, list, BoundParentTreeId);
	}

	private bool IsTrackTextNeedHide(BehaviorTreeStepTextInfo treeTextInfo)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IQuestScheduleType? questScheduleType = treeTextInfo.QuestScheduleType;
		if (questScheduleType != null && (int)questScheduleType.Type == 1)
		{
			return GetNode(((IQuestScheduleChildQuestCompleted)treeTextInfo.QuestScheduleType).ChildQuestId)?.ContainTag(EBehaviorTreeTag.HideTrackExpression) ?? false;
		}
		return false;
	}

	public SilentAreaShowInfo? GetSilentAreaShowInfo()
	{
		if (SilentAreaShowInfo.Count == 0)
		{
			return null;
		}
		return SilentAreaShowInfo[0];
	}

	public override void AddTag(EBehaviorTreeTag tag, string reason = "")
	{
		base.AddTag(tag, reason);
		EventSystem.Instance.Emit(EEventName.GeneralLogicTreeAddTag, tag);
	}

	public override void RemoveTag(EBehaviorTreeTag tag, string reason = "")
	{
		base.RemoveTag(tag, reason);
		EventSystem.Instance.Emit(EEventName.GeneralLogicTreeRemoveTag, tag);
	}

	public void AddSilentShowInfo(int nodeId, IInformationViewType showInfo)
	{
		int num = SilentAreaShowInfo.FindIndex((SilentAreaShowInfo value) => value.SourceOfAdd == nodeId);
		if (num < 0)
		{
			SilentAreaShowInfo.Add(new SilentAreaShowInfo(nodeId, showInfo));
		}
		else
		{
			SilentAreaShowInfo[num].ShowInfo = showInfo;
		}
	}

	public void RemoveSilentShowInfo(int nodeId)
	{
		int num = SilentAreaShowInfo.FindIndex((SilentAreaShowInfo value) => value.SourceOfAdd == nodeId);
		if (num >= 0)
		{
			SilentAreaShowInfo.RemoveAt(num);
		}
	}

	public void AddModifyTrackAreaConfig(int nodeId, ITrackAreaText modifyTrackAreaConfig)
	{
		int num = ModifyTrackAreaConfig.FindIndex((ModifyTrackAreaConfig value) => value.SourceOfAdd == nodeId);
		if (num < 0)
		{
			ModifyTrackAreaConfig.Add(new ModifyTrackAreaConfig(nodeId, modifyTrackAreaConfig));
		}
		else
		{
			ModifyTrackAreaConfig[num].TrackConfig = modifyTrackAreaConfig;
		}
	}

	public void RemoveModifyTrackAreaConfig(int nodeId)
	{
		int num = ModifyTrackAreaConfig.FindIndex((ModifyTrackAreaConfig value) => value.SourceOfAdd == nodeId);
		if (num >= 0)
		{
			ModifyTrackAreaConfig.RemoveAt(num);
		}
	}

	public ModifyTrackAreaConfig? GetModifyTrackAreaConfig()
	{
		if (ModifyTrackAreaConfig.Count == 0)
		{
			return null;
		}
		List<ModifyTrackAreaConfig> modifyTrackAreaConfig = ModifyTrackAreaConfig;
		return modifyTrackAreaConfig[modifyTrackAreaConfig.Count - 1];
	}

	public bool IsNeedScaledTrackMark(int nodeId)
	{
		if (ContainTag(EBehaviorTreeTag.CustomUi))
		{
			return UiTrackTextInfo.IsSubTitle(nodeId);
		}
		return false;
	}

	public void AddRefOccupationId(int nodeId, string occupationId)
	{
		if (!RefOccupationIds.TryGetValue(occupationId, out List<int> value))
		{
			value = (RefOccupationIds[occupationId] = new List<int>());
		}
		value.Add(nodeId);
	}

	public void RemoveRefOccupationId(int nodeId, string occupationId)
	{
		if (!RefOccupationIds.TryGetValue(occupationId, out List<int> value))
		{
			return;
		}
		int num = value.IndexOf(nodeId);
		if (num >= 0)
		{
			value.RemoveAt(num);
			if (value.Count == 0)
			{
				RefOccupationIds.Remove(occupationId);
			}
		}
	}

	public bool HasRefOccupiedEntity()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)BtType == 3)
		{
			return false;
		}
		GeneralLogicTreeModel instance = GeneralLogicTreeModel.Instance;
		foreach (string key in RefOccupationIds.Keys)
		{
			if (instance.IsOccupationExist(key) && instance.GetOccupationTreeId(key) != TreeIncId)
			{
				return true;
			}
		}
		return false;
	}

	public string? GetRefOccupiedEntityText()
	{
		if (!HasRefOccupiedEntity())
		{
			return null;
		}
		using (Dictionary<string, List<int>>.KeyCollection.Enumerator enumerator = RefOccupationIds.Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				string occupationQuestName = GeneralLogicTreeModel.Instance.GetOccupationQuestName(current);
				string? textById = TextConfig.Instance.GetTextById("QuestResourcesIsOccupied");
				TArray<string> val = new TArray<string>();
				string occupationResourceName = QuestNewConfig.Instance.GetOccupationResourceName(current);
				val.Add(occupationResourceName);
				val.Add(occupationQuestName);
				return UKuroStaticLibrary.KuroFormatText(textById, val);
			}
		}
		return null;
	}

	public bool HasSpecRefOccupiedEntity(IReadOnlyList<string> specRefOccupationIds)
	{
		foreach (string specRefOccupationId in specRefOccupationIds)
		{
			if (GeneralLogicTreeModel.Instance.IsOccupationExist(specRefOccupationId) && GeneralLogicTreeModel.Instance.GetOccupationTreeId(specRefOccupationId) != TreeIncId)
			{
				return true;
			}
		}
		return false;
	}

	public string? GetSpecRefOccupiedEntityText(IReadOnlyList<string> specRefOccupationIds)
	{
		if (!HasSpecRefOccupiedEntity(specRefOccupationIds))
		{
			return null;
		}
		using (IEnumerator<string> enumerator = specRefOccupationIds.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				string occupationQuestName = GeneralLogicTreeModel.Instance.GetOccupationQuestName(current);
				string? textById = TextConfig.Instance.GetTextById("QuestResourcesIsOccupiedInfo");
				TArray<string> val = new TArray<string>();
				string occupationResourceName = QuestNewConfig.Instance.GetOccupationResourceName(current);
				val.Add(occupationResourceName);
				val.Add(occupationQuestName);
				return UKuroStaticLibrary.KuroFormatText(textById, val);
			}
		}
		return null;
	}

	public void AddGuaranteeActionInfo(string instigatorName, int nodeId, GuaranteeActionInfo targetActionInfo, EActionFilterMode compareMode)
	{
		if (!HasGuaranteeActionInfo(targetActionInfo, compareMode))
		{
			LinkedListNode<(int, GuaranteeActionInfo)> item = GuaranteeActions.AddLast((nodeId, targetActionInfo));
			if (!GuaranteeActionsGroupByNodeId.TryGetValue(nodeId, out List<LinkedListNode<(int, GuaranteeActionInfo)>> value))
			{
				value = (GuaranteeActionsGroupByNodeId[nodeId] = new List<LinkedListNode<(int, GuaranteeActionInfo)>>());
			}
			value.Add(item);
			Log instance = Log.Instance;
			string text = "GeneralLogicTree:添加保底行为：" + targetActionInfo.Name;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("触发行为", instigatorName);
			buffer[1] = ("ActionInfo", targetActionInfo);
			buffer[2] = ("treeConfigId", TreeConfigId);
			instance.Info((ELogModule)157, (ELogAuthor)19, text, (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private bool HasGuaranteeActionInfo(GuaranteeActionInfo targetActionInfo, EActionFilterMode compareMode)
	{
		if (compareMode == EActionFilterMode.Never)
		{
			return false;
		}
		foreach (var guaranteeAction in GuaranteeActions)
		{
			GuaranteeActionInfo item = guaranteeAction.ActionInfo;
			if (compareMode == EActionFilterMode.SameName)
			{
				if (item.Name == targetActionInfo.Name)
				{
					return true;
				}
			}
			else if (GuaranteeActionCenter.Instance.IsSameAction(item, targetActionInfo))
			{
				return true;
			}
		}
		return false;
	}

	public GuaranteeActionInfo? PopGuaranteeActionInfo(string instigatorName, GuaranteeActionInfo targetActionInfo, EActionFilterMode compareMode = EActionFilterMode.SameAction)
	{
		if (compareMode == EActionFilterMode.Never)
		{
			return null;
		}
		for (LinkedListNode<(int, GuaranteeActionInfo)> linkedListNode = GuaranteeActions.Last; linkedListNode != null; linkedListNode = linkedListNode.Previous)
		{
			GuaranteeActionInfo item = linkedListNode.Value.Item2;
			if (item.Name == targetActionInfo.Name && (compareMode != EActionFilterMode.SameAction || GuaranteeActionCenter.Instance.IsSameAction(item, targetActionInfo)))
			{
				GuaranteeActions.Remove(linkedListNode);
				if (GuaranteeActionsGroupByNodeId.TryGetValue(linkedListNode.Value.Item1, out List<LinkedListNode<(int, GuaranteeActionInfo)>> value))
				{
					value.Remove(linkedListNode);
					if (value.Count == 0)
					{
						GuaranteeActionsGroupByNodeId.Remove(linkedListNode.Value.Item1);
					}
				}
				Log instance = Log.Instance;
				string text = "GeneralLogicTree:移除保底行为：" + targetActionInfo.Name;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("触发行为", instigatorName);
				buffer[1] = ("ActionInfo", targetActionInfo);
				buffer[2] = ("treeConfigId", TreeConfigId);
				instance.Info((ELogModule)157, (ELogAuthor)19, text, (ReadOnlySpan<(string, object)>)buffer);
				return item;
			}
		}
		return null;
	}

	private void UnregisterGuaranteeAction(GuaranteeActionInfo guaranteeAction)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GuaranteeActionCenter.Instance.GetGuaranteeAction(guaranteeAction.Name)?.Unregister(guaranteeAction.Params, GeneralLogicTreeContext.Create(BtType, TreeIncId, TreeConfigId));
	}

	public void ClearGuaranteeActions(int nodeId = 0)
	{
		if (nodeId != 0)
		{
			if (!GuaranteeActionsGroupByNodeId.Remove(nodeId, out List<LinkedListNode<(int, GuaranteeActionInfo)>> value))
			{
				return;
			}
			foreach (LinkedListNode<(int, GuaranteeActionInfo)> item in value)
			{
				GuaranteeActions.Remove(item);
			}
			for (int num = value.Count - 1; num >= 0; num--)
			{
				UnregisterGuaranteeAction(value[num].Value.Item2);
			}
			return;
		}
		List<GuaranteeActionInfo> guaranteeActions = GetGuaranteeActions();
		GuaranteeActions.Clear();
		GuaranteeActionsGroupByNodeId.Clear();
		foreach (GuaranteeActionInfo item2 in guaranteeActions)
		{
			UnregisterGuaranteeAction(item2);
		}
	}

	public List<GuaranteeActionInfo> GetGuaranteeActions(bool reverse = false)
	{
		List<GuaranteeActionInfo> list = new List<GuaranteeActionInfo>(GuaranteeActions.Count);
		for (LinkedListNode<(int, GuaranteeActionInfo)> linkedListNode = (reverse ? GuaranteeActions.Last : GuaranteeActions.First); linkedListNode != null; linkedListNode = (reverse ? linkedListNode.Previous : linkedListNode.Next))
		{
			list.Add(linkedListNode.Value.Item2);
		}
		return list;
	}

	public void AddCurrentExecuteActions(int sessionId)
	{
		CurrentExecuteActionsId.Add(sessionId);
	}

	public void RemoveCurrentExecuteActions(int sessionId)
	{
		CurrentExecuteActionsId.Remove(sessionId);
	}

	public IReadOnlySet<int> GetCurrentExecuteActions()
	{
		return CurrentExecuteActionsId;
	}
}
