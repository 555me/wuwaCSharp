using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class DefaultTrackingRule : TrackingDisplayRuleBase
{
	public override EMissionRuleId Id => EMissionRuleId.Default;

	public override bool Enabled => true;

	public override int Priority => 0;

	public override EMissionItemView? CustomTypeCheck(IMissionItemViewShowData showData, ETreeTextExpressReason? reason = null)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		EMissionItemView? result = null;
		switch (showData.DataSource)
		{
		case EMissionItemViewDataSource.BehaviorTree:
		{
			long id = showData.Id;
			BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(id);
			if (behaviorTree == null || (int)behaviorTree.BtType == 0)
			{
				return null;
			}
			result = (((int)behaviorTree.BtType != 1 && (int)behaviorTree.BtType != 5 && !behaviorTree.GetBlackBoard().IsTrackBoundToParent) ? new EMissionItemView?(EMissionItemView.SecondRow) : new EMissionItemView?((reason == ETreeTextExpressReason.InRange) ? EMissionItemView.SecondRow : EMissionItemView.FirstRow));
			break;
		}
		case EMissionItemViewDataSource.FishingEntrust:
			result = EMissionItemView.SecondRow;
			break;
		}
		return result;
	}

	public override void SortShowData(List<IMissionItemViewShowData> showData)
	{
		showData.Sort((IMissionItemViewShowData a, IMissionItemViewShowData b) => (a.DataSource != b.DataSource) ? (a.DataSource - b.DataSource) : (a.ShowPriority - b.ShowPriority));
	}
}
