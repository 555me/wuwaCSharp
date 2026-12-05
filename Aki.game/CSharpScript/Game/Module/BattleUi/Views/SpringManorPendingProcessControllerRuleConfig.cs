using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpringManorPendingProcessControllerRuleConfig : PendingProcessControllerRuleConfigBase
{
	public override bool IsActive()
	{
		return SpringManorModel.Instance.CheckInInstance();
	}

	public override bool PendingProgressExCheck(TPendingProcess process)
	{
		SpringManorModel instance = SpringManorModel.Instance;
		if (!(process is MissionItemViewStartTrackProcess missionItemViewStartTrackProcess))
		{
			if (!(process is MissionItemViewRefreshProcess missionItemViewRefreshProcess))
			{
				if (process is ShowQuestUpdateTipsProcess showQuestUpdateTipsProcess)
				{
					return instance.IsMainQuest(showQuestUpdateTipsProcess.Info.QuestId);
				}
				return true;
			}
			if (!(missionItemViewRefreshProcess.ShowData is BehaviorTreeViewShowData behaviorTreeViewShowData))
			{
				return false;
			}
			EMissionItemView? eMissionItemView = BattleUiModel.Instance.CheckMissionViewItem(missionItemViewRefreshProcess.ShowData, ETreeTextExpressReason.None);
			if (eMissionItemView.HasValue || eMissionItemView == EMissionItemView.ThirdRow)
			{
				return true;
			}
			return instance.IsActivityQuest(behaviorTreeViewShowData.TreeConfigId);
		}
		if (!(missionItemViewStartTrackProcess.ShowData is BehaviorTreeViewShowData behaviorTreeViewShowData2))
		{
			return false;
		}
		EMissionItemView? eMissionItemView2 = BattleUiModel.Instance.CheckMissionViewItem(behaviorTreeViewShowData2, missionItemViewStartTrackProcess.Reason);
		if (eMissionItemView2.HasValue || eMissionItemView2 == EMissionItemView.ThirdRow)
		{
			return true;
		}
		return instance.IsActivityQuest(behaviorTreeViewShowData2.TreeConfigId);
	}
}
