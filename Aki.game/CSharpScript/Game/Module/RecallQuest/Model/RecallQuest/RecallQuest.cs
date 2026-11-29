using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.Module.RecallQuest.Model.RecallQuest;

public class RecallQuest : Quest
{
	public readonly IQuest? SourceQuest;

	public RecallQuest(EQuest questType, IQuest questConfig)
		: base(questType, questConfig)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		IQuestRecallConfig recallConfig = questConfig.RecallConfig;
		SourceQuest = QuestNewModel.Instance.GetQuestConfig((recallConfig != null) ? ((IRecallConfig)recallConfig).RecallId : 0);
	}

	protected override void OnQuestToProgress()
	{
		RecallQuestController.Instance.ClearAcceptQuestTrack(Id);
		base.OnQuestToProgress();
	}

	protected override bool CanShowInRecall()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		IQuest? sourceQuest = SourceQuest;
		if (sourceQuest != null && (int)sourceQuest.Type == 11)
		{
			return false;
		}
		return true;
	}
}
