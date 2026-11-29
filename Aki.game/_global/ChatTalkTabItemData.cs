using System;
using Aki.Config;
using CSharpScript.Game.Module.PhoneMessage;

public class ChatTalkTabItemData
{
	public PhoneMsgShortMsgData? ShortMsgData;

	public string Title = "";

	public bool IsFinish;

	public string UnFinishIconNormal = "";

	public string UnFinishIconSelect = "";

	public Action<int, TogChatTalkItem>? OnClickChatItem;

	public Func<int, bool>? IsSelectedProvider;

	public ChatTalkTabItemData(PhoneMsgShortMsgData msgData)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		ShortMsgData = msgData;
		Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(msgData.ShortMsgId);
		if (phoneMsgConfig.HasValue)
		{
			ShortMessage value = phoneMsgConfig.Value;
			switch ((EChatMsgType)value.FinallPopType)
			{
			case EChatMsgType.Task:
			{
				UnFinishIconSelect = UiResourceConfig.Instance.GetResourcePath("PhoneMsgTaskIconSel");
				UnFinishIconNormal = UiResourceConfig.Instance.GetResourcePath("PhoneMsgTaskIconNml");
				QuestNewModel instance = QuestNewModel.Instance;
				value = phoneMsgConfig.Value;
				if ((int)instance.GetQuestState(value.QuestId) == 3)
				{
					IsFinish = true;
				}
				break;
			}
			case EChatMsgType.Birthday:
				UnFinishIconSelect = UiResourceConfig.Instance.GetResourcePath("PhoneMsgJumpIconSel");
				UnFinishIconNormal = UiResourceConfig.Instance.GetResourcePath("PhoneMsgJumpIconNml");
				if (msgData.IsRead)
				{
					IsFinish = true;
				}
				break;
			case EChatMsgType.Reward:
				UnFinishIconSelect = UiResourceConfig.Instance.GetResourcePath("PhoneMsgRewardIconSel");
				UnFinishIconNormal = UiResourceConfig.Instance.GetResourcePath("PhoneMsgRewardIconNml");
				if (msgData.IsReceived)
				{
					IsFinish = true;
				}
				break;
			default:
				UnFinishIconSelect = UiResourceConfig.Instance.GetResourcePath("PhoneMsgNormalIconSel");
				UnFinishIconNormal = UiResourceConfig.Instance.GetResourcePath("PhoneMsgNormalIconNml");
				if (msgData.IsRead)
				{
					IsFinish = true;
				}
				break;
			}
		}
		(string, string, string)? firstMsgDataByShortMsgId = PhoneMsgModel.Instance.GetFirstMsgDataByShortMsgId(msgData.ShortMsgId);
		if (firstMsgDataByShortMsgId.HasValue)
		{
			Title = firstMsgDataByShortMsgId.Value.Item3;
		}
		else
		{
			Title = "";
		}
	}
}
