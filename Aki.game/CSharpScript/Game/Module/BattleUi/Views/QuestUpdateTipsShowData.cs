namespace CSharpScript.Game.Module.BattleUi.Views;

public class QuestUpdateTipsShowData
{
	public IMissionItemViewShowData MissionViewShowData { get; }

	public bool IsSkipAnim { get; }

	public bool IsNewQuest { get; }

	public int NodeId { get; }

	public int QuestId
	{
		get
		{
			int result = 0;
			if (MissionViewShowData is BehaviorTreeViewShowData behaviorTreeViewShowData)
			{
				result = behaviorTreeViewShowData.TreeConfigId;
			}
			else if (MissionViewShowData is LackResourceQuestViewShowData lackResourceQuestViewShowData)
			{
				result = (int)lackResourceQuestViewShowData.Id;
			}
			return result;
		}
	}

	public QuestUpdateTipsShowData(IMissionItemViewShowData missionViewShowData, bool isSkipAnim, bool isNewQuest, int nodeId)
	{
		MissionViewShowData = missionViewShowData;
		IsSkipAnim = isSkipAnim;
		IsNewQuest = isNewQuest;
		NodeId = nodeId;
	}
}
