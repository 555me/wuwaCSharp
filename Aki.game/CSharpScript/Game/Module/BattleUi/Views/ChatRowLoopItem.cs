using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ChatRowLoopItem : GridProxyAbstract<ChatRowData>
{
	private enum EChildType
	{
		HorizontalLayout,
		PrivateTagBg,
		TeamTagBg,
		TagText,
		ChatText
	}

	private ChatRowData? ChatRowData;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ChatRowData chatRowData, bool isSelected, int gridIndex)
	{
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Invalid comparison between Unknown and I4
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		ChatRowData = chatRowData;
		UUIText text = GetText(4);
		UUISprite sprite = GetSprite(1);
		UUISprite sprite2 = GetSprite(2);
		UUIText text2 = GetText(3);
		FriendModel instance = FriendModel.Instance;
		int? id = PlayerInfoModel.Instance.GetId();
		int senderPlayerId = chatRowData.SenderPlayerId;
		int? targetPlayerId = chatRowData.TargetPlayerId;
		string content = chatRowData.Content;
		string playerName;
		if (chatRowData.ContentChatRoomType == EChatRoomType.Private)
		{
			if (!targetPlayerId.HasValue)
			{
				return;
			}
			FriendData friendById = instance.GetFriendById(targetPlayerId.Value);
			if (friendById == null)
			{
				return;
			}
			playerName = friendById.PlayerName;
			playerName = "<color=#e5d5a1>[" + playerName + "]</color>";
			LguiUtil.Instance.SetLocalTextNew(text2, "Text_FriendTag_Text");
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(false);
			}
		}
		else
		{
			int? value = chatRowData.SenderPlayerNumber ?? OnlineModel.Instance.GetCurrentTeamListById(senderPlayerId)?.PlayerNumber;
			string value2 = (value.HasValue ? $"[{value}P]" : "");
			playerName = chatRowData.SenderPlayerName;
			playerName = $"<color=#aadcef>{value2}[{playerName}]</color>";
			LguiUtil.Instance.SetLocalTextNew(text2, "Text_TeamTag_Text");
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(true);
			}
		}
		if ((int)chatRowData.ContentType == 0)
		{
			if (chatRowData.ContentChatRoomType == EChatRoomType.Private)
			{
				LguiUtil.Instance.SetLocalTextNew(text, (id == senderPlayerId) ? "Text_TalkToFriendWithOutTag_Text" : "Text_FriendTalkToMeExpressionWithOutTag_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { playerName, content }));
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, "Text_TeamTalkWithoutTag_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { playerName, content }));
			}
			((UUIItem)text).SetUIActive(true);
			text.bBestFit = false;
		}
		if ((int)chatRowData.ContentType != 1)
		{
			return;
		}
		int expressionId = int.Parse(chatRowData.Content);
		Nullable expressionConfig = ChatConfig.Instance.GetExpressionConfig(expressionId);
		string text3 = string.Empty;
		if (expressionConfig.HasValue)
		{
			ChatExpression value3 = expressionConfig.Value;
			string expressionTexturePath = value3.ExpressionTexturePath;
			if (expressionTexturePath == null)
			{
				return;
			}
			text3 = "<texture=" + expressionTexturePath + ",0.3/>";
		}
		if (chatRowData.ContentChatRoomType == EChatRoomType.Private)
		{
			LguiUtil.Instance.SetLocalTextNew(text, (id == senderPlayerId) ? "Text_TalkToFriendWithOutTag_Text" : "Text_FriendTalkToMeExpressionWithOutTag_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { playerName, text3 }));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "Text_TeamTalkWithoutTag_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { playerName, text3 }));
		}
		((UUIItem)text).SetUIActive(true);
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(0);
		if (horizontalLayout != null)
		{
			horizontalLayout.SetAlign((ELGUILayoutAlignmentType)6);
		}
	}

	public ChatRowData? GetChatRowData()
	{
		return ChatRowData;
	}
}
