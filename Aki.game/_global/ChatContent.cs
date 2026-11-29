using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ChatContent : UiPanelBase
{
	private class EChildType
	{
		public const int PlayerHeadItem = 0;

		public const int ChatText = 1;

		public const int TimeText = 2;

		public const int ExpressionItem = 3;

		public const int ExpressionTexture = 4;

		public const int TextContentItem = 5;

		public const int PlayerNameText = 6;

		public const int PlayerTitleItem = 7;

		public const int ThirdPartyItem = 8;

		public const int ThirdPartyTexture = 9;

		public const int ThirdPartyText = 10;

		public const int PcItem = 11;

		public const int NavItem = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChatContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChatContent chatContent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					chatContent.TitleItem = new PlayerTitleItem();
					chatContent.TitleItem.SkipDestroyActor = true;
					UniTask val = chatContent.TitleItem.CreateThenShowByActorAsync(((UActorComponent)chatContent.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private ChatContentData? ChatContentData;

	private PlayerHeadItem? PlayerHeadItem;

	private PlayerTitleItem? TitleItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((12, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(0);
		PlayerHeadItem = new PlayerHeadItem(((UActorComponent)item).GetOwner());
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		AddEvents();
	}

	protected override void OnBeforeDestroy()
	{
		PlayerHeadItem = null;
		TitleItem?.Destroy();
		RemoveEvents();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.OnChatPlayerInfoChanged, OnChatPlayerInfoChanged);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnChatPlayerInfoChanged, (Delegate)new Action<int>(OnChatPlayerInfoChanged));
	}

	private void OnChatPlayerInfoChanged(int playerId)
	{
		RefreshPlayerTexture();
		RefreshPlayerNameAndTitle();
		PlayerStartAnimation();
	}

	public void Refresh(ChatContentData data)
	{
		ChatContentData = data;
		RefreshPlayerTexture();
		RefreshContent();
		RefreshPlayerNameAndTitle();
		RefreshTimeText();
		RefreshThirdPartyItem();
	}

	private void RefreshPlayerTexture()
	{
		PersonalModel instance = PersonalModel.Instance;
		int num = ((ChatContentData != null) ? ChatContentData.SenderPlayerId : 0);
		PersonalInfoData personalInfoData = instance.GetPersonalInfoData();
		if (personalInfoData != null && personalInfoData.PlayerId == num)
		{
			PlayerHeadItem.RefreshByRoleIdUseCard(instance.GetHeadPhotoId());
			return;
		}
		ChatPlayerData chatPlayerData = ChatModel.Instance.GetChatPlayerData(num);
		if (chatPlayerData != null)
		{
			FriendData friendById = FriendModel.Instance.GetFriendById(num);
			if (friendById != null)
			{
				PlayerHeadItem?.SetIsGray(!friendById.PlayerIsOnline);
			}
			int? num2 = chatPlayerData?.GetPlayerIcon();
			if (num2.HasValue)
			{
				PlayerHeadItem.RefreshByRoleIdUseCard(num2.Value);
			}
			else
			{
				PlayerHeadItem.RefreshByPlayerId(num, useCard: true);
			}
		}
	}

	private void RefreshContent()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(5);
		UUIItem expressionItem = GetItem(3);
		if ((int)ChatContentData.ContentType == 0)
		{
			UUIText? text = GetText(1);
			string content = ChatContentData.Content;
			text.SetText(content, true);
			item.SetUIActive(true);
			expressionItem.SetUIActive(false);
			Log instance = Log.Instance;
			string text2 = "表情:" + ChatContentData.Content;
			UUIItem val = expressionItem;
			(string, object) reference = ("expressionItemActive", (val != null) ? new bool?(val.IsUIActiveSelf()) : ((bool?)null));
			instance.Info((ELogModule)154, (ELogAuthor)5, text2, new ReadOnlySpan<(string, object)>(in reference));
		}
		if ((int)ChatContentData.ContentType != 1)
		{
			return;
		}
		UUITexture texture = GetTexture(4);
		int num = int.Parse(ChatContentData.Content);
		Nullable expressionConfig = ChatConfig.Instance.GetExpressionConfig(num);
		if (!expressionConfig.HasValue)
		{
			Log.Instance.Warn((ELogModule)154, (ELogAuthor)5, "表情表找不到对应的Id", new ReadOnlySpan<(string, object)>(("expressionId", (object)num)));
			item.SetUIActive(false);
			expressionItem.SetUIActive(false);
			return;
		}
		ChatExpression value = expressionConfig.Value;
		string expressionTexturePath = value.ExpressionTexturePath;
		SetTextureByPath(expressionTexturePath, texture, null, (bool result) =>
		{
			expressionItem.SetUIActive(result);
		});
		item.SetUIActive(false);
	}

	private void RefreshThirdPartyItem()
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			string text = ChatContentData.ThirdOnlineId;
			PersonalModel instance = PersonalModel.Instance;
			int senderPlayerId = ChatContentData.SenderPlayerId;
			PersonalInfoData personalInfoData = instance.GetPersonalInfoData();
			string value = null;
			if (personalInfoData != null && personalInfoData.PlayerId == senderPlayerId)
			{
				value = instance.GetThirdUserId();
			}
			else
			{
				FriendData friendById = FriendModel.Instance.GetFriendById(senderPlayerId);
				if (friendById != null)
				{
					value = friendById.GetSdkUserId();
					text = friendById.GetSdkOnlineId();
				}
			}
			bool flag = !string.IsNullOrEmpty(value) || !string.IsNullOrEmpty(text);
			UUITexture? texture = GetTexture(9);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(flag);
			}
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			string thirdPartyLogoTexturePath = UiResourceConfig.Instance.GetThirdPartyLogoTexturePath(ELogoSize.Medium);
			SetTextureByPath(thirdPartyLogoTexturePath, GetTexture(9));
			UUIText? text2 = GetText(10);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(flag);
			}
			UUIItem? item2 = GetItem(11);
			if (item2 != null)
			{
				item2.SetUIActive(!flag);
			}
			if (flag)
			{
				UUIText? text3 = GetText(10);
				if (text3 != null)
				{
					text3.SetText(text, true);
				}
				string thirdPartyTextColor = UiResourceConfig.Instance.GetThirdPartyTextColor(EConsoleColorSet.Set1);
				UUIText? text4 = GetText(10);
				if (text4 != null)
				{
					((UUIItem)text4).SetColor(FColor.FromHex(thirdPartyTextColor));
				}
			}
			else
			{
				UUIText? text5 = GetText(10);
				if (text5 != null)
				{
					text5.SetText("", true);
				}
			}
		}
		else
		{
			UUITexture? texture2 = GetTexture(9);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
			UUIText? text6 = GetText(10);
			if (text6 != null)
			{
				((UUIItem)text6).SetUIActive(false);
			}
			UUIItem? item3 = GetItem(8);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(11);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
	}

	private void RefreshPlayerNameAndTitle()
	{
		int num = ((ChatContentData != null) ? ChatContentData.SenderPlayerId : 0);
		UUIText text = GetText(6);
		EChatRoomType eChatRoomType = ((ChatContentData != null) ? ChatContentData.ChatRoomType : EChatRoomType.None);
		if (eChatRoomType == EChatRoomType.Team || eChatRoomType == EChatRoomType.World)
		{
			PersonalInfoData personalInfoData = PersonalModel.Instance.GetPersonalInfoData();
			if (personalInfoData != null && personalInfoData.PlayerId == num)
			{
				text.SetText(personalInfoData.Name, true);
				TitleItem?.Refresh(personalInfoData.CurPlayerTitleId, personalInfoData.CurPlayerTitleLevel, personalInfoData.Sex);
			}
			else
			{
				FriendData friendById = FriendModel.Instance.GetFriendById(num);
				if (friendById != null)
				{
					string friendRemark = friendById.FriendRemark;
					if (!StringUtils.IsEmpty(friendRemark))
					{
						text.SetText(friendRemark, true);
					}
					else
					{
						text.SetText(friendById.PlayerName, true);
					}
					TitleItem?.Refresh(friendById.PlayerTitleId, friendById.PlayerTitleStarLevel, friendById.PlayerSex);
				}
				else
				{
					ChatPlayerData chatPlayerData = ChatModel.Instance.GetChatPlayerData(num);
					if (chatPlayerData == null)
					{
						((UUIItem)text).SetUIActive(false);
						PlayerTitleItem? titleItem = TitleItem;
						if (titleItem != null)
						{
							titleItem.GetRootItem().SetUIActive(false);
						}
						return;
					}
					text.SetText(chatPlayerData.GetPlayerName(), true);
					TitleItem?.Refresh(chatPlayerData.GetPlayerTitleId(), chatPlayerData.GetPlayerTitleStarLevel(), chatPlayerData.GetSex());
				}
			}
			((UUIItem)text).SetUIActive(true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
			PlayerTitleItem? titleItem2 = TitleItem;
			if (titleItem2 != null)
			{
				titleItem2.GetRootItem().SetUIActive(false);
			}
		}
	}

	private void RefreshTimeText()
	{
		UUIText text = GetText(2);
		double timeStamp = ChatContentData.TimeStamp;
		double lastTimeStamp = ChatContentData.LastTimeStamp;
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (timeStamp - lastTimeStamp < (double)ChatModel.Instance.ShowTimeDifferent && lastTimeStamp != 0.0)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		DateTime dataFromTimeStamp = TimeUtil.Instance.GetDataFromTimeStamp(timeStamp);
		DateTime dataFromTimeStamp2 = TimeUtil.Instance.GetDataFromTimeStamp(serverTime);
		if (dataFromTimeStamp.Year == dataFromTimeStamp2.Year && dataFromTimeStamp.Month == dataFromTimeStamp2.Month && dataFromTimeStamp.Day == dataFromTimeStamp2.Day)
		{
			LguiUtil.Instance.SetLocalText(text, "HourText", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				dataFromTimeStamp.Hour.ToString("D2"),
				dataFromTimeStamp.Minute.ToString("D2")
			}));
			((UUIItem)text).SetUIActive(true);
		}
		else if ((dataFromTimeStamp.Month != dataFromTimeStamp2.Month || dataFromTimeStamp.Day != dataFromTimeStamp2.Day) && dataFromTimeStamp.Year == dataFromTimeStamp2.Year)
		{
			LguiUtil.Instance.SetLocalText(text, "DayText", new _003C_003Ez__ReadOnlyArray<object>(new object[4]
			{
				dataFromTimeStamp.Month.ToString("D2"),
				dataFromTimeStamp.Day.ToString("D2"),
				dataFromTimeStamp.Hour.ToString("D2"),
				dataFromTimeStamp.Minute.ToString("D2")
			}));
			((UUIItem)text).SetUIActive(true);
		}
		else if (dataFromTimeStamp.Year != dataFromTimeStamp2.Year)
		{
			LguiUtil.Instance.SetLocalText(text, "YearText", new _003C_003Ez__ReadOnlyArray<object>(new object[5]
			{
				dataFromTimeStamp.Year.ToString(),
				dataFromTimeStamp.Month.ToString("D2"),
				dataFromTimeStamp.Day.ToString("D2"),
				dataFromTimeStamp.Hour.ToString("D2"),
				dataFromTimeStamp.Minute.ToString("D2")
			}));
			((UUIItem)text).SetUIActive(true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void PlayerStartAnimation()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
	}

	public UUIItem? GetBtnItem()
	{
		if (!Info.Instance.IsInTouch())
		{
			return GetItem(12);
		}
		return null;
	}
}
