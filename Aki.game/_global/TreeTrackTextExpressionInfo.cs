using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.BattleUi.Views;

public class TreeTrackTextExpressionInfo
{
	public BehaviorTreeStepTextInfo? MainTitle;

	public List<BehaviorTreeStepTextInfo> SubTitles = new List<BehaviorTreeStepTextInfo>();

	public void Clear()
	{
		MainTitle = null;
		ClearSubTitle();
	}

	public void SetMainTitle(IQuestScheduleMainTitle? mainTitle)
	{
		if (mainTitle == null)
		{
			MainTitle = null;
		}
		else
		{
			MainTitle = new BehaviorTreeStepTextInfo(mainTitle.TidTitle, mainTitle.QuestScheduleType);
		}
	}

	public void SetMainTitle(BehaviorTreeStepTextInfo? mainTitle)
	{
		if (mainTitle == null)
		{
			MainTitle = null;
		}
		else
		{
			MainTitle = new BehaviorTreeStepTextInfo(mainTitle.TidTitle, mainTitle.QuestScheduleType);
		}
	}

	public void AddSubTitle(IQuestScheduleSubTitle subTitle)
	{
		SubTitles.Add(new BehaviorTreeStepTextInfo(subTitle.TidTitle, subTitle.QuestScheduleType, subTitle.ShowConditions, subTitle.ConditionText, subTitle.ProgressBar, subTitle.BlankTitleStillShow, subTitle.CustomPlaceholderBindingProgressList));
	}

	public void AddSubTitle(BehaviorTreeStepTextInfo subTitle)
	{
		SubTitles.Add(new BehaviorTreeStepTextInfo(subTitle.TidTitle, subTitle.QuestScheduleType, subTitle.ShowConditions, subTitle.ConditionText, subTitle.ProgressBar, subTitle.BlankTitleStillShow, subTitle.CustomPlaceholderBindingProgressList));
	}

	public void ClearSubTitle()
	{
		SubTitles.Clear();
	}

	public void CopyConfig(IQuestScheduleConfig config)
	{
		SetMainTitle(config.MainTitle);
		ClearSubTitle();
		foreach (IQuestScheduleSubTitle subTitle in config.SubTitles)
		{
			AddSubTitle(subTitle);
		}
	}

	public void CopyConfig(TreeTrackTextExpressionInfo config)
	{
		SetMainTitle(config.MainTitle);
		ClearSubTitle();
		foreach (BehaviorTreeStepTextInfo subTitle in config.SubTitles)
		{
			AddSubTitle(subTitle);
		}
	}

	public bool IsSubTitle(int nodeId)
	{
		if (SubTitles.Count == 0)
		{
			return false;
		}
		foreach (BehaviorTreeStepTextInfo subTitle in SubTitles)
		{
			IQuestScheduleType? questScheduleType = subTitle.QuestScheduleType;
			IQuestScheduleChildQuestCompleted val = (IQuestScheduleChildQuestCompleted)(object)((questScheduleType is IQuestScheduleChildQuestCompleted) ? questScheduleType : null);
			if (val != null && val.ChildQuestId == nodeId)
			{
				return true;
			}
		}
		return false;
	}
}
