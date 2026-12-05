using Aki.TDConfigMgr.Quest;

public class DailyQuest : Quest
{
	public bool TriggerQuestTips;

	public DailyQuest(EQuest type, IQuest questConfig)
		: base(type, questConfig)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	public override void SetUpBehaviorTree(BaseBehaviorTree behaviorTree)
	{
		base.SetUpBehaviorTree(behaviorTree);
		behaviorTree.SetMapMarkResident(bResident: true);
	}
}
