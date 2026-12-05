using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuickChatView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EChildType
	{
		public const int QuickChatPanelItem = 0;

		public const int CloseQuickChatButton = 1;

		public const int QuickChatContentItem = 2;

		public const int SourceQuickChatItem = 3;
	}

	public int ChatInputMaxNum;

	private readonly List<QuickChatText> QuickChatTextList = new List<QuickChatText>();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickCloseQuickChatButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		ChatInputMaxNum = ConfigCommonParamById.GetIntConfig("chat_character").Value;
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
		}
		CreateAllQuackChatText();
	}

	private void CreateAllQuackChatText()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<QuickChat> allQuickChatConfigList = ChatConfig.Instance.GetAllQuickChatConfigList();
		if (allQuickChatConfigList == null)
		{
			return;
		}
		UUIItem item = GetItem(3);
		UUIItem item2 = GetItem(2);
		AActor owner = ((UActorComponent)item).GetOwner();
		foreach (QuickChat item3 in allQuickChatConfigList)
		{
			QuickChat current = item3;
			QuickChatText quickChatText = new QuickChatText(LguiUtil.Instance.DuplicateActor(owner, (USceneComponent?)(object)item2));
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(current.QuickChatContent, (string)null);
			quickChatText.Refresh(localTextNew);
			quickChatText.BindOnClicked(OnQuickChatTextClicked);
			quickChatText.SetActive(visibility: true);
			QuickChatTextList.Add(quickChatText);
		}
		item.SetUIActive(false);
	}

	private void OnQuickChatTextClicked(string quickChatString)
	{
		ChatRoom joinedChatRoom = ChatModel.Instance.GetJoinedChatRoom();
		if (joinedChatRoom == null)
		{
			Log.Instance.Warn((ELogModule)151, (ELogAuthor)5, "当前没有加入任何一个聊天室", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (joinedChatRoom is PrivateChatRoom privateChatRoom)
		{
			int targetPlayerId = privateChatRoom.GetTargetPlayerId();
			if (targetPlayerId == 0)
			{
				Log.Instance.Warn((ELogModule)151, (ELogAuthor)5, "私聊对象玩家Id不存在", new ReadOnlySpan<(string, object)>(("targetPlayerId", (object)targetPlayerId)));
				return;
			}
		}
		PrivateChatRequest(quickChatString, (ChatContentType)0);
		CloseMe();
	}

	private void PrivateChatRequest(string text, ChatContentType chatContentType)
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (StringUtils.IsEmpty(text))
		{
			ScrollingTipsController.Instance.ShowTipsById("InputChatContent");
			return;
		}
		if (text.Length > ChatInputMaxNum)
		{
			ScrollingTipsController.Instance.ShowTipsById("ReachInputMaxNum", ChatInputMaxNum);
			return;
		}
		ChatRoom joinedChatRoom = ChatModel.Instance.GetJoinedChatRoom();
		if (joinedChatRoom == null)
		{
			Log.Instance.Warn((ELogModule)151, (ELogAuthor)5, "当前没有加入任何一个聊天室", default(ReadOnlySpan<(string, object)>));
			return;
		}
		double lastTimeStamp = joinedChatRoom.GetLastTimeStamp();
		if (TimeUtil.Instance.GetServerTime() - lastTimeStamp < (double)(joinedChatRoom.ChatCd / TimeUtil.Instance.InverseMillisecond))
		{
			GenericPromptController.Instance.ShowPromptByCode("ChatCdText");
		}
		else if (joinedChatRoom is PrivateChatRoom privateChatRoom)
		{
			int targetPlayerId = privateChatRoom.GetTargetPlayerId();
			if (targetPlayerId == 0)
			{
				Log.Instance.Warn((ELogModule)151, (ELogAuthor)5, "私聊对象玩家Id不存在", new ReadOnlySpan<(string, object)>(("targetPlayerId", (object)targetPlayerId)));
			}
			else if (FriendModel.Instance.HasBlockedPlayer(targetPlayerId))
			{
				ScrollingTipsController.Instance.ShowTipsById("ChatRefuseText");
			}
			else
			{
				ChatController.Instance.PrivateChatRequest(chatContentType, text, targetPlayerId);
			}
		}
		else if (joinedChatRoom is TeamChatRoom)
		{
			ChatController.Instance.ChannelChatRequest(chatContentType, text, (SubChatChannelType)1);
		}
		else if (joinedChatRoom is WorldChatRoom)
		{
			ChatController.Instance.ChannelChatRequest(chatContentType, text, (SubChatChannelType)0);
		}
	}

	private void OnClickCloseQuickChatButton()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		DestroyAllQuackChatText();
	}

	private void DestroyAllQuackChatText()
	{
		foreach (QuickChatText quickChatText in QuickChatTextList)
		{
			quickChatText.Destroy();
		}
	}
}
