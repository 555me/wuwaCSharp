using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;

[Model(0)]
public class ChatModel : ModelBase
{
	private readonly Dictionary<int, ChatPlayerData> ChatPlayerDataMap = new Dictionary<int, ChatPlayerData>();

	private List<ChatRowData> ChatRowDataList = new List<ChatRowData>();

	private int ChatRowDataUniqueId;

	private readonly Dictionary<int, PrivateChatRoom> PrivateChatRoomMap = new Dictionary<int, PrivateChatRoom>();

	private TeamChatRoom? TeamChatRoom;

	private WorldChatRoom? WorldChatRoom;

	private ChatRoom? CurrentChatRoom;

	private readonly List<int> MutePlayerIdList = new List<int>();

	public bool IsOpenedChatView;

	public int ShowTimeDifferent;

	private static ChatModel? _Instance;

	public static ChatModel Instance => _Instance;

	protected override bool OnInit()
	{
		ShowTimeDifferent = ConfigCommonParamById.GetIntConfig("ShowTimeDifferent").Value;
		return true;
	}

	protected override bool OnClear()
	{
		foreach (PrivateChatRoom value in PrivateChatRoomMap.Values)
		{
			value.Reset();
		}
		PrivateChatRoomMap.Clear();
		ChatRowDataList.Clear();
		MutePlayerIdList.Clear();
		CurrentChatRoom = null;
		ClearChatPlayerData();
		return true;
	}

	public ChatPlayerData AddChatPlayerData(int playerId)
	{
		ChatPlayerData chatPlayerData = new ChatPlayerData(playerId);
		ChatPlayerDataMap[playerId] = chatPlayerData;
		return chatPlayerData;
	}

	public ChatPlayerData? GetChatPlayerData(int playerId)
	{
		ChatPlayerDataMap.TryGetValue(playerId, out ChatPlayerData value);
		return value;
	}

	public void RefreshChatPlayerData(int playerId, int? playerIcon = null, string? playerName = null, int? playerTitleId = null, int? playerTitleExParam = null)
	{
		ChatPlayerData chatPlayerData = GetChatPlayerData(playerId);
		if (chatPlayerData == null)
		{
			chatPlayerData = AddChatPlayerData(playerId);
		}
		int playerIcon2 = chatPlayerData.GetPlayerIcon();
		string playerName2 = chatPlayerData.GetPlayerName();
		PersonalModel instance = PersonalModel.Instance;
		PersonalInfoData personalInfoData = instance.GetPersonalInfoData();
		if (personalInfoData != null && personalInfoData.PlayerId == playerId)
		{
			chatPlayerData.SetPlayerIcon(instance.GetHeadPhotoId());
			chatPlayerData.SetPlayerName(personalInfoData.Name);
		}
		else
		{
			chatPlayerData.SetPlayerIcon(playerIcon);
			chatPlayerData.SetPlayerName(playerName);
			chatPlayerData.SetPlayerTitleId(playerTitleId);
			chatPlayerData.SetPlayerTitleExParam(playerTitleExParam);
		}
		if (playerIcon2 != playerIcon || playerName2 != playerName)
		{
			EventSystem.Instance.Emit(EEventName.OnChatPlayerInfoChanged, playerId);
		}
	}

	public void ClearChatPlayerData()
	{
		ChatPlayerDataMap.Clear();
	}

