using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree;

public class BehaviorTreeSuspendComponent
{
	private readonly long TreeIncId;

	private readonly Blackboard Blackboard;

	private List<IOccupationInfo> Occupations = new List<IOccupationInfo>();

	private EBehaviorTreeSuspendType CurSuspendState;

	public BehaviorTreeSuspendComponent(long treeIncId, Blackboard blackBoard)
	{
		Blackboard = blackBoard;
		TreeIncId = treeIncId;
	}

	public EBehaviorTreeSuspendType GetSuspendType()
	{
		if (CurSuspendState == EBehaviorTreeSuspendType.None)
		{
			return EBehaviorTreeSuspendType.None;
		}
		if (CurSuspendState.HasFlag(EBehaviorTreeSuspendType.Online))
		{
			return EBehaviorTreeSuspendType.Online;
		}
		if (CurSuspendState.HasFlag(EBehaviorTreeSuspendType.Occupation))
		{
			return EBehaviorTreeSuspendType.Occupation;
		}
		return EBehaviorTreeSuspendType.None;
	}

	public string? GetSuspendText()
	{
		if (!Blackboard.IsSuspend())
		{
			return null;
		}
		string result = null;
		switch (GetSuspendType())
		{
		case EBehaviorTreeSuspendType.Occupation:
			if (Occupations.Count != 0)
			{
				result = ConvertOccupationToTipString(Occupations[0]);
			}
			break;
		case EBehaviorTreeSuspendType.Online:
			result = TextConfig.Instance.GetTextById("SuspendByOnline");
			break;
		}
		return result;
	}

	public IReadOnlyList<IOccupationInfo> GetOccupations()
	{
		return Occupations;
	}

	private string ConvertOccupationToTipString(IOccupationInfo occupation)
	{
		string? textById = TextConfig.Instance.GetTextById("QuestResourcesIsOccupied");
		TArray<string> val = new TArray<string>();
		string occupationResourceName = QuestNewConfig.Instance.GetOccupationResourceName(occupation.ResourceName);
		string behaviorTreeName = GeneralLogicTreeModel.Instance.GetBehaviorTreeName(occupation.TreeIncId);
		val.Add(occupationResourceName);
		val.Add(behaviorTreeName);
		return UKuroStaticLibrary.KuroFormatText(textById, val);
	}

	public void UpdateOccupations(int nodeId, int curSuspendState, IReadOnlyList<OccupationPbInfo> occupationInfos)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		CurSuspendState = (EBehaviorTreeSuspendType)curSuspendState;
		if (curSuspendState == 0)
		{
			ClearOccupations();
			return;
		}
		Blackboard.RemoveTag(EBehaviorTreeTag.Suspending);
		Occupations.Clear();
		foreach (OccupationPbInfo occupationInfo in occupationInfos)
		{
			long incId = occupationInfo.IncId;
			global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(incId);
			string questName = "";
			if (behaviorTree != null)
			{
				questName = GeneralLogicTreeUtil.Instance.GetLogicTreeContainer(behaviorTree.BtType, behaviorTree.TreeConfigId).Name;
			}
			Occupations.Add(new IOccupationInfo
			{
				ResourceName = occupationInfo.ResourceName,
				QuestName = questName,
				TreeIncId = occupationInfo.IncId
			});
		}
		Blackboard.AddTag(EBehaviorTreeTag.Suspending);
		EBehaviorTreeSuspendType suspendType = GetSuspendType();
		EventSystem.Instance.Emit(EEventName.GeneralLogicTreeSuspend, TreeIncId, nodeId, suspendType);
		EventSystem.Instance.EmitWithTarget(Blackboard, EEventName.GeneralLogicTreeSuspend, TreeIncId, nodeId, suspendType);
	}

	public void ClearOccupations()
	{
		Occupations.Clear();
		Blackboard.RemoveTag(EBehaviorTreeTag.Suspending);
		Blackboard.RemoveTag(EBehaviorTreeTag.SuspendingCanShow);
		EventSystem.Instance.Emit(EEventName.GeneralLogicTreeCancelSuspend, TreeIncId);
		EventSystem.Instance.EmitWithTarget(Blackboard, EEventName.GeneralLogicTreeCancelSuspend, TreeIncId);
	}
}
