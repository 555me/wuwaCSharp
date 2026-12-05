using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree.Express;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class TrackEffectExpressController(BehaviorTreeExpressionComponent owner, Blackboard blackboard)
{
	private BehaviorTreeExpressionComponent? Owner = owner;

	private readonly Dictionary<int, NodeTrackEffect> TrackEffects = new Dictionary<int, NodeTrackEffect>();

	public void Clear()
	{
		foreach (KeyValuePair<int, NodeTrackEffect> trackEffect in TrackEffects)
		{
			trackEffect.Value.Destroy();
		}
		TrackEffects.Clear();
		Owner = null;
	}

	public void EnableTrack(bool value)
	{
		foreach (NodeTrackEffect value2 in TrackEffects.Values)
		{
			if (value)
			{
				value2.Start();
			}
			else
			{
				value2.End();
			}
		}
	}

	public void UpdateOnChildQuestNodeStatusChange(ChildQuestNodeBase node, bool bStart, bool bEnd)
	{
		ITrackTarget trackTarget = node.TrackTarget;
		if (((trackTarget != null) ? trackTarget.EffectOption : null) != null)
		{
			if (bStart)
			{
				NodeTrackEffectStart(node.NodeId, trackTarget.EffectOption, blackboard.IsTracking);
			}
			if (bEnd)
			{
				NodeTrackEffectEnd(node.NodeId);
			}
		}
	}

	private void NodeTrackEffectStart(int nodeId, ITrackEffectAutoChange effectOption, bool bTracking)
	{
		NodeTrackEffect nodeTrackEffect = AddNodeTrackMarkCreator(nodeId, effectOption);
		if (bTracking)
		{
			nodeTrackEffect.Start();
		}
	}

	private void NodeTrackEffectEnd(int nodeId)
	{
		GetNodeTrackMarkCreator(nodeId)?.End();
		TrackEffects.Remove(nodeId);
	}

	private NodeTrackEffect AddNodeTrackMarkCreator(int nodeId, ITrackEffectAutoChange effectOption)
	{
		NodeTrackEffect nodeTrackMarkCreator = GetNodeTrackMarkCreator(nodeId);
		if (nodeTrackMarkCreator != null)
		{
			return nodeTrackMarkCreator;
		}
		NodeTrackEffect nodeTrackEffect = new NodeTrackEffect(Owner, nodeId, effectOption);
		TrackEffects[nodeId] = nodeTrackEffect;
		return nodeTrackEffect;
	}

	public NodeTrackEffect? GetNodeTrackMarkCreator(int nodeId)
	{
		return TrackEffects.GetValueOrDefault(nodeId);
	}

	public void OnBattleViewActive()
	{
		foreach (NodeTrackEffect value in TrackEffects.Values)
		{
			value.OnBattleViewActive();
		}
	}

	public void OnBattleViewHide()
	{
		foreach (NodeTrackEffect value in TrackEffects.Values)
		{
			value.OnBattleViewHide();
		}
	}

	public void OnBtApplyExpressionOccupation(bool bSelf)
	{
		if (bSelf)
		{
			return;
		}
		foreach (NodeTrackEffect value in TrackEffects.Values)
		{
			value.OnExpressOccupied();
		}
	}

	public void OnBtReleaseExpressionOccupation(bool bSelf)
	{
		if (bSelf)
		{
			return;
		}
		foreach (NodeTrackEffect value in TrackEffects.Values)
		{
			value.OnExpressOccupationRelease();
		}
	}
}
