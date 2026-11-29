using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;

public class QuestMultiLineBranchPageData
{
	private readonly Nullable Config;

	private readonly List<QuestMultiLineBranchData>? BranchDataArray;

	public int Id
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestBranchPageConfig value = Config.Value;
			return value.Id;
		}
	}

	public int[] Branch
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestBranchPageConfig value = Config.Value;
			return value.Branch();
		}
	}

	public IntVector2D[] QuestNodes
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestBranchPageConfig value = Config.Value;
			return value.QuestNodes();
		}
	}

	public List<QuestMultiLineBranchData>? BranchData => BranchDataArray;

	public QuestMultiLineBranchPageData(OneQuestBranchPageInfo branchPageInfo)
	{
		Config = QuestMultiLineConfig.GetBranchPageConfigById(branchPageInfo.Id);
		BranchDataArray = new List<QuestMultiLineBranchData>();
		int[] branch = Branch;
		for (int i = 0; i < branch.Length; i++)
		{
			QuestMultiLineBranchData questMultiLineBranchData = new QuestMultiLineBranchData(branch[i]);
			BranchDataArray.Add(questMultiLineBranchData);
			if (questMultiLineBranchData.BranchId == branchPageInfo.CurBranch)
			{
				questMultiLineBranchData.State = EBranchState.CurSelected;
			}
			else if (branchPageInfo.CompleteBranches.Contains(questMultiLineBranchData.BranchId))
			{
				questMultiLineBranchData.State = EBranchState.Finish;
			}
		}
	}
}