	public void AddChatContent(ChatRoom chatRoom, string contentUniqueId, int senderPlayerId, string chatContentText, ChatContentType chatContentType, ChatChannelNoticeType noticeType, bool isOfflineMassage, double timeStamp, double lastTimeStamp, string? senderPlayerName = null, int? senderPlayerIcon = null, string? thirdOnlineId = null, string? thirdAvoidId = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		ChatContentData p = chatRoom.AddChatContent(contentUniqueId, senderPlayerId, chatContentText, chatContentType, noticeType, isOfflineMassage, timeStamp, lastTimeStamp, senderPlayerName, senderPlayerIcon, thirdOnlineId, thirdAvoidId);
		int value = 0;
		EChatRoomType contentChatRoomType = EChatRoomType.None;
		if (chatRoom is PrivateChatRoom privateChatRoom)
		{
			value = privateChatRoom.GetTargetPlayerId();
			contentChatRoomType = EChatRoomType.Private;
		}
		else if (chatRoom is TeamChatRoom)
		{
			contentChatRoomType = EChatRoomType.Team;
		}
		else if (chatRoom is WorldChatRoom)
		{
			contentChatRoomType = EChatRoomType.World;
		}
		if (senderPlayerId != PlayerInfoModel.Instance.GetId())
		{
			SetChatRoomRedDot(chatRoom, bVisible: true);
		}
		if ((int)noticeType == 0)
		{
			AddChatRowData(senderPlayerId, chatContentText, chatContentType, isOfflineMassage: false, contentChatRoomType, timeStamp, value, senderPlayerName, senderPlayerIcon);
		}
		ClearAllCreateTime();
		EventSystem.Instance.Emit(EEventName.OnAddChatContent, chatRoom, p);
		EventSystem.Instance.Emit(EEventName.OnRefreshChatRedDot);
	}

	private void ClearAllCreateTime()
	{
		foreach (PrivateChatRoom value in PrivateChatRoomMap.Values)
		{
			value.ClearCreateTime();
		}
	}

