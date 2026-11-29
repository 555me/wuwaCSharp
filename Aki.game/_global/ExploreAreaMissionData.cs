using System;
using Aki.Config;
using Aki.TDConfigMgr.Quest;

public class ExploreAreaMissionData
{
	public readonly int AreaId;

	public readonly int QuestId;

	public readonly string? QuestNameId;

	public readonly Nullable QuestStatus;

	public Nullable QuestType;

	public ExploreAreaMissionData(AreaTaskExplore config)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		AreaId = config.Area;
		QuestId = config.Id;
		QuestNewModel instance = QuestNewModel.Instance;
		IQuest questConfig = instance.GetQuestConfig(QuestId);
		QuestStatus = instance.GetQuestState(QuestId);
		QuestNameId = ((questConfig != null) ? questConfig.TidName : null);
		QuestType = ((questConfig != null) ? new Nullable(questConfig.Type) : ((Nullable)null));
	}

	public bool IsQuestVisible()
	{
		return QuestNewModel.Instance.GetQuest(QuestId)?.CanShowInUiPanel() ?? false;
	}

	public bool IsBranchQuest()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		return (int)QuestType.GetValueOrDefault() == 2;
	}
}
