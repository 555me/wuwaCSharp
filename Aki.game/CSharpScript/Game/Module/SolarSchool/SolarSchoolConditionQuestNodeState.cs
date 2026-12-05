using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionQuestNodeState : ActivityConditionProgressBase
{
	private int[] QuestNodeIds = Array.Empty<int>();

	private int TargetCount;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		QuestNodeIds = p.GetIntList("QuestNodeId").ToArray();
		TargetCount = p.GetInt("Count", QuestNodeIds.Length);
		return true;
	}

	public override int GetCurrent()
	{
		int num = 0;
		SolarSchoolQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData;
		int[] questNodeIds = QuestNodeIds;
		foreach (int nodeId in questNodeIds)
		{
			SolarSchoolQuestNodeData? nodeData = questData.GetNodeData(nodeId);
			if (nodeData != null && nodeData.Completed)
			{
				num++;
			}
		}
		return num;
	}

	public override int GetTarget()
	{
		return TargetCount;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestNodeStateChanged, OnQuestNodeStateChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestNodeStateChanged, OnQuestNodeStateChanged);
	}

	protected override void OnClear()
	{
		QuestNodeIds = Array.Empty<int>();
		TargetCount = 0;
	}

	private void OnQuestNodeStateChanged(int nodeId)
	{
		if (Array.IndexOf(QuestNodeIds, nodeId) >= 0)
		{
			FinishExecute();
		}
	}
}