	public void RequestPrivateRoomLocalHistory(PrivateChatRoom chatRoom)
	{
		int uniqueId = chatRoom.GetUniqueId();
		string earliestHistoryContentUniqueId = chatRoom.GetEarliestHistoryContentUniqueId();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("chatUniqueId", uniqueId);
		buffer[1] = ("fromContentUniqueId", earliestHistoryContentUniqueId);
		instance.Info((ELogModule)154, (ELogAuthor)5, "===目前暂时屏蔽聊天本地缓存的请求===", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void AddChatRowData(int senderPlayerId, string chatContentText, ChatContentType chatContentType, bool isOfflineMassage, EChatRoomType contentChatRoomType, double timeStamp, int? targetPlayerId = null, string? senderPlayerName = null, int? senderPlayerIcon = null, bool bCheckLength = true)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		PushChatRowData(senderPlayerId, chatContentText, chatContentType, isOfflineMassage, contentChatRoomType, timeStamp, targetPlayerId, senderPlayerName, senderPlayerIcon);
		if (bCheckLength && ChatRowDataList.Count > 10)
		{
			ShiftChatRowData();
		}
	}

	public void SortChatRowData()
	{
		ChatRowDataList.Sort((ChatRowData a, ChatRowData b) => (int)(a.TimeStamp - b.TimeStamp));
	}

	public void ClampChatRowDataListLength()
	{
		int count = ChatRowDataList.Count;
		if (count > 10)
		{
			int num = Math.Max(count - 10, 0);
			List<ChatRowData> list = new List<ChatRowData>(count - num);
			for (int i = num; i < ChatRowDataList.Count; i++)
			{
				list.Add(ChatRowDataList[i]);
			}
			ChatRowDataList = list;
		}
	}

	public void DeletePrivateChat(int playerId)
	{
		Log.Instance.Info((ELogModule)154, (ELogAuthor)5, "[ChatDebug]删除主界面聊天数据", new ReadOnlySpan<(string, object)>(("playerId", (object)playerId)));
		for (int i = 0; i < ChatRowDataList.Count; i++)
		{
			if (ChatRowDataList[i].TargetPlayerId == playerId)
			{
				ChatRowDataList.RemoveAt(i);
				i--;
			}
		}
	}

	public void DeleteTeamChat()
	{
		Log.Instance.Info((ELogModule)154, (ELogAuthor)5, "[ChatDebug]删除主界面队伍聊天数据", default(ReadOnlySpan<(string, object)>));
		for (int i = 0; i < ChatRowDataList.Count; i++)
		{
			ChatRowData chatRowData = ChatRowDataList[i];
			if (chatRowData.ContentChatRoomType == EChatRoomType.Team || chatRowData.ContentChatRoomType == EChatRoomType.World)
			{
				ChatRowDataList.RemoveAt(i);
				i--;
			}
		}
	}

	public void SetTeamChatRowDataVisible(bool bVisible)
	{
		foreach (ChatRowData chatRowData in ChatRowDataList)
		{
			EChatRoomType contentChatRoomType = chatRowData.ContentChatRoomType;
			if (contentChatRoomType == EChatRoomType.Team || contentChatRoomType == EChatRoomType.World)
			{
				chatRowData.IsVisible = bVisible;
			}
		}
	}

	private void PushChatRowData(int senderPlayerId, string chatContentText, ChatContentType chatContentType, bool isOfflineMassage, EChatRoomType contentChatRoomType, double timeStamp, int? targetPlayerId = null, string? senderPlayerName = null, int? senderPlayerIcon = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		int? senderPlayerNumber = OnlineModel.Instance.GetCurrentTeamListById(senderPlayerId)?.PlayerNumber;
		ChatRowData chatRowData = new ChatRowData(ChatRowDataUniqueId++, senderPlayerId, chatContentText, chatContentType, isOfflineMassage, contentChatRoomType, timeStamp, targetPlayerId, senderPlayerName, senderPlayerIcon, senderPlayerNumber);
		ChatRowDataList.Add(chatRowData);
		EventSystem.Instance.Emit(EEventName.OnPushChatRowData, chatRowData);
	}

	public void ClearChatRowData()
	{
		ChatRowDataList.Clear();
	}

	public void RemoveChatRowDataByChatRoomType(params EChatRoomType[] chatRoomType)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("chatRoomType", chatRoomType);
		buffer[1] = ("chatRowDataListLength", ChatRowDataList.Count);
		instance.Info((ELogModule)154, (ELogAuthor)5, "[ChatDebug]删除主界面聊天数据---开始", (ReadOnlySpan<(string, object)>)buffer);
		List<int> list = new List<int>();
		for (int i = 0; i < ChatRowDataList.Count; i++)
		{
			ChatRowData chatRowData = ChatRowDataList[i];
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Content", chatRowData.Content);
			buffer2[1] = ("TimeStamp", chatRowData.TimeStamp);
			instance2.Info((ELogModule)154, (ELogAuthor)5, "[ChatDebug]删除主界面聊天数据---打印当前聊天记录", (ReadOnlySpan<(string, object)>)buffer2);
			if (Array.IndexOf(chatRoomType, chatRowData.ContentChatRoomType) >= 0)
			{
				list.Add(i);
			}
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			ChatRowDataList.RemoveAt(list[num]);
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("removeIndexList", list);
		buffer3[1] = ("chatRowDataListLength", ChatRowDataList.Count);
		instance3.Info((ELogModule)154, (ELogAuthor)5, "[ChatDebug]删除主界面聊天数据---结束", (ReadOnlySpan<(string, object)>)buffer3);
	}

	private void ShiftChatRowData()
	{
		ChatRowData p = ChatRowDataList[0];
		ChatRowDataList.RemoveAt(0);
		EventSystem.Instance.Emit(EEventName.OnPopChatRowData, p);
	}

	public IReadOnlyList<ChatRowData> GetChatRowDataList()
	{
		return ChatRowDataList;
	}

	public bool HasOfflineMassage()
	{
		foreach (ChatRowData chatRowData in ChatRowDataList)
		{
			if (chatRowData.IsOfflineMassage)
			{
				return true;
			}
		}
		return false;
	}

	public void AddPrivateHistoryChatContent(PrivateChatRoom chatRoom, List<ChatContentProto> chatContents)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		List<IChatHistory> list = new List<IChatHistory>();
		foreach (ChatContentProto chatContent in chatContents)
		{
			int senderUID = chatContent.SenderUID;
			ChatHistory item = new ChatHistory
			{
				UtcTime = chatContent.UTCTime,
				MsgId = chatContent.MsgId,
				SenderUid = senderUID,
				Content = chatContent.Content,
				ChatContentType = chatContent.ChatContentType,
				OfflineMsg = chatContent.OfflineMsg
			};
			list.Add(item);
			FriendData friendData = FriendModel.Instance?.GetFriendById(senderUID);
			if (friendData != null)
			{
				RefreshChatPlayerData(senderUID, friendData.PlayerHeadPhoto, friendData.PlayerName, friendData.PlayerTitleId, friendData.PlayerTitleStarLevel);
			}
		}
		chatRoom.AddHistoryChatContent(list);
		chatRoom.Open();
		EventSystem.Instance.Emit(EEventName.OnAddHistoryChatContentCompleted, (ChatRoom)chatRoom);
	}

