using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpringManorTrackingRule : TrackingDisplayRuleBase
{
	public override EMissionRuleId Id => EMissionRuleId.SpringManor;

	public override bool Enabled => SpringManorModel.Instance.CheckInInstance();

	public override int Priority => 1;

	public override EMissionItemView? CustomTypeCheck(IMissionItemViewShowData showData, ETreeTextExpressReason? reason = null)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		if (!(showData is BehaviorTreeViewShowData behaviorTreeViewShowData))
		{
			return null;
		}
		long id = showData.Id;
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(id);
		if (behaviorTree == null || (int)behaviorTree.BtType == 0)
		{
			return null;
		}
		if ((int)behaviorTree.BtType == 1 || behaviorTree.GetBlackBoard().IsTrackBoundToParent)
		{
			if (SpringManorModel.Instance.IsSubQuest(behaviorTreeViewShowData.TreeConfigId))
			{
				return EMissionItemView.SecondRow;
			}
			if (reason == ETreeTextExpressReason.InRange)
			{
				return EMissionItemView.ThirdRow;
			}
			return EMissionItemView.FirstRow;
		}
		return EMissionItemView.ThirdRow;
	}

	public override void SortShowData(List<IMissionItemViewShowData> showData)
	{
		showData.Sort((IMissionItemViewShowData a, IMissionItemViewShowData b) => (a.DataSource != b.DataSource) ? (a.DataSource - b.DataSource) : (a.ShowPriority - b.ShowPriority));
	}
}
