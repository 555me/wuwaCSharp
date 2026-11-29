using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.PhoneMessage;

public class PhoneMsgChatData
{
	public EPhoneMsgContentType ChatContentType = EPhoneMsgContentType.Tips;

	public EChatMsgType ContentType;

	public int SpeakerIcon;

	public string SpeakerHeadIconPath = "";

	public string SpeakerName = "";

	public int ChatDialogId;

	public ITalkItem? TalkItem;

	public string ContentStr = "";

	public int ContentNum;

	public bool IsSendError;

	public bool IsFinish;

	public int QuestId;

	public int BirthdayCardItemId;

	public int DropId;

	public int ActivityId;

	public bool IsGroupChat;

	public int VoiceEventHash;

	public float VoiceDuration;

	public Nullable PushCondition;

	public bool IsAutoPlay;

	public int ScrollWaitTime;

	public EPhoneMsgScrollWaitTimeType ScrollWaitTimeType;

	public int ShortMessageId;

	public int ChatPartnerId;

	public long UnLockTime;

	public bool IsVoicePlayed
	{
		get
		{
			if (ContentType != EChatMsgType.Voice || VoiceEventHash == 0)
			{
				return false;
			}
			return PhoneMsgModel.Instance.TryGetVoiceRedDot(VoiceEventHash);
		}
	}

	public PhoneMsgChatData(EPhoneMsgContentType chatContentType)
	{
		ChatContentType = chatContentType;
	}

	public void SetScrollWaitTime(int time)
	{
		if (time > 0)
		{
			ScrollWaitTimeType = EPhoneMsgScrollWaitTimeType.LoadConfig;
			ScrollWaitTime = time;
			return;
		}
		if (ContentStr.Length > 0)
		{
			int length = ContentStr.Length;
			foreach (PhoneMsgInputTimeData msgInputTime in PhoneMsgModel.Instance.MsgInputTimeList)
			{
				int delayTime = msgInputTime.GetDelayTime(length);
				if (delayTime >= 0)
				{
					ScrollWaitTimeType = EPhoneMsgScrollWaitTimeType.AutoGenByChatNum;
					ScrollWaitTime = delayTime;
					return;
				}
			}
		}
		ScrollWaitTimeType = EPhoneMsgScrollWaitTimeType.FinalTime;
		ScrollWaitTime = 1000;
	}
}
