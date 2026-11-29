using Aki.TDConfigMgr.Quest;

public class MainQuest : Quest
{
	public MainQuest(EQuest type, IQuest questConfig)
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
