using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ChatView : UiTickViewBase
{
	private class EChildType
	{
		public const int AddPrivateChatButton = 0;

		public const int ExpressionButton = 1;

		public const int ChatInputText = 2;

		public const int QuickChatButton = 3;

		public const int SendButton = 4;

		public const int OnlineState = 5;

		public const int FriendRemarks = 6;

		public const int FriendNameText = 7;

		public const int FriendDetailButton = 8;

		public const int CloseButton = 9;

		public const int ChatFriendSourceItem = 10;

		public const int ChatScrollView = 11;

		public const int ChatItem = 12;

		public const int NoneItem = 13;

		public const int ChatScrollContent = 14;

		public const int ChatRoomItemLoopScrollView = 15;

		public const int MastButton = 16;

		public const int OfflineState = 17;

		public const int TextInputDefaultText = 18;

		public const int InputItem = 19;

		public const int MuteItem = 20;

		public const int ThirdPartyTexture = 21;

		public const int ThirdPartyText = 22;

		public const int FullBlur = 23;

		public const int PartialBlur = 24;

		public const int PcItem = 25;

		public const int ChatScrollItem = 26;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckIfBlockThenAddChatContent_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChatContentData chatContentData;

		public ChatView _003C_003E4__this;

		private bool _003CifBlock_003E5__2;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChatView CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num != 0)
				{
					_003CifBlock_003E5__2 = false;
					val = KuroSdkController.Instance.GetSdkBlockingUser().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003CCheckIfBlockThenAddChatContent_003Ed__40>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				Dictionary<string, bool> result = val.GetResult();
				if (result != null && chatContentData.ThirdAvoidId != null && (result.TryGetValue(chatContentData.ThirdAvoidId, out var value) & value))
				{
					_003CifBlock_003E5__2 = true;
				}
				if (!_003CifBlock_003E5__2)
				{
					CS_0024_003C_003E8__locals5.ChatContentDataList.Add(chatContentData);
					CS_0024_003C_003E8__locals5.AddChatContent(CS_0024_003C_003E8__locals5.ChatContentDataList, true);
					CS_0024_003C_003E8__locals5.ScheduleScrollToBottom(() => CS_0024_003C_003E8__locals5.ChatContentDataList.Count - 1, 200f);
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChatView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChatView chatView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					chatView.ChatBaseItem = new ChatContentDynamicItem();
					chatView.ChatLoopScrollView = new DynamicScrollView<ChatContentItem, ChatContentDynamicItem, IChatContentDynamicData>(chatView.GetUIDynScrollViewComponent(11), chatView.GetItem(26), chatView.ChatBaseItem, chatView.CreateNodeGrid);
					UniTask val = chatView.ChatLoopScrollView.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshChatContent_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChatView _003C_003E4__this;

		public ChatRoom chatRoom;

		private IReadOnlyList<ChatContentData> _003CchatContentList_003E5__2;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChatView chatView = _003C_003E4__this;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num != 0)
				{
					chatView.ClearChatContent();
					_003CchatContentList_003E5__2 = chatRoom.GetChatContentList();
					val = KuroSdkController.Instance.GetSdkBlockingUser().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003CRefreshChatContent_003Ed__57>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				Dictionary<string, bool> result = val.GetResult();
				List<ChatContentData> list = new List<ChatContentData>();
				IEnumerator<ChatContentData> enumerator = _003CchatContentList_003E5__2.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ChatContentData current = enumerator.Current;
						if (current.ThirdAvoidId == null || result == null || !result.ContainsKey(current.ThirdAvoidId))
						{
							list.Add(current);
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator?.Dispose();
					}
				}
				chatView.AddChatContents(list);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CchatContentList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CchatContentList_003E5__2 = null;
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

	private List<ChatContentData> ChatContentDataList = new List<ChatContentData>();

	private readonly List<ChatContentBase> ChatContentList = new List<ChatContentBase>();

	private bool CanRequestHistory;

	private TimerHandle? RefreshPlayInfoTimerId;

	private readonly HashSet<TimerHandle> ScrollToBottomTimerIds = new HashSet<TimerHandle>();

	private LoopScrollView<ChatRoomItem, ChatRoom>? ChatRoomItemLoopScrollView;

	private DynamicScrollView<ChatContentItem, ChatContentDynamicItem, IChatContentDynamicData>? ChatLoopScrollView;

	private ChatContentDynamicItem? ChatBaseItem;

	private List<ChatRoom> CurrentChatRoomList = new List<ChatRoom>();

	public int ChatInputMaxNum;

	private bool HasChat;

	private bool IsTryScroll;

	private readonly InputKeyDisplayData InputKeyDisplayDataRef = new InputKeyDisplayData();

	private bool IsInTouch;

	private TsUiBlur UiBlur
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return GetRootActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) as TsUiBlur;
		}
	}

	public ChatView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 27;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (15, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		num2++;
		span[num2] = (22, typeof(UUIText));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 7;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickAddPrivateChatButton));
		num++;
		span2[num] = (1, new Action(OnClickExpressionButton));
		num++;
		span2[num] = (3, new Action(OnClickQuickChatButton));
		num++;
		span2[num] = (4, new Action(OnClickSendButton));
		num++;
		span2[num] = (8, new Action(OnClickFriendDetailButton));
		num++;
		span2[num] = (9, new Action(OnClickCloseButton));
		num++;
		span2[num] = (16, new Action(OnClickCloseButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		UiInteractLogReport.RecordChatOpen();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ChatContentItem CreateNodeGrid(IChatContentDynamicData data, UUIItem uiItem, int index)
	{
		return new ChatContentItem();
	}

	protected override void OnStart()
	{
		IsInTouch = Info.Instance.IsInTouch();
		ChatInputMaxNum = ConfigCommonParamById.GetIntConfig("chat_character").Value;
		GetInputText(2).MaxInput = (uint)ChatInputMaxNum;
		GetItem(10).SetUIActive(false);
		AActor owner = ((UActorComponent)GetItem(10)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		ChatRoomItemLoopScrollView = new LoopScrollView<ChatRoomItem, ChatRoom>(GetLoopScrollViewComponent(15), gridActor, OnGridProxyCreate);
		ChatModel instance = ChatModel.Instance;
		List<ChatRoom> allSortedChatRoom = instance.GetAllSortedChatRoom();
		RefreshChatRoomItem(allSortedChatRoom);
		ChatRoom chatRoom = instance.GetJoinedChatRoom();
		if (chatRoom == null)
		{
			chatRoom = JoinFirstChatRoom(allSortedChatRoom);
		}
		if (chatRoom is PrivateChatRoom)
		{
			RefreshPrivateChatRoom((PrivateChatRoom)chatRoom);
		}
		else if (chatRoom != null)
		{
			RefreshTeamChatRoom(chatRoom);
		}
		SetHasChat(chatRoom != null);
		TryActivateRefreshPlayInfoTimeDown();
		RefreshTextInputDefaultText();
		AddEvents();
		RefreshBlurItem();
	}

	private void RefreshBlurItem()
	{
		UUIItem item = GetItem(23);
		UUIItem item2 = GetItem(24);
		if (UiManager.Instance.IsViewShow(EUiViewName.BattleView))
		{
			item.SetUIActive(true);
			item2.SetUIActive(false);
			UiBlur.OverrideItem = ((UActorComponent)item).GetOwner();
		}
		else
		{
			item.SetUIActive(false);
			item2.SetUIActive(true);
			UiBlur.OverrideItem = ((UActorComponent)item2).GetOwner();
		}
		RefreshUiBlurBehaviour();
	}

	protected override void OnBeforeDestroy()
	{
		ClearChatContent();
		RemoveRefreshPlayInfoTimeDown();
		ClearScrollToBottomTimers();
		ChatModel.Instance.LeaveCurrentChatRoom();
		RemoveEvents();
		ChatRoomItemLoopScrollView?.ClearGridProxies();
		ChatRoomItemLoopScrollView = null;
		CurrentChatRoomList.Clear();
		IsTryScroll = false;
	}

	protected override void OnAfterDestroy()
	{
		UiInteractLogReport.RecordChatClose();
	}

	protected override void OnTick(float delta)
	{
		_ = IsTryScroll;
	}

	private void AddEvents()
	{
		UUITextInputComponent? inputText = GetInputText(2);
		inputText.OnTextChange.Bind((Action<string>)OnChatInputChanged);
		inputText.OnTextSubmit.Bind((Action<string>)OnChatInputSubmit);
		inputText.OnInputActivateDelegate.Bind((Action<bool>)OnInputActivate);
		inputText.OnCheckTextInputDelegate.Bind((Func<string, bool>)OnCheckTextInput);
		inputText.OnTextClip.Bind((Action<string>)OnCheckTextClip);
		((UUIScrollViewComponent)GetUIDynScrollViewComponent(11)).OnScrollValueChange.Bind((Action<FVector2D>)OnChatScrollValueChange);
		InputDistributeController.Instance.BindAction("激活聊天", OnInputChat);
		EventSystem.Instance.Add<int>(EEventName.OnCreatePrivateChatRoom, OnCreatePrivateChatRoom);
		EventSystem.Instance.Add<ChatRoom>(EEventName.OnJoinChatRoom, OnJoinChatRoom);
		EventSystem.Instance.Add<ChatRoom, ChatContentData>(EEventName.OnAddChatContent, OnAddChatContent);
		EventSystem.Instance.Add<ChatRoom>(EEventName.OnAddHistoryChatContentCompleted, OnAddHistoryChatContentCompleted);
		EventSystem.Instance.Add<ChatRoom>(EEventName.OnOpenChatRoom, OnOpenChatRoom);
		EventSystem.Instance.Add<int>(EEventName.OnRemovePrivateChatRoom, OnRemoveOrClosePrivateChatRoom);
		EventSystem.Instance.Add<int>(EEventName.OnClosePrivateChatRoom, OnRemoveOrClosePrivateChatRoom);
		EventSystem.Instance.Add<int>(EEventName.OnSelectExpression, OnSelectExpression);
		EventSystem.Instance.Add<int>(EEventName.SearchPlayerInfo, OnRefreshPrivateFriendInfo);
		EventSystem.Instance.Add<int>(EEventName.OnAddMutePlayer, OnRefreshMutePlayer);
		EventSystem.Instance.Add<int>(EEventName.OnRemoveMutePlayer, OnRefreshMutePlayer);
		EventSystem.Instance.Add<int>(EEventName.OnChatPlayerInfoChanged, OnChatPlayerInfoChanged);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
	}

	private void RemoveEvents()
	{
		UUITextInputComponent? inputText = GetInputText(2);
		((FScriptDelegate)inputText.OnTextChange).Unbind();
		((FScriptDelegate)inputText.OnTextSubmit).Unbind();
		((FScriptDelegate)inputText.OnInputActivateDelegate).Unbind();
		((FScriptDelegate)inputText.OnCheckTextInputDelegate).Unbind();
		((FScriptDelegate)inputText.OnTextClip).Unbind();
		((FScriptDelegate)((UUIScrollViewComponent)GetUIDynScrollViewComponent(11)).OnScrollValueChange).Unbind();
		InputDistributeController.Instance.UnBindAction("激活聊天", OnInputChat);
		EventSystem.Instance.Remove(EEventName.OnCreatePrivateChatRoom, (Delegate)new Action<int>(OnCreatePrivateChatRoom));
		EventSystem.Instance.Remove(EEventName.OnJoinChatRoom, (Delegate)new Action<ChatRoom>(OnJoinChatRoom));
		EventSystem.Instance.Remove(EEventName.OnAddChatContent, (Delegate)new Action<ChatRoom, ChatContentData>(OnAddChatContent));
		EventSystem.Instance.Remove(EEventName.OnAddHistoryChatContentCompleted, (Delegate)new Action<ChatRoom>(OnAddHistoryChatContentCompleted));
		EventSystem.Instance.Remove(EEventName.OnOpenChatRoom, (Delegate)new Action<ChatRoom>(OnOpenChatRoom));
		EventSystem.Instance.Remove(EEventName.OnRemovePrivateChatRoom, (Delegate)new Action<int>(OnRemoveOrClosePrivateChatRoom));
		EventSystem.Instance.Remove(EEventName.OnClosePrivateChatRoom, (Delegate)new Action<int>(OnRemoveOrClosePrivateChatRoom));
		EventSystem.Instance.Remove(EEventName.OnSelectExpression, (Delegate)new Action<int>(OnSelectExpression));
		EventSystem.Instance.Remove(EEventName.SearchPlayerInfo, (Delegate)new Action<int>(OnRefreshPrivateFriendInfo));
		EventSystem.Instance.Remove(EEventName.OnAddMutePlayer, (Delegate)new Action<int>(OnRefreshMutePlayer));
		EventSystem.Instance.Remove(EEventName.OnRemoveMutePlayer, (Delegate)new Action<int>(OnRefreshMutePlayer));
		EventSystem.Instance.Remove(EEventName.OnChatPlayerInfoChanged, (Delegate)new Action<int>(OnChatPlayerInfoChanged));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
	}

	private ChatRoomItem OnGridProxyCreate()
	{
		return NewPrivateChatFriendItem();
	}

	private void OnChatInputChanged(string content)
	{
	}

	private void OnChatInputSubmit(string content)
	{
		Log.Instance.Info((ELogModule)154, (ELogAuthor)5, "当聊天文本提交时", new ReadOnlySpan<(string, object)>(("content", (object)content)));
		PrivateChatRequest(content, (ChatContentType)0);
	}

	private void OnInputActivate(bool state)
	{
	}

	private bool OnCheckTextInput(string inString)
	{
		return true;
	}

	private void OnCheckTextClip(string str)
	{
		ScrollingTipsController.Instance.ShowTipsById("ReachInputMaxNum", ChatInputMaxNum);
	}

	private void OnChatScrollValueChange(FVector2D inVector)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (inVector.Y >= 0f)
		{
			CanRequestHistory = true;
		}
		else if (CanRequestHistory && !ChatController.Instance.IsInRequestHistory)
		{
			CanRequestHistory = false;
			ChatModel instance = ChatModel.Instance;
			ChatRoom joinedChatRoom = instance.GetJoinedChatRoom();
			if (joinedChatRoom is PrivateChatRoom)
			{
				instance.RequestPrivateRoomLocalHistory(joinedChatRoom as PrivateChatRoom);
			}
		}
	}

	private void OnCreatePrivateChatRoom(int targetPlayerId)
	{
	}

	private void OnInputChat(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (HasChat && actionType == InputDistributeDefine.EActionType.Press)
		{
			UUITextInputComponent inputText = GetInputText(2);
			if (!inputText.IsInputActive())
			{
				inputText.ActivateInputText();
			}
		}
	}

	private void OnOpenChatRoom(ChatRoom chatRoom)
	{
		List<ChatRoom> allSortedChatRoom = ChatModel.Instance.GetAllSortedChatRoom();
		RefreshChatRoomItem(allSortedChatRoom);
		ChatRoom joinedChatRoom = ChatModel.Instance.GetJoinedChatRoom();
		if (joinedChatRoom == null)
		{
			return;
		}
		SelectChatRoom(joinedChatRoom, allSortedChatRoom);
		if (joinedChatRoom.GetUniqueId() == chatRoom.GetUniqueId())
		{
			if (joinedChatRoom is PrivateChatRoom)
			{
				RefreshPrivateChatRoom((PrivateChatRoom)joinedChatRoom);
			}
			else
			{
				RefreshTeamChatRoom(joinedChatRoom);
			}
			SetHasChat(bHasChat: true);
		}
	}

	private void OnAddChatContent(ChatRoom chatRoom, ChatContentData chatContentData)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		ChatModel instance = ChatModel.Instance;
		ChatRoom joinedChatRoom = instance.GetJoinedChatRoom();
		if (joinedChatRoom != null)
		{
			int uniqueId = joinedChatRoom.GetUniqueId();
			int uniqueId2 = chatRoom.GetUniqueId();
			List<ChatRoom> allSortedChatRoom = instance.GetAllSortedChatRoom();
			RefreshChatRoomItem(allSortedChatRoom);
			SelectChatRoom(joinedChatRoom, allSortedChatRoom);
			if (uniqueId == uniqueId2)
			{
				UniTaskExtensions.Forget(CheckIfBlockThenAddChatContent(chatContentData));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCheckIfBlockThenAddChatContent_003Ed__40))]
	private UniTask CheckIfBlockThenAddChatContent(ChatContentData chatContentData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckIfBlockThenAddChatContent_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatContentData = chatContentData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckIfBlockThenAddChatContent_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnJoinChatRoom(ChatRoom chatRoom)
	{
		if (ChatModel.Instance.GetJoinedChatRoom().GetUniqueId() == chatRoom.GetUniqueId())
		{
			List<ChatRoom> allSortedChatRoom = ChatModel.Instance.GetAllSortedChatRoom();
			if (chatRoom is PrivateChatRoom)
			{
				RefreshPrivateChatRoom((PrivateChatRoom)chatRoom);
				SelectChatRoom(chatRoom, allSortedChatRoom);
			}
			else if (chatRoom is TeamChatRoom || chatRoom is WorldChatRoom)
			{
				RefreshTeamChatRoom(chatRoom);
				SelectChatRoom(chatRoom, allSortedChatRoom);
			}
			SetHasChat(bHasChat: true);
		}
	}

	private void OnAddHistoryChatContentCompleted(ChatRoom chatRoom)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!(chatRoom is PrivateChatRoom))
		{
			return;
		}
		IsTryScroll = false;
		ChatRoom joinedChatRoom = ChatModel.Instance.GetJoinedChatRoom();
		if (joinedChatRoom != null)
		{
			if (joinedChatRoom.GetUniqueId() == chatRoom.GetUniqueId())
			{
				UniTaskExtensions.Forget(RefreshChatContent(joinedChatRoom));
				SetHasChat(bHasChat: true);
			}
		}
		else
		{
			List<ChatRoom> allSortedChatRoom = ChatModel.Instance.GetAllSortedChatRoom();
			RefreshChatRoomItem(allSortedChatRoom);
			JoinPrivateChatRoom((PrivateChatRoom)chatRoom);
		}
	}

	private void OnRemoveOrClosePrivateChatRoom(int targetPlayerId)
	{
		List<ChatRoom> allSortedChatRoom = ChatModel.Instance.GetAllSortedChatRoom();
		RefreshChatRoomItem(allSortedChatRoom);
		ChatRoom chatRoom = JoinFirstChatRoom(allSortedChatRoom);
		if (chatRoom != null)
		{
			if (chatRoom is PrivateChatRoom privateChatRoom)
			{
				RefreshPrivateChatRoom(privateChatRoom);
			}
			else
			{
				RefreshTeamChatRoom(chatRoom);
			}
		}
		else
		{
			SetHasChat(bHasChat: false);
		}
	}

	private void OnSelectExpression(int expressionId)
	{
		ChatRoom joinedChatRoom = ChatModel.Instance.GetJoinedChatRoom();
		if (joinedChatRoom == null)
		{
			Log.Instance.Warn((ELogModule)154, (ELogAuthor)5, "当前没有加入任何一个聊天室", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (joinedChatRoom is PrivateChatRoom)
		{
			int targetPlayerId = ((PrivateChatRoom)joinedChatRoom).GetTargetPlayerId();
			if (targetPlayerId == 0)
			{
				Log.Instance.Warn((ELogModule)154, (ELogAuthor)5, "私聊对象玩家Id不存在", new ReadOnlySpan<(string, object)>(("targetPlayerId", (object)targetPlayerId)));
				return;
			}
		}
		PrivateChatRequest(expressionId.ToString(), (ChatContentType)1);
	}

	private void OnClickAddPrivateChatButton()
	{
		UiManager.Instance.OpenView(EUiViewName.SelectedFriendChatView);
	}

	private void OnClickExpressionButton()
	{
		UiManager.Instance.OpenView(EUiViewName.ChatExpressionView);
	}

	private void OnClickQuickChatButton()
	{
		UiManager.Instance.OpenView(EUiViewName.QuickChatView);
	}

	private void OnClickSendButton()
	{
		string text = GetInputText(2).GetText();
		PrivateChatRequest(text, (ChatContentType)0);
	}

	private void OnClickFriendDetailButton()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ChatRoom joinedChatRoom = ChatModel.Instance.GetJoinedChatRoom();
		if (joinedChatRoom == null || !(((UActorComponent)GetButton(8)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) is UUIItem) || !(joinedChatRoom is PrivateChatRoom))
		{
			return;
		}
		int playerId = ((PrivateChatRoom)joinedChatRoom).GetTargetPlayerId();
		FriendController.Instance.RequestPlayerCurrentDeactivationState(playerId, (bool deactivation) =>
		{
			if (deactivation)
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew("PlayerDeleteSelf", (string)null);
				GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, null, null, new string[1] { localTextNew });
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.ChatOption, playerId);
			}
		});
	}

	private void OnClickCloseButton()
	{
		UiManager.Instance.CloseView(EUiViewName.ChatView);
	}

	private void RefreshTextInputDefaultText()
	{
		UUIText text = GetText(18);
		if (!InputSettingsManager.Instance.GetActionKeyDisplayData(InputKeyDisplayDataRef, "激活聊天"))
		{
			LguiUtil.Instance.SetLocalTextNew(text, "PrefabTextItem_1493640674_Text");
			return;
		}
		string[] displayKeyNameList = InputKeyDisplayDataRef.GetDisplayKeyNameList();
		if (displayKeyNameList == null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "PrefabTextItem_1493640674_Text");
			return;
		}
		string text2 = "";
		string[] array = displayKeyNameList;
		foreach (string keyName in array)
		{
			string keyIconPath = InputSettings.Instance.GetKeyIconPath(keyName);
			text2 = text2 + "<texture=" + keyIconPath + ">";
		}
		LguiUtil.Instance.SetLocalTextNew(text, "SendChatText", new _003C_003Ez__ReadOnlySingleElementList<object>(text2));
	}

	private void PrivateChatRequest(string text, ChatContentType chatContentType)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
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
			Log.Instance.Warn((ELogModule)154, (ELogAuthor)5, "当前没有加入任何一个聊天室", default(ReadOnlySpan<(string, object)>));
			return;
		}
		double lastTimeStamp = joinedChatRoom.GetLastTimeStamp();
		if (TimeUtil.Instance.GetServerTime() - lastTimeStamp < (double)(joinedChatRoom.ChatCd / TimeUtil.Instance.InverseMillisecond))
		{
			GenericPromptController.Instance.ShowPromptByCode("ChatCdText");
			return;
		}
		if (joinedChatRoom is PrivateChatRoom)
		{
			int targetPlayerId = ((PrivateChatRoom)joinedChatRoom).GetTargetPlayerId();
			if (targetPlayerId == 0)
			{
				Log.Instance.Warn((ELogModule)154, (ELogAuthor)5, "私聊对象玩家Id不存在", new ReadOnlySpan<(string, object)>(("targetPlayerId", (object)targetPlayerId)));
				return;
			}
			if (FriendModel.Instance.HasBlockedPlayer(targetPlayerId))
			{
				ScrollingTipsController.Instance.ShowTipsById("ChatRefuseText");
				return;
			}
			ChatController.Instance.PrivateChatRequest(chatContentType, text, targetPlayerId);
		}
		else if (joinedChatRoom is TeamChatRoom)
		{
			ChatController.Instance.ChannelChatRequest(chatContentType, text, (SubChatChannelType)1);
		}
		else if (joinedChatRoom is WorldChatRoom)
		{
			ChatController.Instance.ChannelChatRequest(chatContentType, text, (SubChatChannelType)0);
		}
		GetInputText(2).SetText("", false);
	}

	private void SetHasChat(bool bHasChat)
	{
		UUIItem item = GetItem(12);
		UUIItem? item2 = GetItem(13);
		item.SetUIActive(bHasChat);
		item2.SetUIActive(!bHasChat);
		HasChat = bHasChat;
	}

	private void SetFriendDetailButtonVisible(bool bVisible)
	{
		AActor owner = ((UActorComponent)GetButton(8)).GetOwner();
		AActor obj = ((owner is AUIBaseActor) ? owner : null);
		if (obj != null)
		{
			UUIItem uIItem = ((AUIBaseActor)obj).GetUIItem();
			if (uIItem != null)
			{
				uIItem.SetUIActive(bVisible);
			}
		}
	}

	private void RefreshPrivateChatRoom(PrivateChatRoom privateChatRoom)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (privateChatRoom != null && privateChatRoom.CanChat())
		{
			List<ChatRoom> allSortedChatRoom = ChatModel.Instance.GetAllSortedChatRoom();
			RefreshIsOnline(privateChatRoom);
			RefreshPlayerName(privateChatRoom);
			RefreshThirdPartyItem(privateChatRoom);
			RefreshPcItem(privateChatRoom);
			SelectChatRoom(privateChatRoom, allSortedChatRoom);
			UniTaskExtensions.Forget(RefreshChatContent(privateChatRoom));
			SetFriendDetailButtonVisible(bVisible: true);
			SetHasChat(bHasChat: true);
		}
	}

	private void RefreshTeamChatRoom(ChatRoom chatRoom)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (chatRoom != null)
		{
			List<ChatRoom> allSortedChatRoom = ChatModel.Instance.GetAllSortedChatRoom();
			SelectChatRoom(chatRoom, allSortedChatRoom);
			UniTaskExtensions.Forget(RefreshChatContent(chatRoom));
			RefreshThirdPartyItem(null);
			RefreshPcItem(null, ifTeamRoom: true);
			RefreshIsOnline(null, isShow: false);
			RefreshPlayerName(null, showTitle: true);
			SetFriendDetailButtonVisible(bVisible: false);
			SetHasChat(bHasChat: true);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshChatContent_003Ed__57))]
	private UniTask RefreshChatContent(ChatRoom chatRoom)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshChatContent_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatRoom = chatRoom;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshChatContent_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddChatContents(List<ChatContentData> chatContentList)
	{
		if (chatContentList.Count <= 0)
		{
			AddChatContent(new List<ChatContentData>(), false);
			return;
		}
		AddChatContent(chatContentList, false);
		ScheduleScrollToBottom(() => chatContentList.Count - 1, 500f);
	}

	private void AddChatContent(List<ChatContentData> chatContentDataList, bool? selectLastItem = false)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		List<IChatContentDynamicData> dataList = new List<IChatContentDynamicData>();
		foreach (ChatContentData chatContentData in chatContentDataList)
		{
			if ((int)chatContentData.NoticeType == 1 || (int)chatContentData.NoticeType == 2)
			{
				ChatContentDynamicData item = new ChatContentDynamicData
				{
					ChatContentData = chatContentData,
					Type = EChatContentType.Tips
				};
				dataList.Add(item);
			}
			else if (chatContentData.IsOwnSend())
			{
				ChatContentDynamicData item2 = new ChatContentDynamicData
				{
					ChatContentData = chatContentData,
					Type = EChatContentType.Right
				};
				dataList.Add(item2);
			}
			else
			{
				ChatContentDynamicData item3 = new ChatContentDynamicData
				{
					ChatContentData = chatContentData,
					Type = EChatContentType.Left
				};
				dataList.Add(item3);
			}
		}
		ChatContentDataList = chatContentDataList;
		ChatLoopScrollView?.RefreshByData(dataList.ToArray(), keepContentPosition: true, skipGridAnim: true);
		if (selectLastItem == false || !Info.Instance.IsInGamepad())
		{
			return;
		}
		ChatLoopScrollView?.BindLateUpdate((float _) =>
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			DynamicScrollView<ChatContentItem, ChatContentDynamicItem, IChatContentDynamicData>? chatLoopScrollView = ChatLoopScrollView;
			if (chatLoopScrollView == null || chatLoopScrollView.CheckIfAllRefreshFinished())
			{
				DynamicScrollView<ChatContentItem, ChatContentDynamicItem, IChatContentDynamicData>? chatLoopScrollView2 = ChatLoopScrollView;
				if (chatLoopScrollView2 != null)
				{
					UniTaskExtensions.ContinueWith(chatLoopScrollView2.ScrollToItemIndex(dataList.Count - 1), (Action)(() =>
					{
						//IL_0000: Unknown result type (might be due to invalid IL or missing references)
						//IL_0024: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.ContinueWith(GameUtils.WaitFrame(), (Action)(() =>
						{
							if (!GetInputText(2).IsInputActive())
							{
								ChatContentItem[] array = ChatLoopScrollView?.GetScrollItemItems() ?? Array.Empty<ChatContentItem>();
								foreach (ChatContentItem chatContentItem in array)
								{
									if (chatContentItem.Data.ChatContentData.TimeStamp == dataList[dataList.Count - 1].ChatContentData.TimeStamp)
									{
										UiNavigationNewController.Instance.SetNavigationFocusForView(chatContentItem.GetInteractItem(), checkDirty: true, waitListenerActive: true);
										break;
									}
								}
							}
						}));
					}));
				}
				ChatLoopScrollView?.UnBindLateUpdate();
			}
		});
	}

	private void ClearChatContent()
	{
		foreach (ChatContentBase chatContent in ChatContentList)
		{
			chatContent.Destroy();
		}
		ChatContentList.Clear();
	}

	private void SelectChatRoom(ChatRoom selectPrivateChatRoom, List<ChatRoom> chatRoomList)
	{
		if (selectPrivateChatRoom != null)
		{
			int num = chatRoomList.IndexOf(selectPrivateChatRoom);
			if (num >= 0)
			{
				ChatRoomItemLoopScrollView.SelectGridProxy(num);
			}
		}
	}

	private void RefreshIsOnline(PrivateChatRoom? privateChatRoom, bool isShow = true)
	{
		UUIItem item = GetItem(5);
		UUIItem item2 = GetItem(17);
		if (!isShow)
		{
			item.SetUIActive(false);
			item2.SetUIActive(false);
			return;
		}
		item.SetUIActive(false);
		item2.SetUIActive(false);
		if (privateChatRoom != null)
		{
			int num = CurrentChatRoomList.IndexOf(privateChatRoom);
			if (num >= 0)
			{
				ChatRoomItemLoopScrollView.UnsafeGetGridProxy(num)?.RefreshIsOnline(privateChatRoom);
			}
		}
	}

	private void RefreshPlayerName(PrivateChatRoom? privateChatRoom, bool showTitle = false)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(7);
		UUIText text2 = GetText(6);
		if (showTitle)
		{
			LguiUtil.Instance.SetLocalText(text, "CurrentTeam");
			((UUIItem)text).SetColor(ChatDefine.playerRealNameColor);
			((UUIItem)text2).SetUIActive(false);
			return;
		}
		string playerName = privateChatRoom.GetPlayerName();
		string playerRemarks = privateChatRoom.GetPlayerRemarks();
		((UUIItem)text2).SetUIActive(false);
		if (!string.IsNullOrEmpty(playerRemarks))
		{
			text.SetText(playerRemarks, true);
			if (text != null)
			{
				((UUIItem)text).SetColor(ChatDefine.playerMarkNameColor);
			}
		}
		else
		{
			text.SetText(playerName, true);
			((UUIItem)text).SetColor(ChatDefine.playerRealNameColor);
		}
	}

	private void TryActivateRefreshPlayInfoTimeDown()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		RemoveRefreshPlayInfoTimeDown();
		ChatRoom joinedChatRoom = ChatModel.Instance.GetJoinedChatRoom();
		if (joinedChatRoom != null && joinedChatRoom is PrivateChatRoom)
		{
			RefreshPlayInfoTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnRefreshPlayInfoTimeDown, 10000f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void RemoveRefreshPlayInfoTimeDown()
	{
		if (TimerSystem.GameplayTimeInstance.Has(RefreshPlayInfoTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshPlayInfoTimerId);
			RefreshPlayInfoTimerId = null;
		}
	}

	private void ScheduleScrollToBottom(Func<int> getItemIndex, float delay)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		TimerHandle handle = null;
		handle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			if (handle != null)
			{
				ScrollToBottomTimerIds.Remove(handle);
			}
			DynamicScrollView<ChatContentItem, ChatContentDynamicItem, IChatContentDynamicData>? chatLoopScrollView = ChatLoopScrollView;
			if (chatLoopScrollView != null && chatLoopScrollView.IsValid())
			{
				ChatLoopScrollView.ScrollToItemIndex(getItemIndex());
			}
		}), delay, (Stat)null, (string)null, true, 1f);
		if (handle != null)
		{
			ScrollToBottomTimerIds.Add(handle);
		}
	}

	private void ClearScrollToBottomTimers()
	{
		foreach (TimerHandle scrollToBottomTimerId in ScrollToBottomTimerIds)
		{
			TimerSystem.GameplayTimeInstance.Remove(scrollToBottomTimerId);
		}
		ScrollToBottomTimerIds.Clear();
	}

	private void OnRefreshPlayInfoTimeDown(float delta)
	{
		ChatRoom joinedChatRoom = ChatModel.Instance.GetJoinedChatRoom();
		if (joinedChatRoom != null && joinedChatRoom is PrivateChatRoom privateChatRoom)
		{
			int targetPlayerId = privateChatRoom.GetTargetPlayerId();
			FriendModel.Instance.ClearFriendSearchResults();
			FriendController.Instance.RequestSearchPlayerBasicInfo(targetPlayerId, silenceQuery: true);
		}
	}

	private void OnRefreshPrivateFriendInfo(int playerId)
	{
		PrivateChatRoom privateChatRoom = ChatModel.Instance.GetPrivateChatRoom(playerId);
		if (privateChatRoom != null)
		{
			RefreshIsOnline(privateChatRoom);
			RefreshPlayerName(privateChatRoom);
		}
	}

	private void OnRefreshMutePlayer(int playerId)
	{
		PrivateChatRoom privateChatRoom = ChatModel.Instance.GetPrivateChatRoom(playerId);
		if (privateChatRoom != null)
		{
			int num = CurrentChatRoomList.IndexOf(privateChatRoom);
			if (num >= 0)
			{
				ChatRoomItemLoopScrollView.UnsafeGetGridProxy(num)?.RefreshMuteItem();
			}
		}
	}

	private void OnChatPlayerInfoChanged(int playerId)
	{
		PrivateChatRoom privateChatRoom = ChatModel.Instance.GetPrivateChatRoom(playerId);
		if (privateChatRoom != null)
		{
			int num = CurrentChatRoomList.IndexOf(privateChatRoom);
			if (num >= 0)
			{
				ChatRoomItemLoopScrollView.UnsafeGetGridProxy(num)?.RefreshPlayerTexture();
			}
		}
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (IsInTouch && !Info.Instance.IsInTouch())
		{
			CloseMe();
			return;
		}
		IsInTouch = Info.Instance.IsInTouch();
		RefreshTextInputDefaultText();
	}

	private void RefreshChatRoomItem(List<ChatRoom> chatRoomList)
	{
		CurrentChatRoomList = chatRoomList;
		ChatRoomItemLoopScrollView?.RefreshByData(chatRoomList);
	}

	private ChatRoomItem NewPrivateChatFriendItem()
	{
		ChatRoomItem chatRoomItem = new ChatRoomItem();
		chatRoomItem.BindOnClicked(OnChatRoomClicked);
		return chatRoomItem;
	}

	private void OnChatRoomClicked(EChatRoomType chatType, int targetPlayerId)
	{
		ChatModel instance = ChatModel.Instance;
		ChatRoom chatRoom = null;
		switch (chatType)
		{
		case EChatRoomType.Private:
			if (FriendModel.Instance.GetFriendById(targetPlayerId) == null)
			{
				return;
			}
			chatRoom = instance.GetPrivateChatRoom(targetPlayerId);
			if (chatRoom is PrivateChatRoom)
			{
				JoinPrivateChatRoom((PrivateChatRoom)chatRoom);
			}
			break;
		case EChatRoomType.Team:
			chatRoom = instance.GetTeamChatRoom();
			JoinTeamChatRoom();
			break;
		case EChatRoomType.World:
			chatRoom = instance.GetWorldChatRoom();
			JoinWorldChatRoom();
			break;
		}
		if (chatRoom != null)
		{
			SelectChatRoom(chatRoom, CurrentChatRoomList);
		}
	}

	private void JoinPrivateChatRoom(PrivateChatRoom privateChatRoom)
	{
		ChatModel instance = ChatModel.Instance;
		int targetPlayerId = privateChatRoom.GetTargetPlayerId();
		if (targetPlayerId != 0 && privateChatRoom.CanChat() && (!(instance.GetJoinedChatRoom() is PrivateChatRoom privateChatRoom2) || privateChatRoom2.GetTargetPlayerId() != targetPlayerId))
		{
			instance.JoinChatRoom(privateChatRoom);
		}
	}

	private void JoinTeamChatRoom()
	{
		ChatModel instance = ChatModel.Instance;
		TeamChatRoom teamChatRoom = instance.GetTeamChatRoom();
		if (teamChatRoom != null)
		{
			instance.JoinChatRoom(teamChatRoom);
		}
		else
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)5, "加入队伍聊天室失败，聊天室未初始化", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void JoinWorldChatRoom()
	{
		ChatModel instance = ChatModel.Instance;
		WorldChatRoom worldChatRoom = instance.GetWorldChatRoom();
		if (worldChatRoom != null)
		{
			instance.JoinChatRoom(worldChatRoom);
		}
		else
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)5, "加入世界聊天室失败，聊天室未初始化", default(ReadOnlySpan<(string, object)>));
		}
	}

	private ChatRoom? JoinFirstChatRoom(List<ChatRoom> chatRoomList)
	{
		foreach (ChatRoom chatRoom in chatRoomList)
		{
			if (chatRoom is PrivateChatRoom privateChatRoom)
			{
				if (privateChatRoom.CanChat())
				{
					JoinPrivateChatRoom(privateChatRoom);
					return chatRoom;
				}
				continue;
			}
			if (chatRoom is TeamChatRoom)
			{
				JoinTeamChatRoom();
				return chatRoom;
			}
			if (chatRoom is WorldChatRoom)
			{
				JoinWorldChatRoom();
				return chatRoom;
			}
		}
		return null;
	}

	private void RefreshThirdPartyItem(PrivateChatRoom? privateChatRoom)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			bool flag = privateChatRoom != null && !string.IsNullOrEmpty(privateChatRoom?.GetThirdPartyUserId());
			UUITexture? texture = GetTexture(21);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(flag);
			}
			string thirdPartyLogoTexturePath = UiResourceConfig.Instance.GetThirdPartyLogoTexturePath(ELogoSize.Medium);
			SetTextureByPath(thirdPartyLogoTexturePath, GetTexture(21));
			if (flag && privateChatRoom != null)
			{
				UUIText? text = GetText(22);
				if (text != null)
				{
					text.SetText(privateChatRoom.GetThirdPartyOnlineId(), true);
				}
				UUIText? text2 = GetText(22);
				if (text2 != null)
				{
					((UUIItem)text2).SetUIActive(true);
				}
				string thirdPartyTextColor = UiResourceConfig.Instance.GetThirdPartyTextColor(EConsoleColorSet.Set1);
				UUIText? text3 = GetText(22);
				if (text3 != null)
				{
					((UUIItem)text3).SetColor(FColor.FromHex(thirdPartyTextColor));
				}
			}
			else
			{
				UUIText? text4 = GetText(22);
				if (text4 != null)
				{
					((UUIItem)text4).SetUIActive(false);
				}
			}
		}
		else
		{
			UUITexture? texture2 = GetTexture(21);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
			UUIText? text5 = GetText(22);
			if (text5 != null)
			{
				((UUIItem)text5).SetUIActive(false);
			}
		}
	}

	private void RefreshPcItem(PrivateChatRoom? privateChatRoom, bool ifTeamRoom = false)
	{
		if (ifTeamRoom)
		{
			UUIItem? item = GetItem(25);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			bool flag = privateChatRoom != null && !string.IsNullOrEmpty(privateChatRoom?.GetThirdPartyUserId());
			UUIItem? item2 = GetItem(25);
			if (item2 != null)
			{
				item2.SetUIActive(!flag);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(25);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
	}

	protected override void OnBeforeShow()
	{
		GameSettingsDeviceRender.Instance.TemporaryDisableFrameGeneration("ChatView");
	}

	protected override void OnAfterHide()
	{
		GameSettingsDeviceRender.Instance.CancelTemporaryDisableFrameGeneration("ChatView");
	}
}
