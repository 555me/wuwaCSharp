using Aki.Protocol;

namespace CSharpScript.Game.Module.RecallQuest;

public static class RecallQuestDefine
{
	public static ERecallQuestStatus ToStatus(int protoStatus)
	{
		return (ERecallQuestStatus)protoStatus;
	}

	public static QuestState ToProtoQuestState(ERecallQuestStatus status)
	{
		return (QuestState)status;
	}

	public static EQuestStatusUpdateReason ToQuestUpdateReason(ERecallStatusUpdateReason reason)
	{
		return (EQuestStatusUpdateReason)reason;
	}

	public static bool IsFinish(int state)
	{
		return state == 3;
	}
}
