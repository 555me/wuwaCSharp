using System;
using Aki.Config;
using UnrealEngine;

public class ChatNoticeComponent
{
	private bool IsShown;

	private readonly LevelSequencePlayer? SequencePlayer;

	private readonly UUIItem InfoItem;

	private readonly UUIText InfoText;

	public ChatNoticeComponent(UUIItem rootItem, UUIItem infoItem, UUIText infoText)
	{
		InfoItem = infoItem;
		InfoText = infoText;
		SequencePlayer = new LevelSequencePlayer(rootItem);
	}

	public void HandlePushChatRowData(ChatRowData chatRowData)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Invalid comparison between Unknown and I4
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		int value = chatRowData.TargetPlayerId.Value;
		if (FriendModel.Instance.HasBlockedPlayer(value) || !chatRowData.IsVisible)
		{
			return;
		}
		bool flag = chatRowData.ContentChatRoomType == EChatRoomType.Private;
		string text = chatRowData.SenderPlayerName;
		if (flag)
		{
			FriendData friendById = FriendModel.Instance.GetFriendById(value);
			if (friendById != null)
			{
				text = friendById.PlayerName;
			}
		}
		if (!IsShown)
		{
			InfoItem.SetUIActive(true);
			SequencePlayer.PlayLevelSequenceByName("NoticeIn");
			IsShown = true;
		}
		SequencePlayer.PlayLevelSequenceByName("NewMassageIn");
		UUIText infoText = InfoText;
		bool flag2 = PlayerInfoModel.Instance.GetId() == chatRowData.SenderPlayerId;
		string textStringId = null;
		string text2 = chatRowData.Content;
		if ((int)chatRowData.ContentType == 0)
		{
			if (flag)
			{
				textStringId = (flag2 ? "Text_TalkToFriend_Text" : "Text_FriendTalkToMe_Text");
			}
			else
			{
				textStringId = "Text_TeamTalk_Text";
			}
		}
		else if ((int)chatRowData.ContentType == 1)
		{
			int num = int.Parse(chatRowData.Content);
			Nullable expressionConfig = ChatConfig.Instance.GetExpressionConfig(num);
			if (!expressionConfig.HasValue)
			{
				Log.Instance.Warn((ELogModule)45, (ELogAuthor)108, "[ChatNoticeComponent] 表情缺少配置", new ReadOnlySpan<(string, object)>(("表情Id", (object)num)));
				return;
			}
			LguiUtil instance = LguiUtil.Instance;
			ChatExpression value2 = expressionConfig.Value;
			instance.SetLocalTextNew(infoText, value2.Name);
			text2 = infoText.GetText();
			if (flag)
			{
				textStringId = (flag2 ? "Text_TalkToFriend_Text_Match" : "Text_FriendTalkToMe_Text_Match");
			}
			else
			{
				textStringId = "Text_TeamTalk_Text_Match";
			}
		}
		LguiUtil.Instance.SetLocalTextNew(infoText, textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { text, text2 }));
	}

	public void Destroy()
	{
		SequencePlayer.Clear();
	}
}
