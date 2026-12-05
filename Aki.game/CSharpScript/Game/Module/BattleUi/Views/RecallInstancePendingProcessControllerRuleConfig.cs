using CSharpScript.Game.Module.RecallQuest.Model;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class RecallInstancePendingProcessControllerRuleConfig : PendingProcessControllerRuleConfigBase
{
	public override bool IsActive()
	{
		return RecallQuestModel.Instance.IsInRecallInstance();
	}

	public override bool PendingProgressExCheck(TPendingProcess process)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		if (!(process is MissionItemViewRefreshProcess missionItemViewRefreshProcess))
		{
			if (!(process is MissionItemViewStartTrackProcess missionItemViewStartTrackProcess))
			{
				if (process is ShowQuestUpdateTipsProcess showQuestUpdateTipsProcess)
				{
					int questId = showQuestUpdateTipsProcess.Info.QuestId;
					Quest quest = QuestNewModel.Instance.GetQuest(questId);
					if (quest == null)
					{
						return false;
					}
					if ((int)quest.Type != 15)
					{
						return false;
					}
					return true;
				}
				return true;
			}
			if (missionItemViewStartTrackProcess.ShowData is BehaviorTreeViewShowData behaviorTreeViewShowData && (int)behaviorTreeViewShowData.BtType == 1)
			{
				return false;
			}
			return true;
		}
		if (missionItemViewRefreshProcess.ShowData is BehaviorTreeViewShowData behaviorTreeViewShowData2 && (int)behaviorTreeViewShowData2.BtType == 1)
		{
			return false;
		}
		return true;
	}
}
