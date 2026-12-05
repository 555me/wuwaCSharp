using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class ChatController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnChannelChatHistoryNotify_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChannelChatHistoryNotify notify;

		private Awaiter<Dictionary<string, ESdkRelation>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Invalid comparison between Unknown and I4
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Invalid comparison between Unknown and I4
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Dictionary<string, ESdkRelation> dictionary;
				Awaiter<Dictionary<string, ESdkRelation>> val;
				if (num != 0)
				{
					List<string> list = new List<string>();
					IEnumerator<ChannelChatMessageInfo> enumerator = notify.MessageInfos.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ChannelChatMessageInfo current = enumerator.Current;
							if (!string.IsNullOrEmpty(current.SenderPsnAccountId) && !list.Contains(current.SenderPsnAccountId))
							{
								list.Add(current.SenderPsnAccountId);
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
					dictionary = new Dictionary<string, ESdkRelation>();
					if (list.Count <= 0)
					{
						goto IL_00f1;
					}
					val = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetTargetRelation(list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, ESdkRelation>>, _003COnChannelChatHistoryNotify_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				dictionary = val.GetResult();
				goto IL_00f1;
				IL_00f1:
				ChatModel instance = ChatModel.Instance;
				TeamChatRoomBase teamChatRoomBase = null;
				EChatRoomType? eChatRoomType = null;
				instance.RemoveChatRowDataByChatRoomType(EChatRoomType.Team, EChatRoomType.World);
				if ((int)notify.SubChannelType == 1)
				{
					eChatRoomType = EChatRoomType.Team;
					teamChatRoomBase = instance.GetTeamChatRoom();
				}
				else
				{
					eChatRoomType = EChatRoomType.World;
					teamChatRoomBase = instance.GetWorldChatRoom();
				}
				if (teamChatRoomBase != null)
				{
					RepeatedField<ChannelChatMessageInfo> messageInfos = notify.MessageInfos;
					instance.AddTeamHistoryChatContent(teamChatRoomBase, (IEnumerable<ChannelChatMessageInfo>)messageInfos);
					IEnumerator<ChannelChatMessageInfo> enumerator = messageInfos.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ChannelChatMessageInfo current2 = enumerator.Current;
							bool flag = false;
							if (dictionary.ContainsKey(current2.SenderPsnAccountId))
							{
								flag = (int)dictionary[current2.SenderPsnAccountId] == 5;
							}
							if (!flag)
							{
								int senderId = current2.SenderId;
								string content = current2.Content;
								ChatContentType chatContentType = current2.ChatContentType;
								ChatChannelNoticeType noticeType = current2.NoticeType;
								bool isOfflineMassage = true;
								string senderName = current2.SenderName;
								int senderIcon = current2.SenderIcon;
								int titleId = current2.TitleId;
								int titleExtraParam = current2.TitleExtraParam;
								long num2 = MathUtils.Instance.LongToBigInt(current2.SendTime);
								instance.RefreshChatPlayerData(senderId, senderIcon, senderName, titleId, titleExtraParam);
								if ((int)noticeType == 0)
								{
									instance.AddChatRowData(senderId, content, chatContentType, isOfflineMassage, eChatRoomType.Value, num2, 0, senderName, senderIcon);
								}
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
					instance.SortChatRowData();
					instance.ClampChatRowDataListLength();
					IEnumerator<ChatRowData> enumerator2 = instance.GetChatRowDataList().GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							ChatRowData current3 = enumerator2.Current;
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer = default;
							buffer[0] = ("Content", current3.Content);
							buffer[1] = ("TimeStamp", current3.TimeStamp);
							buffer[2] = ("IsOfflineMassage", current3.IsOfflineMassage);
							instance2.Info((ELogModule)151, (ELogAuthor)5, "[ChatDebug]ChannelChatHistoryNotify---打印最终聊天数据", (ReadOnlySpan<(string, object)>)buffer);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator2?.Dispose();
						}
					}
					EventSystem.Instance.Emit(EEventName.OnRefreshChatRowData, p1: true);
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
	private struct _003COnChannelChatMessageNotify_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChannelChatMessageNotify notify;

		private ChatModel _003CchatModel_003E5__2;

		private ChatRoom _003CchatRoom_003E5__3;

		private string _003CcontentUniqueId_003E5__4;

		private Awaiter<Dictionary<string, ESdkRelation>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Invalid comparison between Unknown and I4
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Invalid comparison between Unknown and I4
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Invalid comparison between Unknown and I4
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Invalid comparison between Unknown and I4
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Invalid comparison between Unknown and I4
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<Dictionary<string, ESdkRelation>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019f;
				}
				_003CchatModel_003E5__2 = ChatModel.Instance;
				_003CchatRoom_003E5__3 = null;
				_003CcontentUniqueId_003E5__4 = null;
				if ((int)notify.SubChannelType == 1)
				{
					_003CchatRoom_003E5__3 = _003CchatModel_003E5__2.GetTeamChatRoom();
					_003CcontentUniqueId_003E5__4 = "TeamMatch";
				}
				else
				{
					_003CchatRoom_003E5__3 = _003CchatModel_003E5__2.GetWorldChatRoom();
					_003CcontentUniqueId_003E5__4 = "TeamWorld";
				}
				Dictionary<string, ESdkRelation> dictionary;
				if (_003CchatRoom_003E5__3 != null)
				{
					ChannelChatMessageInfo messageInfo = notify.MessageInfo;
					if (messageInfo == null || (int)messageInfo.NoticeType != 3)
					{
						List<string> list = new List<string>();
						ChannelChatMessageInfo messageInfo2 = notify.MessageInfo;
						if (!string.IsNullOrEmpty((messageInfo2 != null) ? messageInfo2.SenderPsnAccountId : null) && !list.Contains(notify.MessageInfo.SenderPsnAccountId))
						{
							list.Add(notify.MessageInfo.SenderPsnAccountId);
						}
						dictionary = new Dictionary<string, ESdkRelation>();
						if (list.Count > 0)
						{
							val = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetTargetRelation(list).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, ESdkRelation>>, _003COnChannelChatMessageNotify_003Ed__23>(ref val, ref this);
								return;
							}
							goto IL_019f;
						}
						goto IL_01a7;
					}
					_003CchatRoom_003E5__3.Reset();
					_003CchatModel_003E5__2.DeleteTeamChat();
					EventSystem.Instance.Emit(EEventName.OnRefreshChatRowData, p1: false);
					EventSystem.Instance.Emit(EEventName.OnOpenChatRoom, _003CchatRoom_003E5__3);
				}
				goto end_IL_0007;
				IL_01a7:
				if (!dictionary.ContainsKey(notify.MessageInfo.SenderPsnAccountId) || (int)dictionary[notify.MessageInfo.SenderPsnAccountId] != 5)
				{
					long num2 = (long)TimeUtil.Instance.GetServerTime();
					ChannelChatMessageInfo messageInfo3 = notify.MessageInfo;
					int senderId = messageInfo3.SenderId;
					string content = messageInfo3.Content;
					ChatContentType chatContentType = messageInfo3.ChatContentType;
					ChatChannelNoticeType noticeType = messageInfo3.NoticeType;
					bool isOfflineMassage = true;
					double lastTimeStamp = _003CchatRoom_003E5__3.GetLastTimeStamp();
					string senderName = messageInfo3.SenderName;
					int senderIcon = messageInfo3.SenderIcon;
					int titleId = messageInfo3.TitleId;
					int titleExtraParam = messageInfo3.TitleExtraParam;
					string thirdOnlineId = ((messageInfo3.SenderPsnOnlineId != "") ? messageInfo3.SenderPsnOnlineId : messageInfo3.SenderXboxOnlineId);
					string thirdAvoidId = ((messageInfo3.SenderPsnAccountId != "") ? messageInfo3.SenderPsnAccountId : messageInfo3.SenderXboxAccountId);
					_003CchatModel_003E5__2.AddChatContent(_003CchatRoom_003E5__3, _003CcontentUniqueId_003E5__4, senderId, content, chatContentType, noticeType, isOfflineMassage, num2, lastTimeStamp, senderName, senderIcon, thirdOnlineId, thirdAvoidId);
					_003CchatModel_003E5__2.RefreshChatPlayerData(senderId, senderIcon, senderName, titleId, titleExtraParam);
					if ((int)noticeType != 1 && (int)noticeType != 2)
					{
						EventSystem.Instance.Emit(EEventName.OnRefreshChatRowData, p1: false);
					}
				}
				goto end_IL_0007;
				IL_019f:
				dictionary = val.GetResult();
				goto IL_01a7;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CchatModel_003E5__2 = null;
				_003CchatRoom_003E5__3 = null;
				_003CcontentUniqueId_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CchatModel_003E5__2 = null;
			_003CchatRoom_003E5__3 = null;
			_003CcontentUniqueId_003E5__4 = null;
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
	private struct _003COnPrivateChatHistoryNotify_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PrivateChatHistoryNotify notify;

		public ChatController _003C_003E4__this;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChatController chatController = _003C_003E4__this;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num != 0)
				{
					val = KuroSdkController.Instance.GetSdkBlockingUser().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003COnPrivateChatHistoryNotify_003Ed__27>(ref val, ref this);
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
				ChatModel instance = ChatModel.Instance;
				instance.RemoveChatRowDataByChatRoomType(EChatRoomType.Private);
				IEnumerator<PrivateChatHistoryContentProto> enumerator = notify.AllChats.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						PrivateChatHistoryContentProto current = enumerator.Current;
						int targetUID = current.TargetUID;
						List<ChatContentProto> list = new List<ChatContentProto>();
						bool flag = false;
						IEnumerator<ChatContentProto> enumerator2 = current.Chats.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								ChatContentProto current2 = enumerator2.Current;
								if (result != null)
								{
									string key = ((current2.SenderPsnAccountId != "") ? current2.SenderPsnAccountId : current2.SenderXboxAccountId);
									if (result.ContainsKey(key))
									{
										flag = true;
									}
									else
									{
										list.Add(current2);
									}
								}
								else
								{
									list.Add(current2);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator2?.Dispose();
							}
						}
						if (flag || list.Count <= 0)
						{
							continue;
						}
						PrivateChatRoom privateChatRoom = instance.TryGetPrivateChatRoom(targetUID);
						privateChatRoom.Reset();
						instance.AddPrivateHistoryChatContent(privateChatRoom, list);
						List<ChatContentProto>.Enumerator enumerator3 = list.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								ChatContentProto current3 = enumerator3.Current;
								int senderUID = current3.SenderUID;
								string content = current3.Content;
								ChatContentType chatContentType = current3.ChatContentType;
								bool offlineMsg = current3.OfflineMsg;
								long num2 = MathUtils.Instance.LongToBigInt(current3.UTCTime);
								if (offlineMsg && privateChatRoom != null)
								{
									instance.SetChatRoomRedDot(privateChatRoom, bVisible: true);
								}
								instance.AddChatRowData(senderUID, content, chatContentType, offlineMsg, EChatRoomType.Private, num2, targetUID, null, null, bCheckLength: false);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							}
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
				instance.SortChatRowData();
				instance.ClampChatRowDataListLength();
				IEnumerator<ChatRowData> enumerator4 = instance.GetChatRowDataList().GetEnumerator();
				try
				{
					while (enumerator4.MoveNext())
					{
						ChatRowData current4 = enumerator4.Current;
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("Content", current4.Content);
						buffer[1] = ("TimeStamp", current4.TimeStamp);
						buffer[2] = ("IsOfflineMassage", current4.IsOfflineMassage);
						instance2.Info((ELogModule)151, (ELogAuthor)5, "[ChatDebug]PrivateChatHistoryNotify---打印最终聊天数据", (ReadOnlySpan<(string, object)>)buffer);
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator4?.Dispose();
					}
				}
				chatController.PrivateChatOperateRequest((PrivateChatOperateType)2, 0);
				EventSystem.Instance.Emit(EEventName.OnRefreshChatRowData, p1: true);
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
	private struct _003COnPrivateMessageNotify_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PrivateMessageNotify notify;

		public ChatController _003C_003E4__this;

		private ChatContentProto _003CchatContent_003E5__2;

		private int _003CsenderPlayerId_003E5__3;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChatController chatController = _003C_003E4__this;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num != 0)
				{
					_003CchatContent_003E5__2 = notify.ChatContent;
					_003CsenderPlayerId_003E5__3 = _003CchatContent_003E5__2.SenderUID;
					val = KuroSdkController.Instance.GetSdkBlockingUser().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003COnPrivateMessageNotify_003Ed__21>(ref val, ref this);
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
				string key = ((_003CchatContent_003E5__2.SenderPsnAccountId != "") ? _003CchatContent_003E5__2.SenderPsnAccountId : _003CchatContent_003E5__2.SenderXboxAccountId);
				if (result == null || !result.ContainsKey(key))
				{
					ChatModel instance = ChatModel.Instance;
					PrivateChatRoom privateChatRoom = instance.TryGetPrivateChatRoom(_003CsenderPlayerId_003E5__3);
					string msgId = _003CchatContent_003E5__2.MsgId;
					long num2 = MathUtils.Instance.LongToBigInt(_003CchatContent_003E5__2.UTCTime);
					string content = _003CchatContent_003E5__2.Content;
					ChatContentType chatContentType = _003CchatContent_003E5__2.ChatContentType;
					FriendData friendData = FriendModel.Instance?.GetFriendById(_003CsenderPlayerId_003E5__3);
					if (friendData != null)
					{
						instance.RefreshChatPlayerData(_003CsenderPlayerId_003E5__3, friendData.PlayerHeadPhoto, friendData.PlayerName, friendData.PlayerTitleId, friendData.PlayerTitleStarLevel);
					}
					if (privateChatRoom.GetIsOpen())
					{
						bool offlineMsg = _003CchatContent_003E5__2.OfflineMsg;
						double lastTimeStamp = privateChatRoom.GetLastTimeStamp();
						instance.AddChatContent(privateChatRoom, msgId, _003CsenderPlayerId_003E5__3, content, chatContentType, (ChatChannelNoticeType)0, offlineMsg, num2, lastTimeStamp);
					}
					else
					{
						instance.RequestOpenPrivateChatRoom(privateChatRoom);
						instance.AddChatRowData(_003CsenderPlayerId_003E5__3, content, chatContentType, isOfflineMassage: false, EChatRoomType.Private, num2, _003CsenderPlayerId_003E5__3);
					}
					chatController.PrivateChatOperateRequest((PrivateChatOperateType)2, 0);
					EventSystem.Instance.Emit(EEventName.OnRefreshChatRowData, p1: false);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CchatContent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CchatContent_003E5__2 = null;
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
	private struct _003COpenThirdPartyMessageBox_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = KuroSdkController.Instance.OpenMessageBox(PlayerInfoModel.Instance.GetThirdPartyUserId(), (ESdkMessageBoxMode)3, (ESdkMessageBoxType)6, ESdkPrivilege.Communications).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenThirdPartyMessageBox_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003CSavePrivateHistoryChatAndOpenChatPad_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IEnumerable<ChatContentProto> data;

		public PrivateChatRoom chatRoom;

		public ChatController _003C_003E4__this;

		public int playerId;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChatController chatController = _003C_003E4__this;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num != 0)
				{
					val = KuroSdkController.Instance.GetSdkBlockingUser().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003CSavePrivateHistoryChatAndOpenChatPad_003Ed__26>(ref val, ref this);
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
				List<ChatContentProto> list = new List<ChatContentProto>();
				IEnumerator<ChatContentProto> enumerator = data.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ChatContentProto current = enumerator.Current;
						if (result != null)
						{
							string key = ((current.SenderPsnAccountId != "") ? current.SenderPsnAccountId : current.SenderXboxAccountId);
							if (!result.ContainsKey(key))
							{
								list.Add(current);
							}
						}
						else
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
				ChatModel.Instance.AddPrivateHistoryChatContent(chatRoom, list);
				chatController.PrivateChatOperateRequest((PrivateChatOperateType)1, playerId);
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

	public bool IsInRequestHistory;

	private TimerHandle? DelayPrivateChatDataRequestTimer;

	private readonly Action OnPlayerDead = () =>
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.ChatView))
		{
			UiManager.Instance.CloseView(EUiViewName.ChatView);
		}
	};

	private readonly Action<int> OnSelectChatFriend = (int playerId) =>
	{
		ChatModel.Instance.SelectedPrivateChatFriend(playerId);
	};

	private readonly Action<EUiViewName, int> OnOpenView = (EUiViewName viewName, int id) =>
	{
		if (!(viewName != EUiViewName.ChatView))
		{
			ChatModel.Instance.IsOpenedChatView = true;
			EventSystem.Instance.Emit(EEventName.OnRefreshChatRedDot);
		}
	};

	private readonly Action<int> OnRemoveFriend = (int playerId) =>
	{
		ChatModel.Instance.RemovePrivateChatRoom(playerId);
	};

	private static ChatController? _Instance;

	public static ChatController Instance => _Instance;

	protected override bool OnClear()
	{
		if (DelayPrivateChatDataRequestTimer != null && TimerSystem.GameplayTimeInstance.Has(DelayPrivateChatDataRequestTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayPrivateChatDataRequestTimer);
			DelayPrivateChatDataRequestTimer = null;
		}
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnSelectChatFriend, OnSelectChatFriend);
		EventSystem.Instance.Add(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add(EEventName.OnEnterTeam, (Action)OnEnterTeam);
		EventSystem.Instance.Add(EEventName.OnLeaveTeam, (Action)OnLeaveTeam);
		EventSystem.Instance.Add(EEventName.OnEnterOnlineWorld, (Action)OnEnterOnlineWorld);
		EventSystem.Instance.Add(EEventName.OnLeaveOnlineWorld, (Action)OnLeaveOnlineWorld);
		EventSystem.Instance.Add(EEventName.OnRemoveFriend, OnRemoveFriend);
		EventSystem.Instance.Add(EEventName.ResetModuleByResetToBattleView, OnPlayerDead);
		EventSystem.Instance.Add(EEventName.OnGetFriendInitData, (Action)OnGetFriendInitData);
		EventSystem.Instance.Add<WorldTeamPlayerInfoChangeNotify>(EEventName.OnWorldTeamPlayerInfoChanged, OnWorldTeamPlayerInfoChanged);
		EventSystem.Instance.Add(EEventName.TsSyncChatEnterTeam, (Action)OnEnterTeam);
		EventSystem.Instance.Add(EEventName.TsSyncChatLeaveTeam, (Action)OnLeaveTeam);
		EventSystem.Instance.Add(EEventName.TsSyncChatEnterOnlineWorld, (Action)OnEnterOnlineWorld);
		EventSystem.Instance.Add(EEventName.TsSyncChatLeaveOnlineWorld, (Action)OnLeaveOnlineWorld);
		EventSystem.Instance.Add<double, double, double, double>(EEventName.TsSyncTime, OnTsSyncTime);
		EventSystem.Instance.Add<int>(EEventName.TsSyncAddMutePlayer, TsSyncAddMutePlayer);
		EventSystem.Instance.Add<int>(EEventName.TsSyncRemoveMutePlayer, TsSyncRemoveMutePlayer);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnSelectChatFriend, OnSelectChatFriend);
		EventSystem.Instance.Remove(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Remove(EEventName.OnEnterTeam, (Action)OnEnterTeam);
		EventSystem.Instance.Remove(EEventName.OnLeaveTeam, (Action)OnLeaveTeam);
		EventSystem.Instance.Remove(EEventName.OnEnterOnlineWorld, (Action)OnEnterOnlineWorld);
		EventSystem.Instance.Remove(EEventName.OnLeaveOnlineWorld, (Action)OnLeaveOnlineWorld);
		EventSystem.Instance.Remove(EEventName.OnRemoveFriend, OnRemoveFriend);
		EventSystem.Instance.Remove(EEventName.ResetModuleByResetToBattleView, OnPlayerDead);
		EventSystem.Instance.Remove(EEventName.OnGetFriendInitData, (Action)OnGetFriendInitData);
		EventSystem.Instance.Remove(EEventName.OnWorldTeamPlayerInfoChanged, (Delegate)new Action<WorldTeamPlayerInfoChangeNotify>(OnWorldTeamPlayerInfoChanged));
		EventSystem.Instance.Remove(EEventName.TsSyncChatEnterTeam, (Action)OnEnterTeam);
		EventSystem.Instance.Remove(EEventName.TsSyncChatLeaveTeam, (Action)OnLeaveTeam);
		EventSystem.Instance.Remove(EEventName.TsSyncChatEnterOnlineWorld, (Action)OnEnterOnlineWorld);
		EventSystem.Instance.Remove(EEventName.TsSyncChatLeaveOnlineWorld, (Action)OnLeaveOnlineWorld);
		EventSystem.Instance.Remove(EEventName.TsSyncTime, (Delegate)new Action<double, double, double, double>(OnTsSyncTime));
		EventSystem.Instance.Remove(EEventName.TsSyncAddMutePlayer, (Delegate)new Action<int>(TsSyncAddMutePlayer));
		EventSystem.Instance.Remove(EEventName.TsSyncRemoveMutePlayer, (Delegate)new Action<int>(TsSyncRemoveMutePlayer));
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21956, (Action<IMessage, CallbackStatus>)PrivateMessageNotify);
		Net.Instance.Register((ENotifyMessageId)19107, (Action<IMessage, CallbackStatus>)ChannelChatMessageNotify);
		Net.Instance.Register((ENotifyMessageId)16299, (Action<IMessage, CallbackStatus>)PrivateChatHistoryNotify);
		Net.Instance.Register((ENotifyMessageId)24562, (Action<IMessage, CallbackStatus>)ChannelChatHistoryNotify);
		Net.Instance.Register((ENotifyMessageId)29806, (Action<IMessage, CallbackStatus>)ChatMutePlayerListNotify);
		Net.Instance.Register((ENotifyMessageId)23415, (Action<IMessage, CallbackStatus>)BanChatNotify);
		Net.Instance.Register((ENotifyMessageId)19574, (Action<IMessage, CallbackStatus>)PrivateChatClearNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21956);
		Net.Instance.UnRegister((ENotifyMessageId)19107);
		Net.Instance.UnRegister((ENotifyMessageId)16299);
		Net.Instance.UnRegister((ENotifyMessageId)24562);
		Net.Instance.UnRegister((ENotifyMessageId)29806);
		Net.Instance.UnRegister((ENotifyMessageId)23415);
		Net.Instance.UnRegister((ENotifyMessageId)19574);
	}

	private void OnEnterOnlineWorld()
	{
		if (ChatModel.Instance.GetWorldChatRoom() == null)
		{
			ChatModel.Instance.SetWorldChatRoom(ChatModel.Instance.NewWorldChatRoom());
		}
	}

	private void OnLeaveOnlineWorld()
	{
		ChatModel instance = ChatModel.Instance;
		instance.SetWorldChatRoom(null);
		instance.SetTeamChatRowDataVisible(bVisible: false);
		WorldChatRoom worldChatRoom = instance.GetWorldChatRoom();
		if (worldChatRoom != null)
		{
			instance.SetChatRoomRedDot(worldChatRoom, bVisible: false);
		}
		if (UiManager.Instance.IsViewShow(EUiViewName.ChatView))
		{
			UiManager.Instance.CloseView(EUiViewName.ChatView);
		}
	}

	private void OnEnterTeam()
	{
		ChatModel instance = ChatModel.Instance;
		instance.SetTeamChatRoom(instance.NewTeamChatRoom());
	}

	private void OnLeaveTeam()
	{
		ChatModel instance = ChatModel.Instance;
		instance.SetTeamChatRoom(null);
		instance.SetTeamChatRowDataVisible(bVisible: false);
		TeamChatRoom teamChatRoom = instance.GetTeamChatRoom();
		if (teamChatRoom != null)
		{
			instance.SetChatRoomRedDot(teamChatRoom, bVisible: false);
		}
		if (UiManager.Instance.IsViewShow(EUiViewName.ChatView))
		{
			UiManager.Instance.CloseView(EUiViewName.ChatView);
		}
	}

	private void OnTsSyncTime(double serverTime, double flowTime, double predictedServerCombatTimeOffset, double predictedServerStopTimeOffset)
	{
		Time.Instance.SyncTime(serverTime, flowTime, predictedServerCombatTimeOffset, predictedServerStopTimeOffset);
	}

	private void TsSyncAddMutePlayer(int playerId)
	{
		ChatModel.Instance.AddMutePlayer(playerId);
	}

	private void TsSyncRemoveMutePlayer(int playerId)
	{
		ChatModel.Instance.RemoveMutePlayer(playerId);
	}

	public void PrivateChatRequest(ChatContentType chatContentType, string content, int targetPlayerId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		List<int> limitedPlayerIdList = new List<int>();
		if (!KuroSdkModel.Instance.GetPlayerChatPermission(targetPlayerId))
		{
			limitedPlayerIdList.Add(targetPlayerId);
		}
		KuroSdkController.Instance.GetCommunicationRestricted(PlayerInfoModel.Instance.GetThirdPartyAccountId(), (ESdkCommunicationRestricted state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			if ((int)state == 1)
			{
				ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("CommunicationRectricted", (string)null));
				UniTaskExtensions.Forget(OpenThirdPartyMessageBox());
			}
			else
			{
				if (targetPlayerId == 0)
				{
					Log.Instance.Warn((ELogModule)151, (ELogAuthor)5, "PrivateChatRequest 私聊对象玩家Id不存在", new ReadOnlySpan<(string, object)>(("targetPlayerId", (object)targetPlayerId)));
				}
				PrivateChatRequest val = PrivateChatRequest.Create();
				val.ChatContentType = chatContentType;
				val.Content = content;
				val.TargetUID = targetPlayerId;
				val.XboxBlockedPlayerIds.AddRange((IEnumerable<int>)limitedPlayerIdList);
				Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "PrivateChatRequest 客户端请求私聊聊天", new ReadOnlySpan<(string, object)>(("request", (object)val)));
				Net.Instance.Call((ERequestMessageId)18832, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)ResponseCallback, 0);
			}
		});
		void ResponseCallback(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Invalid comparison between Unknown and I4
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			PrivateChatResponse val = (PrivateChatResponse)msg;
			ChatModel instance = ChatModel.Instance;
			int targetPlayerId2 = ((val != null) ? val.TargetUID : 0);
			ErrorCode val2 = (ErrorCode)((val != null) ? ((int)val.ErrorCode) : 0);
			if ((int)val2 != 0)
			{
				if ((int)val2 == 1200006)
				{
					ShowBanTips((val != null) ? val.BanEndTime : 0);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2, 21677);
				}
			}
			else
			{
				string msgId = val.MsgId;
				string filterMsg = val.FilterMsg;
				int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
				double serverTime = TimeUtil.Instance.GetServerTime();
				PrivateChatRoom privateChatRoom = instance.GetPrivateChatRoom(targetPlayerId2);
				double lastTimeStamp = privateChatRoom.GetLastTimeStamp();
				Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "PrivateChatResponse 私聊聊天服务端回应", new ReadOnlySpan<(string, object)>(("response", (object)val)));
				instance.AddChatContent(privateChatRoom, msgId, valueOrDefault, filterMsg, chatContentType, (ChatChannelNoticeType)0, isOfflineMassage: false, serverTime, lastTimeStamp);
				FriendData friendData = FriendModel.Instance?.GetFriendById(valueOrDefault);
				if (friendData != null)
				{
					instance.RefreshChatPlayerData(valueOrDefault, friendData.PlayerHeadPhoto, friendData.PlayerName, friendData.PlayerTitleId, friendData.PlayerTitleStarLevel);
				}
				PrivateChatOperateRequest((PrivateChatOperateType)2, 0);
				EventSystem.Instance.Emit(EEventName.OnRefreshChatRowData, p1: false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003COpenThirdPartyMessageBox_003Ed__19))]
	private UniTask OpenThirdPartyMessageBox()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenThirdPartyMessageBox_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenThirdPartyMessageBox_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ChannelChatRequest(ChatContentType chatContentType, string content, SubChatChannelType subChannelType)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		if ((int)subChannelType == 1)
		{
			MatchTeamInfo matchTeamInfo = InstanceDungeonModel.Instance.GetMatchTeamInfo();
			if (matchTeamInfo != null)
			{
				foreach (MatchPlayerInfo playerInfo in matchTeamInfo.PlayerInfos)
				{
					list.Add(playerInfo.PlayerId);
				}
			}
		}
		else if ((int)subChannelType == 0)
		{
			List<OnlineTeamData> teamList = OnlineModel.Instance.GetTeamList();
			if (teamList != null)
			{
				foreach (OnlineTeamData item in teamList)
				{
					list.Add(item.PlayerId);
				}
			}
		}
		List<int> limitedPlayerIdList = new List<int>();
		foreach (int item2 in list)
		{
			if (!KuroSdkModel.Instance.GetPlayerChatPermission(item2))
			{
				limitedPlayerIdList.Add(item2);
			}
		}
		KuroSdkController.Instance.GetCommunicationRestricted(PlayerInfoModel.Instance.GetThirdPartyAccountId(), (ESdkCommunicationRestricted state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			if ((int)state == 1)
			{
				ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("CommunicationRectricted", (string)null));
				UniTaskExtensions.Forget(OpenThirdPartyMessageBox());
			}
			else
			{
				ChannelChatRequest val = ChannelChatRequest.Create();
				val.ChannelType = (ChatChannelType)2;
				val.SubChannelType = subChannelType;
				val.ChatContentType = chatContentType;
				val.Content = content;
				val.XboxBlockedPlayerIds.AddRange((IEnumerable<int>)limitedPlayerIdList);
				Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "ChannelChatRequest 客户端请求队伍聊天", new ReadOnlySpan<(string, object)>(("request", (object)val)));
				Net.Instance.Call((ERequestMessageId)18878, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)ResponseCallback, 0);
			}
		});
		static void ResponseCallback(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Invalid comparison between Unknown and I4
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			ChannelChatResponse val = (ChannelChatResponse)msg;
			if (val == null || (int)val.ErrorCode > 0)
			{
				if (val != null && (int)val.ErrorCode == 1200006)
				{
					Instance.ShowBanTips((val != null) ? val.BanEndTime : 0);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView((ErrorCode)((val != null) ? ((int)val.ErrorCode) : 0), 20052);
				}
			}
			else
			{
				Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "ChannelChatRequest 队伍聊天服务端回应", new ReadOnlySpan<(string, object)>(("response", (object)val)));
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnPrivateMessageNotify_003Ed__21))]
	private UniTask OnPrivateMessageNotify(PrivateMessageNotify notify, CallbackStatus? status)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnPrivateMessageNotify_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.notify = notify;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPrivateMessageNotify_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PrivateMessageNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		PrivateMessageNotify notify = (PrivateMessageNotify)msg;
		Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "PrivateMessageNotify 私聊聊天服务端通知", new ReadOnlySpan<(string, object)>(("notify", (object)notify)));
		KuroSdkController.Instance.GetCommunicationRestricted(PlayerInfoModel.Instance.GetThirdPartyAccountId(), (ESdkCommunicationRestricted state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			if ((int)state != 1)
			{
				UniTaskExtensions.Forget(OnPrivateMessageNotify(notify, status));
			}
		});
	}

	[AsyncStateMachine(typeof(_003COnChannelChatMessageNotify_003Ed__23))]
	private UniTask OnChannelChatMessageNotify(ChannelChatMessageNotify notify, CallbackStatus? status)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnChannelChatMessageNotify_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.notify = notify;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnChannelChatMessageNotify_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ChannelChatMessageNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		ChannelChatMessageNotify notify = (ChannelChatMessageNotify)msg;
		Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "ChannelChatMessageNotify 队伍聊天服务端通知", new ReadOnlySpan<(string, object)>(("notify", (object)notify)));
		KuroSdkController.Instance.GetCommunicationRestricted(PlayerInfoModel.Instance.GetThirdPartyAccountId(), (ESdkCommunicationRestricted state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if ((int)state != 1)
			{
				UniTaskExtensions.Forget(Instance.OnChannelChatMessageNotify(notify, status));
			}
		});
	}

	public void PrivateChatHistoryRequest(int playerId)
	{
		KuroSdkController.Instance.GetCommunicationRestricted(PlayerInfoModel.Instance.GetThirdPartyAccountId(), (ESdkCommunicationRestricted state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state != 1)
			{
				PrivateChatHistoryRequest val = PrivateChatHistoryRequest.Create();
				val.TargetUID = playerId;
				IsInRequestHistory = true;
				Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "PrivateChatHistoryRequest 客户端请求最近的私聊记录", new ReadOnlySpan<(string, object)>(("request", (object)val)));
				Action<IMessage, CallbackStatus> action = (IMessage? msg, CallbackStatus? _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Expected Obj, but got Unknown
					//IL_0037: Unknown result type (might be due to invalid IL or missing references)
					//IL_003d: Invalid comparison between Unknown and I4
					//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
					PrivateChatHistoryResponse val2 = (PrivateChatHistoryResponse)msg;
					Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "PrivateChatHistoryResponse 私聊聊天历史服务端回应", new ReadOnlySpan<(string, object)>(("response", (object)val2)));
					if (val2 != null && (int)val2.ErrorCode <= 0)
					{
						IsInRequestHistory = false;
						ChatModel instance = ChatModel.Instance;
						PrivateChatHistoryContentProto val3 = ((val2 != null) ? val2.Data : null);
						int num = ((val3 != null) ? val3.TargetUID : 0);
						if (num != 0)
						{
							PrivateChatRoom privateChatRoom = instance.GetPrivateChatRoom(num);
							if (privateChatRoom != null)
							{
								RepeatedField<ChatContentProto> val4 = ((val3 != null) ? val3.Chats : null);
								if (val4 != null && val4.Count > 0)
								{
									UniTaskExtensions.Forget(SavePrivateHistoryChatAndOpenChatPad(privateChatRoom, (IEnumerable<ChatContentProto>)val4, playerId));
								}
							}
						}
					}
				};
				Net.Instance.Call((ERequestMessageId)20338, (IMessage)(object)val, action, 0);
			}
		});
	}

	[AsyncStateMachine(typeof(_003CSavePrivateHistoryChatAndOpenChatPad_003Ed__26))]
	private UniTask SavePrivateHistoryChatAndOpenChatPad(PrivateChatRoom chatRoom, IEnumerable<ChatContentProto> data, int playerId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSavePrivateHistoryChatAndOpenChatPad_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chatRoom = chatRoom;
		obj.data = data;
		obj.playerId = playerId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSavePrivateHistoryChatAndOpenChatPad_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPrivateChatHistoryNotify_003Ed__27))]
	private UniTask OnPrivateChatHistoryNotify(PrivateChatHistoryNotify notify, CallbackStatus? status)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnPrivateChatHistoryNotify_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.notify = notify;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPrivateChatHistoryNotify_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PrivateChatHistoryNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		PrivateChatHistoryNotify notify = (PrivateChatHistoryNotify)msg;
		Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "PrivateChatHistoryNotify 服务端推送最近的私人聊天历史记录", default(ReadOnlySpan<(string, object)>));
		KuroSdkController.Instance.GetCommunicationRestricted(PlayerInfoModel.Instance.GetThirdPartyAccountId(), (ESdkCommunicationRestricted state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			if ((int)state != 1)
			{
				UniTaskExtensions.Forget(OnPrivateChatHistoryNotify(notify, status));
			}
		});
	}

	[AsyncStateMachine(typeof(_003COnChannelChatHistoryNotify_003Ed__29))]
	private UniTask OnChannelChatHistoryNotify(ChannelChatHistoryNotify notify, CallbackStatus? status)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnChannelChatHistoryNotify_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.notify = notify;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnChannelChatHistoryNotify_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ChannelChatHistoryNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		ChannelChatHistoryNotify notify = (ChannelChatHistoryNotify)msg;
		Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "ChannelChatHistoryNotify 服务端推送最近的队伍聊天历史记录", default(ReadOnlySpan<(string, object)>));
		KuroSdkController.Instance.GetCommunicationRestricted(PlayerInfoModel.Instance.GetThirdPartyAccountId(), (ESdkCommunicationRestricted state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if ((int)state != 1)
			{
				UniTaskExtensions.Forget(Instance.OnChannelChatHistoryNotify(notify, status));
			}
		});
	}

	private void ChatMutePlayerListNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ChatMutePlayerListNotify val = (ChatMutePlayerListNotify)msg;
		Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "ChatMutePlayerListNotify 服务端通知屏蔽列表", new ReadOnlySpan<(string, object)>(("notify", (object)val)));
		ChatModel instance = ChatModel.Instance;
		instance.ClearAllMutePlayer();
		foreach (int item in val.PlayerId)
		{
			instance.AddMutePlayer(item);
		}
	}

	public void ChatMutePlayerRequest(int playerId, bool bMute)
	{
		ChatMutePlayerRequest val = ChatMutePlayerRequest.Create();
		val.TargetUID = playerId;
		val.Mute = bMute;
		Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "ChatMutePlayerRequest 客户端请求屏蔽", new ReadOnlySpan<(string, object)>(("request", (object)val)));
		Net.Instance.Call((ERequestMessageId)26518, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)ChatMutePlayerResponse, 0);
		if (bMute)
		{
			ChatModel.Instance.AddMutePlayer(playerId);
			EventSystem.Instance.Emit(EEventName.CsRequestAddMutePlayer, playerId);
		}
		else
		{
			ChatModel.Instance.RemoveMutePlayer(playerId);
			EventSystem.Instance.Emit(EEventName.CsRequestRemoveMutePlayer, playerId);
		}
	}

	private void ChatMutePlayerResponse(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ChatMutePlayerResponse val = (ChatMutePlayerResponse)msg;
		Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "ChatMutePlayerResponse 服务端屏蔽回应", new ReadOnlySpan<(string, object)>(("response", (object)val)));
		RepeatedField<int> val2 = ((val != null) ? val.RemoveMutes : null);
		if (val2 == null || val2.Count == 0)
		{
			return;
		}
		ChatModel instance = ChatModel.Instance;
		foreach (int item in val2)
		{
			instance.RemoveMutePlayer(item);
			EventSystem.Instance.Emit(EEventName.CsRequestRemoveMutePlayer, item);
		}
	}

	public void ChatReportPush(int targetPlayerId)
	{
	}

	private void BanChatNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BanChatNotify val = (BanChatNotify)msg;
		ShowBanTips(val.BanEndTime);
	}

	private void ShowBanTips(long time)
	{
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat8((double)time - TimeUtil.Instance.GetServerTime());
		string text = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_BanChatTextTime_Text", (string)null), new string[1] { remainTimeDataFormat.CountDownText });
		ScrollingTipsController.Instance.ShowTipsByText(text);
	}

	private void PrivateChatClearNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PrivateChatClearNotify val = (PrivateChatClearNotify)msg;
		Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "PrivateMessageNotify 私聊聊天服务端通知删除信息", new ReadOnlySpan<(string, object)>(("notify", (object)val)));
		foreach (int item in val.PlayerId)
		{
			ChatModel.Instance.DeletePrivateChat(item);
			ChatModel.Instance.GetPrivateChatRoom(item)?.Close();
			EventSystem.Instance.Emit(EEventName.OnClosePrivateChatRoom, item);
		}
		EventSystem.Instance.Emit(EEventName.OnRefreshChatRowData, p1: false);
	}

	public void PrivateChatOperateRequest(PrivateChatOperateType operateType, int targetPlayerId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		PrivateChatOperateRequest val = PrivateChatOperateRequest.Create();
		val.OperateType = operateType;
		val.TarPlayerId = targetPlayerId;
		Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "PrivateChatOperateRequest 客户端请求聊天操作", new ReadOnlySpan<(string, object)>(("request", (object)val)));
		Net.Instance.Call((ERequestMessageId)16521, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)PrivateChatOperateResponse, 0);
		if ((int)operateType == 0)
		{
			ChatModel.Instance.ClosePrivateChatRoom(targetPlayerId);
		}
	}

	private void PrivateChatOperateResponse(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		PrivateChatOperateResponse val = (PrivateChatOperateResponse)msg;
		if (val == null || (int)val.ErrorCode != 1200006)
		{
			Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "PrivateChatOperateResponse 聊天操作回应", new ReadOnlySpan<(string, object)>(("response", (object)val)));
		}
	}

	public void OpenFriendChat(int friendPlayerId)
	{
		ChatModel.Instance.SelectedPrivateChatFriend(friendPlayerId);
		UiManager.Instance.OpenView(EUiViewName.ChatView);
	}

	public void TryActiveDeleteFriendTips(int playerId)
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.ChatView))
		{
			ChatRoom joinedChatRoom = ChatModel.Instance.GetJoinedChatRoom();
			if (joinedChatRoom != null && joinedChatRoom is PrivateChatRoom && ((PrivateChatRoom)joinedChatRoom).GetTargetPlayerId() == playerId)
			{
				ScrollingTipsController.Instance.ShowTipsById("DeleteFriendText");
			}
		}
	}

	private void OnGetFriendInitData()
	{
		PrivateChatDataRequest();
	}

	private void PrivateChatDataRequest()
	{
		PrivateChatDataRequest val = PrivateChatDataRequest.Create();
		Net.Instance.Call((ERequestMessageId)17748, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected Obj, but got Unknown
			PrivateChatDataResponse val2 = (PrivateChatDataResponse)msg;
			if (((int)val2 == 0 || !val2.LoadSucc) && (DelayPrivateChatDataRequestTimer == null || !TimerSystem.GameplayTimeInstance.Has(DelayPrivateChatDataRequestTimer)))
			{
				Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "PrivateChatDataResponse 服务端加载聊天数据失败，等待一段时间后重新请求", new ReadOnlySpan<(string, object)>(("DelayTime", (object)60000)));
				DelayPrivateChatDataRequestTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)OnDelayPrivateChatDataRequest, 60000f, (Stat)null, (string)null, true, 1f);
			}
		}), 0);
	}

	private void OnDelayPrivateChatDataRequest(float delta)
	{
		Log.Instance.Info((ELogModule)151, (ELogAuthor)5, "PrivateChatDataResponse 开始重新请求", default(ReadOnlySpan<(string, object)>));
		PrivateChatDataRequest();
		DelayPrivateChatDataRequestTimer = null;
	}

	private void OnWorldTeamPlayerInfoChanged(WorldTeamPlayerInfoChangeNotify message)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected I4, but got Unknown
		int playerId = message.PlayerId;
		ChatPlayerData chatPlayerData = ChatModel.Instance.GetChatPlayerData(playerId);
		if (chatPlayerData != null)
		{
			WorldTeamPlayerChangeType changeType = message.ChangeType;
			switch ((int)changeType)
			{
			case 1:
				chatPlayerData.SetPlayerIcon(message.IntValue);
				break;
			case 0:
				chatPlayerData.SetPlayerName(message.StringValue);
				break;
			case 4:
				chatPlayerData.SetPlayerTitle(message.StringValue);
				break;
			case 5:
				chatPlayerData.SetSex(message.IntValue);
				break;
			}
			EventSystem.Instance.Emit(EEventName.OnChatPlayerInfoChanged, playerId);
		}
	}

	public void RequestChatOption(int playerId)
	{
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

	public static ChatController GetOrCreateInstance()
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
		_Instance = new ChatController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ChatController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
