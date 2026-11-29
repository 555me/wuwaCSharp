using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree;

public abstract class BehaviorNodeBase(int nodeId) : BehaviorTreeTagContainer
{
	protected BtType BtType;

	protected GeneralLogicTreeContext? Context;

	protected long InnerTreeIncId;

	protected int InnerTreeConfigId;

	protected int InnerNodeId = nodeId;

	protected NodeStatus InnerStatus;

	protected Blackboard? Blackboard;

	public ITrackTarget? TrackTarget;

	public bool ShowTipBeforeEnterActions;

	public string? TrackTextConfig;

	public string? MultiTrackText;

	public ENavigationStyle NavigationStyle;

	protected ENodeTrackTextRule TrackTextRuleInner;

	public abstract EBtNode NodeType { get; }

	public ENodeTrackTextRule TrackTextRule => TrackTextRuleInner;

	public long TreeIncId => InnerTreeIncId;

	public int TreeConfigId => InnerTreeConfigId;

	public int NodeId => InnerNodeId;

	public NodeStatus Status
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return InnerStatus;
		}
	}

	public bool IsProcessing
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			if ((int)Status != 2)
			{
				return (int)Status == 3;
			}
			return true;
		}
	}

	public bool IsSuccess
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)Status == 4;
		}
	}

	public bool IsFailure
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			if ((int)Status != 5)
			{
				return (int)Status == 7;
			}
			return true;
		}
	}

	public virtual void Init(Blackboard blackboard, ENodeStatusUpdateReason reason, NodeInfo data, IBtNode config, BtType btType)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Blackboard = blackboard;
		InnerTreeIncId = blackboard.TreeIncId;
		InnerTreeConfigId = blackboard.TreeConfigId;
		BtType = btType;
		Context = CreateContext(null, InnerNodeId);
		if (OnCreate(config))
		{
			UpdateStatus(reason, data.Info.Status);
		}
	}

	public void Destroy()
	{
		OnDestroy();
		Context?.Release();
		Context = null;
		Blackboard = null;
		TrackTextConfig = null;
		MultiTrackText = null;
	}

	public void UpdateStatus(ENodeStatusUpdateReason reason, NodeStatus status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected I4, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		NodeStatus innerStatus = InnerStatus;
		InnerStatus = status;
		if (innerStatus != InnerStatus)
		{
			NodeStatus innerStatus2 = InnerStatus;
			switch (innerStatus2 - 2)
			{
			case 0:
				OnNodeActive();
				break;
			case 2:
				OnNodeDeActive(success: true);
				break;
			case 3:
				OnNodeDeActive(success: false);
				break;
			case 5:
				OnNodeDeActive(success: false);
				break;
			}
			if ((uint)reason <= 1u)
			{
				EventSystem.Instance.Emit<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeNodeStatusChange, Context, innerStatus, InnerStatus, reason);
				EventSystem.Instance.EmitWithTarget<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(Blackboard, EEventName.OnLogicTreeNodeStatusChange, Context, innerStatus, InnerStatus, reason);
			}
		}
	}

	public void UpdateProgress(ChildQuestNodeProgress? progress, ENodeStatusUpdateReason reason = ENodeStatusUpdateReason.ServerUpdateNodeStatus)
	{
		if (progress != null && OnUpdateProgress(progress))
		{
			EventSystem.Instance.Emit<GeneralContext, ChildQuestNodeProgress>(EEventName.OnLogicTreeNodeProgressChange, Context, progress);
			EventSystem.Instance.EmitWithTarget<GeneralContext, ChildQuestNodeProgress>(Blackboard, EEventName.OnLogicTreeNodeProgressChange, Context, progress);
			if (reason == ENodeStatusUpdateReason.ServerUpdateNodeStatus)
			{
				EventSystem.Instance.Emit<GeneralContext, ChildQuestNodeProgress>(EEventName.OnLogicTreeNodeProgressServerUpdate, Context, progress);
			}
		}
	}

	protected virtual bool OnUpdateProgress(ChildQuestNodeProgress data)
	{
		return false;
	}

	public virtual string GetProgress()
	{
		return "0";
	}

	public virtual string GetProgressMax()
	{
		return "0";
	}

	public virtual string? GetCustomTrackText(string textTemplate)
	{
		return null;
	}

	protected GeneralLogicTreeContext CreateContext(Nullable contextType, int nodeId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GeneralLogicTreeContext.Create(BtType, TreeIncId, TreeConfigId, nodeId, contextType);
	}

	protected virtual bool OnCreate(IBtNode config)
	{
		return true;
	}

	protected virtual void OnNodeActive()
	{
	}

	protected virtual void OnNodeDeActive(bool success)
	{
	}

	protected virtual void OnDestroy()
	{
		if (IsProcessing)
		{
			UpdateStatus(ENodeStatusUpdateReason.NodeDestroy, (NodeStatus)7);
		}
	}
}