	public void AddTeamHistoryChatContent(TeamChatRoomBase chatRoom, IEnumerable<ChannelChatMessageInfo> chatContents)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		List<IChatHistory> list = new List<IChatHistory>();
		foreach (ChannelChatMessageInfo chatContent in chatContents)
		{
			ChatHistory item = new ChatHistory
			{
				SenderPlayerId = chatContent.SenderId,
				SenderPlayerName = chatContent.SenderName,
				UtcTime = chatContent.SendTime,
				SenderIcon = chatContent.SenderIcon,
				Content = chatContent.Content,
				ChatContentType = chatContent.ChatContentType,
				NoticeType = chatContent.NoticeType
			};
			list.Add(item);
		}
		chatRoom.AddHistoryChatContent(list);
		chatRoom.Open();
		EventSystem.Instance.Emit(EEventName.OnAddHistoryChatContentCompleted, (ChatRoom)chatRoom);
	}

	public void JoinChatRoom(ChatRoom chatRoom)
	{
		SetChatRoomRedDot(chatRoom, bVisible: false);
		Log.Instance.Info((ELogModule)154, (ELogAuthor)5, " 加入聊天室", new ReadOnlySpan<(string, object)>(("UniqueId", (object)chatRoom.GetUniqueId())));
		if (chatRoom.GetIsOpen())
		{
			CurrentChatRoom = chatRoom;
			EventSystem.Instance.Emit(EEventName.OnJoinChatRoom, chatRoom);
		}
		else if (chatRoom is PrivateChatRoom privateChatRoom)
		{
			if (!privateChatRoom.CanChat())
			{
				Log.Instance.Info((ELogModule)154, (ELogAuthor)5, " 加入私人聊天室时，对应好友在黑名单或不在好友列表中，无法加入聊天室", new ReadOnlySpan<(string, object)>(("UniqueId", (object)chatRoom.GetUniqueId())));
				return;
			}
			CurrentChatRoom = chatRoom;
			RequestOpenPrivateChatRoom(privateChatRoom);
		}
		else
		{
			CurrentChatRoom = chatRoom;
			RequestOpenChatRoom(chatRoom);
		}
		EventSystem.Instance.Emit(EEventName.OnRefreshChatRedDot);
	}

	public void LeaveCurrentChatRoom()
	{
		CurrentChatRoom = null;
	}

	public void RemovePrivateChatRoom(int targetPlayerId)
	{
		if (CurrentChatRoom is PrivateChatRoom privateChatRoom && privateChatRoom.GetTargetPlayerId() == targetPlayerId)
		{
			LeaveCurrentChatRoom();
		}
		PrivateChatRoom privateChatRoom2 = GetPrivateChatRoom(targetPlayerId);
		if (privateChatRoom2 != null)
		{
			privateChatRoom2.Reset();
			Log.Instance.Info((ELogModule)154, (ELogAuthor)5, " 删除私人聊天室", new ReadOnlySpan<(string, object)>(("PlayerId", (object)targetPlayerId)));
			PrivateChatRoomMap.Remove(targetPlayerId);
			EventSystem.Instance.Emit(EEventName.OnRemovePrivateChatRoom, targetPlayerId);
		}
	}

	public void ClosePrivateChatRoom(int targetPlayerId)
	{
		if (CurrentChatRoom is PrivateChatRoom privateChatRoom && privateChatRoom.GetTargetPlayerId() == targetPlayerId)
		{
			CurrentChatRoom = null;
		}
		PrivateChatRoom privateChatRoom2 = GetPrivateChatRoom(targetPlayerId);
		if (privateChatRoom2 != null)
		{
			privateChatRoom2.Close();
			Log.Instance.Info((ELogModule)154, (ELogAuthor)5, " 关闭私人聊天室", new ReadOnlySpan<(string, object)>(("PlayerId", (object)targetPlayerId)));
			EventSystem.Instance.Emit(EEventName.OnClosePrivateChatRoom, targetPlayerId);
		}
	}

	public void RequestOpenPrivateChatRoom(PrivateChatRoom privateChatRoom)
	{
		if (!privateChatRoom.GetIsOpen())
		{
			int targetPlayerId = privateChatRoom.GetTargetPlayerId();
			Log.Instance.Info((ELogModule)154, (ELogAuthor)5, " 请求打开私人聊天室", new ReadOnlySpan<(string, object)>(("PlayerId", (object)targetPlayerId)));
			privateChatRoom.Open();
			ChatController.Instance.PrivateChatHistoryRequest(targetPlayerId);
			SetChatRoomRedDot(privateChatRoom, bVisible: true);
			EventSystem.Instance.Emit(EEventName.OnOpenChatRoom, (ChatRoom)privateChatRoom);
		}
	}

	public void RequestOpenChatRoom(ChatRoom chatRoom)
	{
		if (!chatRoom.GetIsOpen())
		{
			Log.Instance.Info((ELogModule)154, (ELogAuthor)5, " 请求打开队伍/联机聊天室 ", default(ReadOnlySpan<(string, object)>));
			chatRoom.Open();
			SetChatRoomRedDot(chatRoom, bVisible: true);
			EventSystem.Instance.Emit(EEventName.OnOpenChatRoom, chatRoom);
		}
	}

	public void SetChatRoomRedDot(ChatRoom chatRoom, bool bVisible)
	{
		if (chatRoom != null && chatRoom.GetIsShowRedDot() != bVisible && GetJoinedChatRoom()?.GetUniqueId() != chatRoom.GetUniqueId())
		{
			chatRoom.SetIsShowRedDot(bVisible);
			if (chatRoom is PrivateChatRoom privateChatRoom)
			{
				int targetPlayerId = privateChatRoom.GetTargetPlayerId();
				EventSystem.Instance.Emit(EEventName.OnRefreshChatRoomRedDot, targetPlayerId);
			}
			else if (chatRoom is TeamChatRoom)
			{
				EventSystem.Instance.Emit(EEventName.OnRefreshChatRoomRedDot, 2);
			}
			else if (chatRoom is WorldChatRoom)
			{
				EventSystem.Instance.Emit(EEventName.OnRefreshChatRoomRedDot, 3);
			}
		}
	}

	public ChatRoom? GetJoinedChatRoom()
	{
		return CurrentChatRoom;
	}

	public bool HasRedDot()
	{
		foreach (PrivateChatRoom value in PrivateChatRoomMap.Values)
		{
			if (value.GetIsShowRedDot())
			{
				return true;
			}
		}
		TeamChatRoom? teamChatRoom = TeamChatRoom;
		if (teamChatRoom != null && teamChatRoom.GetIsShowRedDot())
		{
			return true;
		}
		WorldChatRoom? worldChatRoom = WorldChatRoom;
		if (worldChatRoom != null && worldChatRoom.GetIsShowRedDot())
		{
			return true;
		}
		return false;
	}

	public PrivateChatRoom TryGetPrivateChatRoom(int targetPlayerId)
	{
		PrivateChatRoom privateChatRoom = GetPrivateChatRoom(targetPlayerId);
		if (privateChatRoom == null)
		{
			privateChatRoom = NewPrivateChatRoom(targetPlayerId);
		}
		return privateChatRoom;
	}

	public PrivateChatRoom NewPrivateChatRoom(int targetPlayerId)
	{
		PrivateChatRoom privateChatRoom = new PrivateChatRoom(targetPlayerId, 1);
		PrivateChatRoomMap[targetPlayerId] = privateChatRoom;
		EventSystem.Instance.Emit(EEventName.OnCreatePrivateChatRoom, targetPlayerId);
		return privateChatRoom;
	}

	public TeamChatRoom NewTeamChatRoom()
	{
		TeamChatRoom = new TeamChatRoom(2);
		return TeamChatRoom;
	}

	public WorldChatRoom NewWorldChatRoom()
	{
		WorldChatRoom = new WorldChatRoom(2);
		return WorldChatRoom;
	}

	public void SelectedPrivateChatFriend(int targetPlayerId)
	{
		PrivateChatRoom privateChatRoom = TryGetPrivateChatRoom(targetPlayerId);
		if (privateChatRoom.CanChat())
		{
			JoinChatRoom(privateChatRoom);
		}
	}

	public PrivateChatRoom? GetPrivateChatRoom(int targetPlayerId)
	{
		PrivateChatRoomMap.TryGetValue(targetPlayerId, out PrivateChatRoom value);
		return value;
	}

	public TeamChatRoom? GetTeamChatRoom()
	{
		return TeamChatRoom;
	}

	public void SetTeamChatRoom(TeamChatRoom? teamChatRoom)
	{
		TeamChatRoom = teamChatRoom;
	}

	public WorldChatRoom? GetWorldChatRoom()
	{
		return WorldChatRoom;
	}

	public void SetWorldChatRoom(WorldChatRoom? worldChatRoom)
	{
		WorldChatRoom = worldChatRoom;
	}

	public List<ChatRoom> GetAllSortedChatRoom()
	{
		List<ChatRoom> list = new List<ChatRoom>();
		foreach (PrivateChatRoom value in PrivateChatRoomMap.Values)
		{
			if (value.GetIsOpen() && value.CanChat())
			{
				list.Add(value);
			}
		}
		list.Sort((ChatRoom a, ChatRoom b) =>
		{
			double lastTimeStamp = a.GetLastTimeStamp();
			double lastTimeStamp2 = b.GetLastTimeStamp();
			if (lastTimeStamp == 0.0)
			{
				return -1;
			}
			if (lastTimeStamp2 == 0.0)
			{
				return 1;
			}
			return (lastTimeStamp != lastTimeStamp2) ? lastTimeStamp2.CompareTo(lastTimeStamp) : b.GetCreateTimeStamp().CompareTo(a.GetCreateTimeStamp());
		});
		TeamChatRoom teamChatRoom = GetTeamChatRoom();
		if (teamChatRoom != null)
		{
			list.Insert(0, teamChatRoom);
			return list;
		}
		WorldChatRoom worldChatRoom = GetWorldChatRoom();
		if (worldChatRoom != null)
		{
			list.Insert(0, worldChatRoom);
		}
		return list;
	}

	public bool IsInPrivateChatRoom(int playerId)
	{
		return GetPrivateChatRoom(playerId)?.GetIsOpen() ?? false;
	}

	public void AddMutePlayer(int playerId)
	{
		MutePlayerIdList.Add(playerId);
		EventSystem.Instance.Emit(EEventName.OnAddMutePlayer, playerId);
	}

	public void RemoveMutePlayer(int playerId)
	{
		int num = MutePlayerIdList.IndexOf(playerId);
		if (num >= 0)
		{
			MutePlayerIdList.RemoveAt(num);
			EventSystem.Instance.Emit(EEventName.OnRemoveMutePlayer, playerId);
		}
	}

	public void ClearAllMutePlayer()
	{
		MutePlayerIdList.Clear();
	}

	public bool IsInMute(int playerId)
	{
		return MutePlayerIdList.IndexOf(playerId) >= 0;
	}

	public static ChatModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ChatModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ChatModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
