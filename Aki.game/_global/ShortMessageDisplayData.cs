using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.PhoneMessage;

public class ShortMessageDisplayData
{
	public readonly int ShortMsgId;

	public int ChatDialogId;

	public int ChatBgId;

	public int ReadIndex = -1;

	public List<PhoneMsgChatData> ChatDataList = new List<PhoneMsgChatData>();

	public Dictionary<int, int> OptionSelectedMap = new Dictionary<int, int>();

	public bool IsJumpToFirstOption;

	public bool IsReceivedReward;

	public ShowTalk? ShowTalkConfig;

	public Dictionary<int, int> IdToIndexMap = new Dictionary<int, int>();

	public Dictionary<int, float> AudioDurationMap = new Dictionary<int, float>();

	public ShortMessageDisplayData(int shortMsgId)
	{
		ShortMsgId = shortMsgId;
	}

	public bool IsLastOption()
	{
		PhoneMsgChatData phoneMsgChatData = ChatDataList[ChatDataList.Count - 1];
		if (phoneMsgChatData == null)
		{
			return false;
		}
		if (phoneMsgChatData.ContentType != EChatMsgType.TextOption)
		{
			return phoneMsgChatData.ContentType == EChatMsgType.EmojiOption;
		}
		return true;
	}

	public bool IsLastFocusableItem()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		if (IsLastOption())
		{
			return true;
		}
		PhoneMsgChatData phoneMsgChatData = ChatDataList[ChatDataList.Count - 1];
		if (phoneMsgChatData == null)
		{
			return false;
		}
		if (phoneMsgChatData.ContentType == EChatMsgType.Task)
		{
			return (int)QuestNewModel.Instance.GetQuestState(phoneMsgChatData.QuestId) == 2;
		}
		if (phoneMsgChatData.ContentType != EChatMsgType.Birthday && phoneMsgChatData.ContentType != EChatMsgType.Reward && phoneMsgChatData.ContentType != EChatMsgType.Activity && phoneMsgChatData.ContentType != EChatMsgType.ActivityMainView)
		{
			return phoneMsgChatData.ContentType == EChatMsgType.ActivityMainViewByController;
		}
		return true;
	}

	public bool IsFinished()
	{
		if (IsAllChatRead())
		{
			return !IsLastOption();
		}
		return false;
	}

	public bool IsAllChatRead()
	{
		return ReadIndex >= ChatDataList.Count - 1;
	}

	public void InitTalkItemData(ShowTalk config)
	{
		ShowTalkConfig = config;
		List<ITalkItem> talkItems = config.TalkItems;
		for (int i = 0; i < talkItems.Count; i++)
		{
			ITalkItem val = talkItems[i];
			IdToIndexMap[val.Id] = i;
		}
	}
}
