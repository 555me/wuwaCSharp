using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.RecallQuest.Model.RecallQuest;

public static class QuestTypeDefine
{
	public static Quest? CreateQuestObj(IQuest questConfig)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected I4, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		if (questConfig == null)
		{
			return null;
		}
		Quest quest = null;
		EQuest type = questConfig.Type;
		switch (type - 1)
		{
		default:
			if ((int)type == 100)
			{
				return new TestQuest((EQuest)100, questConfig);
			}
			break;
		case 0:
			return new MainQuest((EQuest)1, questConfig);
		case 1:
			return new BranchQuest((EQuest)2, questConfig);
		case 2:
			return new RoleQuest((EQuest)3, questConfig);
		case 6:
			return new GuideQuest((EQuest)7, questConfig);
		case 3:
			return new DailyQuest((EQuest)4, questConfig);
		case 8:
			return new PoiQuest((EQuest)9, questConfig);
		case 9:
			return new ActivityQuest((EQuest)10, questConfig);
		case 10:
			return new HiddenQuest((EQuest)11, questConfig);
		case 11:
			return new DangoActivityQuest((EQuest)12, questConfig);
		case 13:
			return new SpringFestivalInvitationQuest((EQuest)14, questConfig);
		case 14:
			return new RecallQuest((EQuest)15, questConfig);
		case 15:
			return new LinkageQuest((EQuest)16, questConfig);
		case 4:
		case 5:
		case 7:
		case 12:
			break;
		}
		return new Quest(questConfig.Type, questConfig);
	}
}
