using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;

public abstract class LogicTreeContainer
{
	protected BaseBehaviorTree? BehaviorTree;

	private bool IsBelongPlayerInternal;

	public abstract int Id { get; }

	public abstract bool IsInteractValid { get; }

	public abstract string Name { get; }

	public BaseBehaviorTree? Tree
	{
		get
		{
			if (BehaviorTree == null)
			{
				return null;
			}
			return BehaviorTree;
		}
	}

	public long? TreeId => Tree?.TreeIncId;

	public int? TreeConfigId => Tree?.TreeConfigId;

	public bool IsBelongPlayer => IsBelongPlayerInternal;

	public virtual void Destroy()
	{
		TearDownBehaviorTree();
	}

	public virtual void SetUpBehaviorTree(BaseBehaviorTree behaviorTree)
	{
		BehaviorTree = behaviorTree;
		if (behaviorTree != null)
		{
			IsBelongPlayerInternal = true;
		}
	}

	private void TearDownBehaviorTree()
	{
		if (BehaviorTree != null)
		{
			EventSystem.Instance.Emit(EEventName.TearDownGeneralLogicTree, TreeId.Value, TreeConfigId);
			BehaviorTree = null;
		}
	}

	public BehaviorNodeBase? GetNode(int nodeId)
	{
		return Tree?.GetNode(nodeId);
	}

	public BehaviorNodeBase? GetCurrentActiveChildQuestNode()
	{
		return Tree?.GetCurrentActiveChildQuestNode();
	}

	public List<BehaviorNodeBase>? GetCurrentActiveChildQuestNodes()
	{
		return Tree?.GetCurrentActiveChildQuestNodes();
	}

	public List<int>? GetActiveChildQuestNodesId()
	{
		return Tree?.GetActiveChildQuestNodesId();
	}

	public IReadOnlyList<int>? GetCurrentCorrelativeEntities()
	{
		return Tree?.GetCurrentCorrelativeEntities();
	}

	public ITrackCustomBoard? GetCurrentTrackCustomBoard()
	{
		return Tree?.GetCurrentNodeCustomTrackBoard();
	}

	public virtual void SetTrack(bool value, ESetTrackReason reason = ESetTrackReason.None)
	{
		Tree?.SetTrack(value, reason);
	}

	public Vector? GetNodeTrackPosition(int nodeId)
	{
		return Tree?.GetNodeTrackPosition(nodeId);
	}

	public double? GetTrackDistance(int nodeId)
	{
		return Tree?.GetTrackDistance(nodeId);
	}

	public int? GetDefaultMark(int nodeId)
	{
		return Tree?.GetDefaultMark(nodeId);
	}

	public double? GetGuideLineHideDistance(int nodeId)
	{
		return Tree?.GetGuideLineHideDistance(nodeId);
	}

	public virtual bool IsInTrackRange()
	{
		return Tree.IsInTrackRange();
	}

	public bool IsRangeTrack(int nodeId)
	{
		return Tree.IsRangeTrack(nodeId);
	}

	public void CreateMapMarks()
	{
		Tree.CreateMapMarks();
	}

	public virtual int GetUiPriority()
	{
		return 0;
	}

	public virtual bool CanShowInUiPanel()
	{
		return Tree?.CheckCanShow() ?? false;
	}

	public bool CanShowTrackExpression()
	{
		return Tree?.CanShowTrackExpression() ?? false;
	}

	public void StartTextExpress(ETreeTextExpressReason reason = ETreeTextExpressReason.None)
	{
		Tree?.StartTextExpress(reason);
	}

	public void EndTextExpress(ETreeTextExpressReason reason = ETreeTextExpressReason.None)
	{
		Tree?.EndTextExpress(reason);
	}

	public bool IsSuspend()
	{
		return Tree?.IsSuspend() ?? false;
	}

	public EBehaviorTreeSuspendType GetSuspendType()
	{
		return Tree?.GetSuspendType() ?? EBehaviorTreeSuspendType.None;
	}

	public string? GetSuspendText()
	{
		return Tree?.GetSuspendText();
	}

	public IReadOnlyList<IOccupationInfo>? GetOccupations()
	{
		return Tree?.GetOccupations();
	}

	public bool HasRefOccupiedEntity()
	{
		return Tree?.HasRefOccupiedEntity() ?? false;
	}

	public string? GetRefOccupiedEntityText()
	{
		return Tree?.GetRefOccupiedEntityText();
	}

	public bool HasBehaviorTree()
	{
		return BehaviorTree != null;
	}

	public bool CanShowGuideLine()
	{
		List<BehaviorNodeBase> currentActiveChildQuestNodes = GetCurrentActiveChildQuestNodes();
		if (currentActiveChildQuestNodes == null)
		{
			return false;
		}
		foreach (BehaviorNodeBase item in currentActiveChildQuestNodes)
		{
			if (item.ContainTag(EBehaviorTreeTag.ShowNavigation))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAlwaysShowGuideLine()
	{
		List<BehaviorNodeBase> currentActiveChildQuestNodes = GetCurrentActiveChildQuestNodes();
		if (currentActiveChildQuestNodes == null)
		{
			return false;
		}
		foreach (BehaviorNodeBase item in currentActiveChildQuestNodes)
		{
			if (item.ContainTag(EBehaviorTreeTag.AlwaysShowNavigation))
			{
				return true;
			}
		}
		return false;
	}

	public BehaviorNodeBase? GetShowGuideLineNode()
	{
		List<BehaviorNodeBase> currentActiveChildQuestNodes = GetCurrentActiveChildQuestNodes();
		if (currentActiveChildQuestNodes == null)
		{
			return null;
		}
		foreach (BehaviorNodeBase item in currentActiveChildQuestNodes)
		{
			if (item.ContainTag(EBehaviorTreeTag.ShowNavigation))
			{
				return item;
			}
		}
		return null;
	}
}
