using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.BattleUi.Views;

internal class HonamiStoryTrackingRule : TrackingDisplayRuleBase
{
	public override EMissionRuleId Id => EMissionRuleId.HonamiStory;

	public override bool Enabled => HonamiStoryUtil.CheckHonamiQuestOpen();

	public override int Priority => 1;

	public override EMissionItemView? CustomTypeCheck(IMissionItemViewShowData showData, ETreeTextExpressReason? reason = null)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (!(showData is BehaviorTreeViewShowData behaviorTreeViewShowData))
		{
			return null;
		}
		long id = showData.Id;
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(id);
		int treeConfigId = behaviorTreeViewShowData.TreeConfigId;
		if (behaviorTree == null || (int)behaviorTree.BtType == 0 || (int)behaviorTree.BtType == 1)
		{
			return null;
		}
		int curAreaId = HonamiStoryModel.Instance.CurAreaId;
		Nullable honamiStoryAreaConfig = HonamiStoryConfig.Instance.GetHonamiStoryAreaConfig(curAreaId);
		int num;
		if (!honamiStoryAreaConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			HonamiStoryArea valueOrDefault = honamiStoryAreaConfig.GetValueOrDefault();
			num = valueOrDefault.MainBTId;
		}
		if (num == treeConfigId)
		{
			return EMissionItemView.SecondRow;
		}
		return EMissionItemView.ThirdRow;
	}

	public override void SortShowData(List<IMissionItemViewShowData> showData)
	{
		int? configId = (HonamiStoryModel.Instance.CurTrackTaskData?.GetLevelPlayInfo())?.TreeConfigId;
		showData.Sort((IMissionItemViewShowData a, IMissionItemViewShowData b) =>
		{
			if (a.DataSource != b.DataSource)
			{
				return a.DataSource - b.DataSource;
			}
			return ((a is BehaviorTreeViewShowData { TreeConfigId: var treeConfigId } && treeConfigId == configId) || (b is BehaviorTreeViewShowData { TreeConfigId: var treeConfigId2 } && treeConfigId2 == configId)) ? 1 : (a.ShowPriority - b.ShowPriority);
		});
	}
}
