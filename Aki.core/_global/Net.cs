using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Core.Extensions;
using CSharpScript.Core.Net;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

public class Net : Singleton
{
	public enum EMsgTypeIndex
	{
		Request,
		Response
	}

	public interface IMessageCallBack
	{
		void Invoke(IMessage? message, CallbackStatus? callbackStatus);
	}

	public sealed class MessageCallback(Action<IMessage?, CallbackStatus?>? callback) : IMessageCallBack
	{
		private readonly Action<IMessage?, CallbackStatus?>? Callback = callback;

		public void Invoke(IMessage? message, CallbackStatus? callbackStatus)
		{
			try
			{
				Callback?.Invoke(message, callbackStatus);
			}
			catch (Exception error)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("声明类型", Callback?.Method.DeclaringType?.FullName);
				buffer[1] = ("方法:", Callback?.Method.Name);
				instance.ErrorWithStack((ELogModule)18, (ELogAuthor)64, "Callback执行异常:", error, buffer);
			}
		}
	}

	private enum EMessageType
	{
		Request = 1,
		Response,
		Exception,
		Push
	}

	public enum EServerEncryptType
	{
		NoEncrypt = 0,
		Aes = 2
	}

	private enum EClientEncryptType
	{
		Aes,
		NoEncrypt,
		Rsa
	}

	private enum EKcpConnectStatus
	{
		NoConnect,
		Connecting,
		Connected
	}

	public enum EConnectResult
	{
		Success,
		Timeout,
		Disconnect,
		Other,
		TCPConnectFailed,
		TCPConnectTimeOut
	}

	public enum EDisconnectReason
	{
		Logout,
		Reconnect,
		LoginFail
	}

	public class CallbackStatus
	{
		public object? UserData;

		public bool IsFinished = true;

		private int Count;

		private readonly EMessageId CallbackMessageId;

		public EMessageId MessageId
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return CallbackMessageId;
			}
		}

		public bool IsJobFinished => IsFinished;

		public int CallbackCount => Count;

		public CallbackStatus(EMessageId messageId)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			CallbackMessageId = messageId;
		}

		public void IncrementCount()
		{
			Count++;
		}
	}

	public delegate void WrappedCallback(CallbackStatus status);

	private class CallbackQueueItem
	{
		private readonly CallbackStatus Status;

		private readonly bool IsPausedInternal;

		private readonly EMessageId MessageId;

		private readonly long ReceivedTimeMs;

		private readonly Nullable RequestId;

		private readonly int? RpcId;

		private readonly IMessageCallBack? Handle;

		private readonly IMessage? Message;

		public CallbackQueueItem(WrappedCallback callback, EMessageId messageId, bool isPaused)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			Status = new CallbackStatus(messageId);
			IsPausedInternal = isPaused;
			MessageId = messageId;
			ReceivedTimeMs = 0L;
			RequestId = null;
			RpcId = null;
			Handle = null;
			Message = null;
		}

		public CallbackQueueItem(EMessageId messageId, bool isPaused, long receivedTimeMs, Nullable requestId, int? rpcId, IMessageCallBack? handle, IMessage? message)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			Status = new CallbackStatus(messageId);
			IsPausedInternal = isPaused;
			MessageId = messageId;
			ReceivedTimeMs = receivedTimeMs;
			RequestId = requestId;
			RpcId = rpcId;
			Handle = handle;
			Message = message;
		}

		public bool DoCallback()
		{
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			Stat value = null;
			if (Instance.IsNetStatEnable)
			{
				Instance.MessageIdStatMap.TryGetValue(MessageId, out value);
			}
			if (Instance.IsNetLogEnabled && Status.CallbackCount == 0)
			{
				long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - ReceivedTimeMs;
				if (num > 67)
				{
					Instance.MessageIdNameMap.TryGetValue(MessageId, out string value2);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("delay", num);
					buffer[1] = ("msg", value2);
					instance.Warn((ELogModule)18, (ELogAuthor)31, "callback exceeds limit", buffer);
				}
			}
			try
			{
				if (Status.CallbackCount == 0 && RequestId.HasValue && (NetDefine.ProtoConfig[(EMessageId)RequestId.Value] & 4) == 4)
				{
					Instance.RemoveRequestMaskHandle?.Invoke(RpcId ?? 0);
				}
				Handle?.Invoke(Message, Status);
			}
			catch (Exception ex)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("messageId", MessageId);
				buffer2[1] = ("error", ex.Message);
				instance2.ErrorWithStack((ELogModule)18, (ELogAuthor)31, "callback执行异常", ex, buffer2);
			}
			finally
			{
				Status.IncrementCount();
			}
			return Status.IsJobFinished;
		}

		public bool IsPaused()
		{
			return IsPausedInternal;
		}
	}

	public enum EServerLoginState
	{
		NoLogin,
		AskingProtoKey,
		ProtoKeyReady,
		DoingLogin,
		FinishedLogin,
		Logout
	}

	private enum EKcpErrorCodeLevel1
	{
		NoError,
		SocketReceiveError,
		PayloadError,
		DecryptError,
		KcpRecvError
	}

	private enum EKcpConnectError
	{
		CrcCheckError = -4
	}

	private enum ESocketErrors
	{
		SE_NO_ERROR
	}

	public class SendMessageCache : IDisposable
	{
		public int RpcId;

		public int SeqNo;

		public EMessageId MessageId;

		private byte[]? EncodeMessageBuffer;

		private int MessageSize;

		public long SendTimeMs;

		public TimerHandle? TimeoutHandle;

		public IMessageCallBack? Handle;

		public bool InList;

		public Span<byte> EncodeMessage
		{
			get
			{
				if (EncodeMessageBuffer == null)
				{
					return Span<byte>.Empty;
				}
				return new Span<byte>(EncodeMessageBuffer, 0, MessageSize);
			}
		}

		public static SendMessageCache NullMessageCache { get; } = new SendMessageCache(null, null, null, null, null);

		public SendMessageCache(int? rpcId, int? seqNo, Nullable id, Span<byte> encodeMessage, IMessageCallBack? handle)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			RpcId = rpcId.GetValueOrDefault();
			SeqNo = seqNo.GetValueOrDefault();
			MessageId = id.GetValueOrDefault();
			if (!encodeMessage.IsEmpty)
			{
				EncodeMessageBuffer = ArrayPool<byte>.Shared.Rent(encodeMessage.Length);
				MessageSize = encodeMessage.Length;
				encodeMessage.CopyTo(EncodeMessageBuffer);
			}
			Handle = handle;
			SendTimeMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			TimeoutHandle = null;
		}

		public void ClearHandle()
		{
			Handle = null;
		}

		public void Dispose()
		{
			if (EncodeMessageBuffer != null)
			{
				ArrayPool<byte>.Shared.Return(EncodeMessageBuffer);
				EncodeMessageBuffer = null;
				MessageSize = 0;
			}
		}

		public static void DisposeAndRemoveBefore(LinkedList<SendMessageCache> list, LinkedNode<SendMessageCache> node, bool includeThis)
		{
			SendMessageCache? element = node.Element;
			if (element == null || !element.InList)
			{
				return;
			}
			LinkedNode<SendMessageCache> linkedNode = list.GetHeadNextNode();
			while (linkedNode != null && linkedNode != node)
			{
				linkedNode.Element?.Dispose();
				if (linkedNode.Element != null)
				{
					linkedNode.Element.InList = false;
				}
				linkedNode = linkedNode.Next;
			}
			if (includeThis)
			{
				node.Element?.Dispose();
				node.Element.InList = false;
			}
			list.RemoveNodesBeforeThis(node, includeThis);
		}

		public static void DisposeAllAndClear(LinkedList<SendMessageCache> list)
		{
			for (LinkedNode<SendMessageCache> linkedNode = list.GetHeadNextNode(); linkedNode != null; linkedNode = linkedNode.Next)
			{
				linkedNode.Element?.Dispose();
				if (linkedNode.Element != null)
				{
					linkedNode.Element.InList = false;
				}
			}
			list.RemoveAllNodeWithoutHead();
		}
	}

	public delegate void TExceptionHandle(int rpcId, int errorCode, int messageId, object? message, string errorMessage);

	public delegate void TConnectResultCallback(EConnectResult result);

	public delegate void TNetworkErrorHandle(int errorCode);

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCallAsync_003Ed__105 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IMessage> _003C_003Et__builder;

		public Net _003C_003E4__this;

		public ERequestMessageId requestMessageId;

		public IMessage message;

		public int timeoutMs;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Net net = _003C_003E4__this;
			IMessage result;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					UniTaskCompletionSource<IMessage> tcs = new UniTaskCompletionSource<IMessage>();
					net.Call(requestMessageId, message, (IMessage? response, CallbackStatus? callbackStatus) =>
					{
						tcs.TrySetResult(response);
					}, timeoutMs);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CCallAsync_003Ed__105>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CConnectAsync_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EConnectResult> _003C_003Et__builder;

		public Net _003C_003E4__this;

		public string ip;

		public int port;

		public int timeoutMsPerTry;

		public int retryCount;

		private Awaiter<EConnectResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Net net = _003C_003E4__this;
			EConnectResult result;
			try
			{
				Awaiter<EConnectResult> val;
				if (num != 0)
				{
					UniTaskCompletionSource<EConnectResult> tcs = new UniTaskCompletionSource<EConnectResult>();
					net.Connect(ip, port, (EConnectResult eConnectResult) =>
					{
						tcs.TrySetResult(eConnectResult);
					}, timeoutMsPerTry, retryCount);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EConnectResult>, _003CConnectAsync_003Ed__92>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	public const bool ENABLE_NET_STAT = true;

	public const bool ENABLE_NET_LOG = true;

	public const bool ENABLE_HEARTBEAT_LOG = true;

	public const bool ENABLE_SYNC_LOG = true;

	public const bool ENABLE_MESSAGE_LOG = false;

	private readonly Dictionary<EServerEncryptType, EClientEncryptType> s2cEncryptType = new Dictionary<EServerEncryptType, EClientEncryptType>
	{
		[EServerEncryptType.NoEncrypt] = EClientEncryptType.NoEncrypt,
		[EServerEncryptType.Aes] = EClientEncryptType.Aes
	};

	private long LastReceiveTimeMsInternal;

	public bool UseBudget = true;

	private UKuroKcpClient? KcpClient;

	[StaticVariableRuleIgnore]
	private static readonly Random SharedRandom;

	private TConnectResultCallback? ConnectCallback;

	private string ConnectServerIp = "";

	private int ConnectServerPort;

	private int ConnectTimeoutMsPerTry;

	private TimerHandle? ConnectTimeoutTimer;

	private int ConnectRetryCount;

	private int ConnectMaxRetryCount;

	private readonly Dictionary<ENotifyMessageId, IMessageCallBack> NotifyHandles = new Dictionary<ENotifyMessageId, IMessageCallBack>();

	private readonly HashSet<ERequestMessageId> RequestLock = new HashSet<ERequestMessageId>();

	private readonly LinkedList<SendMessageCache> MessageCacheList = new LinkedList<SendMessageCache>(SendMessageCache.NullMessageCache);

	private readonly Dictionary<int, LinkedNode<SendMessageCache>> RequestMessageMap = new Dictionary<int, LinkedNode<SendMessageCache>>();

	private readonly Dictionary<EMessageId, string> MessageIdNameMap = new Dictionary<EMessageId, string>();

	private readonly Dictionary<EMessageId, Stat> MessageIdStatMap = new Dictionary<EMessageId, Stat>();

	private readonly Stat StatCall = Stat.Create("Net.Call");

	private readonly Stat StatSend = Stat.Create("Net.SendInternal");

	private HashSet<ERequestMessageId> CanTimeOutMessages = new HashSet<ERequestMessageId>();

	private short RpcId;

	private int UpStreamSeqNo;

	private int DownStreamSeqNo;

	private EKcpConnectStatus KcpConnectStatus;

	private EServerLoginState LoginState;

	private bool IsReconnecting;

	private bool IsNetLogEnabled;

	private bool IsNetStatEnable;

	private bool IsHeartLogEnabled;

	private bool IsSyncLogEnabled;

	private TExceptionHandle ExceptionHandle;

	private Action<int> AddRequestMaskHandle;

	private Action<int> RemoveRequestMaskHandle;

	private TNetworkErrorHandle NetErrorHandle;

	private CallbackQueueItem? CurrentProcessedCallback;

	private readonly LinkedList<CallbackQueueItem> CallbackList = new LinkedList<CallbackQueueItem>(new CallbackQueueItem((CallbackStatus status) =>
	{
	}, (EMessageId)103, isPaused: true));

	private int NonePausedCallbackCount;

	private bool IsNotifyCallbackPausedInternal;

	private readonly Stat StatAddRequestMask = Stat.Create("Net.AddRequestMask");

	private readonly Stat StatRemoveRequestMask = Stat.Create("Net.RemoveRequestMask");

	private readonly Stat StatEncode = Stat.Create("Net.Encode");

	private static Net? _instance;

	public float RttMs => NetInfo.Instance.RttMs;

	public float LastReceiveTimeMs => LastReceiveTimeMsInternal;

	public static Net Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new Net();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void StartReconnecting()
	{
		IsReconnecting = true;
	}

	private void EndReconnecting()
	{
		IsReconnecting = false;
	}

	public bool IsServerConnected()
	{
		if (!IsReconnecting)
		{
			return LoginState == EServerLoginState.FinishedLogin;
		}
		return true;
	}

	public bool IsFinishLogin()
	{
		return LoginState == EServerLoginState.FinishedLogin;
	}

	public void ChangeState1()
	{
		LoginState = EServerLoginState.AskingProtoKey;
	}

	private void ChangeStateKeyReady()
	{
		if (LoginState != EServerLoginState.AskingProtoKey)
		{
			PrintChangeStateError(EServerLoginState.ProtoKeyReady);
		}
		LoginState = EServerLoginState.ProtoKeyReady;
	}

	private bool IsProtoKeyReady()
	{
		if (LoginState >= EServerLoginState.ProtoKeyReady)
		{
			return LoginState <= EServerLoginState.FinishedLogin;
		}
		return false;
	}

	public void ChangeStateEnterGame()
	{
		if (LoginState != EServerLoginState.ProtoKeyReady && LoginState != EServerLoginState.DoingLogin)
		{
			PrintChangeStateError(EServerLoginState.DoingLogin);
		}
		LoginState = EServerLoginState.DoingLogin;
	}

	private void ChangeStateFinishLogin()
	{
		if (LoginState != EServerLoginState.DoingLogin)
		{
			PrintChangeStateError(EServerLoginState.FinishedLogin);
		}
		LoginState = EServerLoginState.FinishedLogin;
		EndReconnecting();
	}

	public bool IsNotifyCallbackPaused()
	{
		return IsNotifyCallbackPausedInternal;
	}

	public void PauseAllNotifyCallback()
	{
		IsNotifyCallbackPausedInternal = true;
		Log.Instance.Info((ELogModule)18, (ELogAuthor)31, "暂停消息处理", default(ReadOnlySpan<(string, object)>));
	}

	public void ResumeAllNotifyCallback()
	{
		IsNotifyCallbackPausedInternal = false;
		Log.Instance.Info((ELogModule)18, (ELogAuthor)31, "恢复消息处理", default(ReadOnlySpan<(string, object)>));
	}

	private void PrintChangeStateError(EServerLoginState destState)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Current", LoginState);
		buffer[1] = ("Dest", destState);
		instance.Error((ELogModule)18, (ELogAuthor)31, "状态切换错误", buffer);
	}

	public void SetNetworkErrorHandle(TNetworkErrorHandle handle)
	{
		NetErrorHandle = handle;
	}

	public void SetExceptionHandle(TExceptionHandle handle)
	{
		ExceptionHandle = handle;
	}

	public void SetAddRequestMaskHandle(Action<int> handle)
	{
		AddRequestMaskHandle = handle;
	}

	public void SetRemoveRequestMaskHandle(Action<int> handle)
	{
		RemoveRequestMaskHandle = handle;
	}

	public bool Initialize()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		SetKcpConnectStatus(EKcpConnectStatus.NoConnect);
		KcpClient = new UKuroKcpClient();
		if (Info.Instance.PlatformType == ESourcePlatformType.IOS)
		{
			KcpClient.UseNewResolveIp = false;
		}
		KcpClient.IsTickDrivenOutside = true;
		KcpClient.OnConnectSuccess.Add((Action)OnKcpConnectSuccess);
		KcpClient.OnRecResp.Bind((Action<int, short, ushort, FArrayBuffer>)OnReceiveResponse);
		KcpClient.OnRecException.Bind((Action<int, short, uint, FArrayBuffer>)OnReceiveException);
		KcpClient.OnRecTcpException.Bind((Action<uint>)OnReceiveTcpException);
		KcpClient.OnRecPush.Bind((Action<int, ushort, FArrayBuffer>)OnReceivePush);
		KcpClient.OnError.Bind((Action<int, int, int, int, int>)OnError);
		KcpClient.SetEnType((byte)2, (short)111);
		KcpClient.SetEnType((byte)2, (short)112);
		bool disableCrc = false;
		UKuroVariableFunctionLibrary.GetBoolValue("DisableCrc", ref disableCrc);
		NetInfo.Instance.DisableCrc = disableCrc;
		RpcId = 0;
		UpStreamSeqNo = 0;
		DownStreamSeqNo = 0;
		FillMessageNameAndStatMap(NetDefine.PushMessageIds, "Net.Push", createStat: true);
		FillMessageNameAndStatMap(NetDefine.RequestMessageIds, "Net.Request", createStat: false);
		FillMessageNameAndStatMap(NetDefine.ResponseMessageIds, "Net.Response", createStat: true);
		FillMessageNameAndStatMap(NetDefine.NotifyMessageIds, "Net.Notify", createStat: true);
		uint num = 1000u;
		if (KcpClient.RemoteMtu != 0)
		{
			num = KcpClient.RemoteMtu;
		}
		uint kcpSegmentSize = (num - 24) * 127;
		KcpClient.SetKcpMtu((int)num);
		KcpClient.SetKcpSegmentSize((int)kcpSegmentSize);
		KcpClient.SetKcpWndSize(256, 256);
		KcpClient.SetKcpNoDelay(1, 10, 2, 1);
		KcpClient.SetKcpStream(true);
		NetGameBudgetOnceTaskGroup groupObject = new NetGameBudgetOnceTaskGroup(new FName("NetOnceTaskGroup"), 100, IsCacheQueueEmpty, ConsumeCacheQueue);
		GameBudgetInterfaceController.Instance.RegisterOnceTaskCustomGroup(groupObject);
		return true;
	}

	public void Tick(float deltaTime)
	{
		if (KcpClient != null)
		{
			KcpClient.TickOutside(deltaTime);
		}
	}

	public void InitCanTimerOutMessage(HashSet<ERequestMessageId> messageIdsSet)
	{
		CanTimeOutMessages = messageIdsSet;
	}

	private bool IsCacheQueueEmpty()
	{
		if (CallbackList.Count == 0)
		{
			return true;
		}
		if (IsNotifyCallbackPausedInternal && NonePausedCallbackCount == 0)
		{
			return true;
		}
		return false;
	}

	private bool CallCurrentCallback()
	{
		if (CurrentProcessedCallback != null)
		{
			if (CurrentProcessedCallback.DoCallback())
			{
				CurrentProcessedCallback = null;
			}
			return true;
		}
		return false;
	}

	private void ConsumeCacheQueue()
	{
		if (CallCurrentCallback())
		{
			return;
		}
		LinkedNode<CallbackQueueItem> linkedNode = CallbackList.GetHeadNextNode();
		while (linkedNode != null)
		{
			if (IsNotifyCallbackPausedInternal)
			{
				CallbackQueueItem? element = linkedNode.Element;
				if (element != null && element.IsPaused())
				{
					linkedNode = linkedNode.Next;
					continue;
				}
			}
			CurrentProcessedCallback = linkedNode.Element;
			CallbackList.RemoveNode(linkedNode);
			NonePausedCallbackCount -= ((!(linkedNode.Element?.IsPaused() ?? false)) ? 1 : 0);
			CallCurrentCallback();
			break;
		}
	}

	public void Connect(string ip, int port, TConnectResultCallback callback, int timeoutMsPerTry, int retryCount)
	{
		if (!CanKcpConnect())
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)8, "已经连接或者正在连接中", default(ReadOnlySpan<(string, object)>));
			callback(EConnectResult.Other);
			return;
		}
		ConnectCallback = callback;
		ConnectMaxRetryCount = retryCount;
		ConnectRetryCount = 0;
		ConnectServerIp = ip;
		ConnectServerPort = port;
		ConnectTimeoutMsPerTry = timeoutMsPerTry;
		DoConnect();
	}

	[AsyncStateMachine(typeof(_003CConnectAsync_003Ed__92))]
	public UniTask<EConnectResult> ConnectAsync(string ip, int port, int timeoutMsPerTry, int retryCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CConnectAsync_003Ed__92 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EConnectResult>.Create();
		obj._003C_003E4__this = this;
		obj.ip = ip;
		obj.port = port;
		obj.timeoutMsPerTry = timeoutMsPerTry;
		obj.retryCount = retryCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConnectAsync_003Ed__92>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Disconnect(EDisconnectReason disconnectReason)
	{
		Log.Instance.Info((ELogModule)18, (ELogAuthor)31, "断开连接", ("Reason", (object)disconnectReason));
		SetKcpConnectStatus(EKcpConnectStatus.NoConnect);
		if (ConnectCallback != null)
		{
			SetConnectResult(EConnectResult.Disconnect);
		}
		if (disconnectReason == EDisconnectReason.Logout)
		{
			LoginState = EServerLoginState.Logout;
		}
		else
		{
			LoginState = EServerLoginState.NoLogin;
		}
		if (disconnectReason != EDisconnectReason.Reconnect)
		{
			CleanMessageCaches();
			RpcId = 0;
			UpStreamSeqNo = 0;
			EndReconnecting();
		}
	}

	public unsafe void SetDynamicProtoKey(EServerEncryptType sType, byte[] key)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		EClientEncryptType eClientEncryptType = Instance.s2cEncryptType[sType];
		ChangeStateKeyReady();
		fixed (byte* arrayDataReference = &MemoryMarshal.GetArrayDataReference(key))
		{
			FArrayBuffer val = new FArrayBuffer
			{
				Data = arrayDataReference,
				Length = (ulong)key.Length
			};
			if (!KcpClient.SetK((byte)eClientEncryptType, ref val))
			{
				Log.Instance.Warn((ELogModule)18, (ELogAuthor)22, "网络 key 设置失败", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	public int GetDownStreamSeqNo()
	{
		return DownStreamSeqNo;
	}

	public unsafe (int, int, string, string) GetCachedMessageData(int seqNo)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected I4, but got Unknown
		LinkedNode<SendMessageCache> linkedNode = MessageCacheList.GetHeadNextNode();
		SendMessageCache sendMessageCache = null;
		while (linkedNode != null)
		{
			if (linkedNode.Element.SeqNo == seqNo)
			{
				sendMessageCache = linkedNode.Element;
				break;
			}
			linkedNode = linkedNode.Next;
		}
		if (sendMessageCache != null)
		{
			Span<byte> encodeMessage = sendMessageCache.EncodeMessage;
			fixed (byte* data = encodeMessage)
			{
				FArrayBuffer val = new FArrayBuffer
				{
					Data = data
				};
				encodeMessage = sendMessageCache.EncodeMessage;
				val.Length = (ulong)encodeMessage.Length;
				FArrayBuffer val2 = val;
				string[] array = KcpClient.GetDebugString(ref val2, ";", (short)sendMessageCache.MessageId, sendMessageCache.SeqNo).Split(';');
				return ((int)sendMessageCache.MessageId, int.Parse(array[0]), array[1], array[3]);
			}
		}
		return (0, 0, "", "");
	}

	public int GetUnVerifiedMessageCount()
	{
		return MessageCacheList.Count;
	}

	public void ReconnectSuccessAndReSend(int lastReceivedClientSeq)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)18, (ELogAuthor)31, "重连流程", ("lastReceived", (object)lastReceivedClientSeq));
		int count = MessageCacheList.Count;
		if (count > 0)
		{
			LinkedNode<SendMessageCache> linkedNode = MessageCacheList.GetHeadNextNode();
			bool includeThis = false;
			while (linkedNode != null)
			{
				int seqNo = linkedNode.Element.SeqNo;
				if (seqNo >= lastReceivedClientSeq)
				{
					includeThis = seqNo == lastReceivedClientSeq;
					break;
				}
				linkedNode = linkedNode.Next;
			}
			if (linkedNode != null)
			{
				SendMessageCache.DisposeAndRemoveBefore(MessageCacheList, linkedNode, includeThis);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("beforeCount", count);
				buffer[1] = ("afterCount", MessageCacheList.Count);
				buffer[2] = ("find SeqNo", linkedNode.Element.SeqNo);
				instance.Info((ELogModule)18, (ELogAuthor)31, "重连流程, 清理掉已经被服务器收到的缓存消息", buffer);
			}
		}
		if (MessageCacheList.Count > 0)
		{
			int num = 0;
			int num2 = 0;
			EMessageId val = (EMessageId)0;
			for (LinkedNode<SendMessageCache> linkedNode2 = MessageCacheList.GetHeadNextNode(); linkedNode2 != null; linkedNode2 = linkedNode2.Next)
			{
				SendMessageCache element = linkedNode2.Element;
				EMessageId messageId = element.MessageId;
				if ((NetDefine.ProtoConfig[messageId] & 3) != 0)
				{
					int rpcId = element.RpcId;
					EMessageType eMessageType = ((rpcId != 0) ? EMessageType.Request : EMessageType.Push);
					if (eMessageType == EMessageType.Push || element.Handle != null)
					{
						num++;
						num2 = element.SeqNo;
						val = messageId;
						DoSend(eMessageType, element.SeqNo, rpcId, messageId, element.EncodeMessage);
					}
				}
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("Count", num);
			buffer2[1] = ("lastSeqNo", num2);
			buffer2[2] = ("lastMsgId", val);
			instance2.Info((ELogModule)18, (ELogAuthor)31, "重连流程, 重发未被服务器确认的消息", buffer2);
		}
		ChangeStateFinishLogin();
	}

	public bool Register(ENotifyMessageId id, Action<IMessage?, CallbackStatus?> callback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (NotifyHandles.ContainsKey(id))
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)1, "网络消息重复注册", ("id", (object)id));
			return false;
		}
		NotifyHandles[id] = new MessageCallback(callback);
		return true;
	}

	public bool UnRegister(ENotifyMessageId id)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!NotifyHandles.Remove(id))
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)1, "Notify消息未注册", ("id", (object)id));
			return false;
		}
		return true;
	}

	public void Send(EPushMessageId pushMessageId, IMessage message)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (IsPassLoginCheck((EMessageId)pushMessageId))
		{
			EncodeAddToCacheAndSend(EMessageType.Push, (EMessageId)pushMessageId, message, null, null);
		}
	}

	public void Call(ERequestMessageId requestMessageId, IMessage message, Action<IMessage?, CallbackStatus?>? handle, int timeoutMs = 0)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (IsRequestLocked(requestMessageId))
		{
			handle?.Invoke(null, null);
			return;
		}
		if (!IsPassLoginCheck((EMessageId)requestMessageId))
		{
			handle?.Invoke(null, null);
			return;
		}
		int rpcId = GetRpcId();
		LinkedNode<SendMessageCache> linkedNode = EncodeAddToCacheAndSend(EMessageType.Request, (EMessageId)requestMessageId, message, rpcId, new MessageCallback(handle));
		SaveCallbackAndLockRequest(requestMessageId, linkedNode);
		if (timeoutMs > 0)
		{
			AddMessageTimeout(timeoutMs, linkedNode.Element);
		}
		if ((NetDefine.ProtoConfig[(EMessageId)requestMessageId] & 4) == 4)
		{
			AddRequestMaskHandle?.Invoke(rpcId);
		}
	}

	[AsyncStateMachine(typeof(_003CCallAsync_003Ed__105))]
	public UniTask<IMessage> CallAsync(ERequestMessageId requestMessageId, IMessage message, int timeoutMs = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCallAsync_003Ed__105 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IMessage>.Create();
		obj._003C_003E4__this = this;
		obj.requestMessageId = requestMessageId;
		obj.message = message;
		obj.timeoutMs = timeoutMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCallAsync_003Ed__105>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private LinkedNode<SendMessageCache> EncodeAddToCacheAndSend(EMessageType msgType, EMessageId msgId, IMessage message, int? rpcId, IMessageCallBack? handle)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected I4, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		int num = IncUpStreamSeqNo();
		using MessageSerializationBuffer messageSerializationBuffer = MessageSerializationBuffer.GetBuffer(msgId, message);
		if (messageSerializationBuffer.Length > 30720)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("message", msgId);
			buffer[1] = ("length", messageSerializationBuffer.Length);
			instance.Error((ELogModule)18, (ELogAuthor)31, "消息过大", buffer);
		}
		SendMessageCache messageCache = new SendMessageCache(rpcId, num, msgId, messageSerializationBuffer.MessageSpan, handle);
		LinkedNode<SendMessageCache> result = AddToMessageCache(messageCache);
		if (!CacheDueToReconnecting((int)msgId))
		{
			DoSend(msgType, num, rpcId, msgId, messageSerializationBuffer.MessageSpan);
		}
		return result;
	}

	private void AddMessageTimeout(int timeoutMs, SendMessageCache messageCache)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		ERequestMessageId requestMessageId = (ERequestMessageId)messageCache.MessageId;
		if (CanTimeOutMessages.Contains(requestMessageId))
		{
			TimerHandle timeoutHandle = TimerSystem.Instance.Delay((float id) =>
			{
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_0095: Unknown result type (might be due to invalid IL or missing references)
				//IL_0180: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_0131: Unknown result type (might be due to invalid IL or missing references)
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("message", requestMessageId);
				buffer[1] = ("timeout", timeoutMs);
				instance.Info((ELogModule)18, (ELogAuthor)31, "协议超时", buffer);
				IMessageCallBack handle = messageCache.Handle;
				messageCache.ClearHandle();
				messageCache.TimeoutHandle = null;
				if ((NetDefine.ProtoConfig[messageCache.MessageId] & 4) == 4)
				{
					RemoveRequestMaskHandle?.Invoke(messageCache.RpcId);
				}
				if ((NetDefine.ProtoConfig[messageCache.MessageId] & 8) == 8)
				{
					RequestLock.Remove(requestMessageId);
				}
				RequestMessageMap.Remove(messageCache.RpcId);
				if (handle != null)
				{
					try
					{
						if (IsNetStatEnable)
						{
							MessageIdStatMap.GetValueOrDefault((EMessageId)requestMessageId, null);
						}
						handle.Invoke(null, null);
					}
					catch (Exception ex)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("requestId", requestMessageId);
						buffer2[1] = ("error", ex.Message);
						instance2.ErrorWithStack((ELogModule)18, (ELogAuthor)31, "callback执行异常", ex, buffer2);
					}
					finally
					{
					}
				}
			}, timeoutMs);
			messageCache.TimeoutHandle = timeoutHandle;
		}
		else
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)31, "该协议未配置可超时", ("message", (object)requestMessageId));
		}
	}

	private void FillMessageNameAndStatMap(EMessageId[] messageIds, string namePrefix, bool createStat)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (!IsNetLogEnabled && !IsNetStatEnable)
		{
			return;
		}
		foreach (EMessageId val in messageIds)
		{
			string text = $"{namePrefix}.({val})";
			if (IsNetLogEnabled)
			{
				MessageIdNameMap[val] = text;
			}
			if (createStat && IsNetStatEnable)
			{
				Stat value = Stat.CreateNoFlameGraph(text);
				MessageIdStatMap[val] = value;
			}
		}
	}

	private bool IsRequestLocked(ERequestMessageId requestMessageId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (RequestLock.Contains(requestMessageId))
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)31, "Request重复发送。", ("message", (object)requestMessageId));
			return true;
		}
		return false;
	}

	private void SetKcpConnectStatus(EKcpConnectStatus connectStatus)
	{
		if (KcpConnectStatus != connectStatus)
		{
			KcpConnectStatus = connectStatus;
			if (connectStatus == EKcpConnectStatus.NoConnect && KcpClient != null)
			{
				KcpClient.Disconnect();
			}
		}
	}

	private bool CanKcpConnect()
	{
		return KcpConnectStatus == EKcpConnectStatus.NoConnect;
	}

	private void DoConnect()
	{
		ConnectTimeoutTimer = TimerSystem.Instance.Delay((float id) =>
		{
			SetConnectResult(EConnectResult.Timeout);
		}, ConnectTimeoutMsPerTry);
		SetKcpConnectStatus(EKcpConnectStatus.Connecting);
		if (KcpClient != null)
		{
			KcpClient.Connect(ConnectServerIp, ConnectServerPort, NetInfo.Instance.DisableCrc);
		}
	}

	private bool IsReconnectControlMessage(ERequestMessageId messageId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)messageId != 111)
		{
			return (int)messageId == 107;
		}
		return true;
	}

	private bool CacheDueToReconnecting(int messageId)
	{
		if (IsReconnecting)
		{
			return !IsReconnectControlMessage((ERequestMessageId)messageId);
		}
		return false;
	}

	private bool IsPassLoginCheck(EMessageId messageId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (LoginState == EServerLoginState.Logout)
		{
			return false;
		}
		if (IsReconnecting)
		{
			if ((int)messageId == 107 && !IsProtoKeyReady())
			{
				Log.Instance.Error((ELogModule)18, (ELogAuthor)31, "上行协议时机不对，未发送", ("messageId", (object)messageId));
				return false;
			}
			return true;
		}
		if (!IsMsgUseBuiltinEncrypt(messageId) && !IsProtoKeyReady())
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)22, "上行协议时机不对，未发送", ("messageId", (object)messageId));
			return false;
		}
		if (LoginState != EServerLoginState.FinishedLogin && (NetDefine.ProtoConfig[messageId] & 3) != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("state", LoginState);
			buffer[1] = ("messageId", messageId);
			instance.Error((ELogModule)18, (ELogAuthor)8, "尚未完成登录流程, 登录流程以外的协议会被丢弃", buffer);
			return false;
		}
		return true;
	}

	private int GetRpcId()
	{
		if (RpcId < short.MaxValue)
		{
			return ++RpcId;
		}
		RpcId = 1;
		return RpcId;
	}

	private int IncUpStreamSeqNo()
	{
		if (UpStreamSeqNo < int.MaxValue)
		{
			return ++UpStreamSeqNo;
		}
		UpStreamSeqNo = 1;
		return UpStreamSeqNo;
	}

	private bool SetDownStreamSeqNo(int downStreamSeqNo)
	{
		if (downStreamSeqNo == 0)
		{
			return true;
		}
		int downStreamSeqNo2 = DownStreamSeqNo;
		DownStreamSeqNo = downStreamSeqNo;
		int num = downStreamSeqNo2 + 1;
		if (downStreamSeqNo2 == int.MaxValue)
		{
			num = 1;
		}
		if (downStreamSeqNo != num)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("old", downStreamSeqNo2);
			buffer[1] = ("new", num);
			instance.Warn((ELogModule)18, (ELogAuthor)31, "下行包序号不对", buffer);
			return false;
		}
		return true;
	}

	private LinkedNode<SendMessageCache> AddToMessageCache(SendMessageCache messageCache)
	{
		_ = IsNetLogEnabled;
		messageCache.InList = true;
		return MessageCacheList.AddTail(messageCache);
	}

	private void SaveCallbackAndLockRequest(ERequestMessageId requestMessageId, LinkedNode<SendMessageCache> node)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		RequestMessageMap[node.Element.RpcId] = node;
		if ((NetDefine.ProtoConfig[(EMessageId)requestMessageId] & 8) == 8)
		{
			RequestLock.Add(requestMessageId);
		}
	}

	private void DeleteServerReceivedRequest(LinkedNode<SendMessageCache> nodeRequestMsg)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		SendMessageCache element = nodeRequestMsg.Element;
		EMessageId messageId = element.MessageId;
		RequestMessageMap.Remove(element.RpcId);
		if ((NetDefine.ProtoConfig[messageId] & 8) == 8)
		{
			RequestLock.Remove((ERequestMessageId)messageId);
		}
		if ((int)messageId == 105)
		{
			ChangeStateFinishLogin();
		}
		if (!IsReconnectControlMessage((ERequestMessageId)messageId))
		{
			SendMessageCache.DisposeAndRemoveBefore(MessageCacheList, nodeRequestMsg, includeThis: true);
			_ = IsNetLogEnabled;
		}
	}

	private bool IsMsgUseBuiltinEncrypt(EMessageId msgId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		if ((int)msgId == 111)
		{
			return true;
		}
		return false;
	}

	private void OnKcpConnectSuccess()
	{
		Log.Instance.Info((ELogModule)18, (ELogAuthor)64, "[CSharp] OnKcpConnectSuccess", default(ReadOnlySpan<(string, object)>));
		UKuroKcpClient? kcpClient = Instance.KcpClient;
		if (kcpClient != null)
		{
			kcpClient.SetKcpStream(true);
		}
		Instance.SetConnectResult(EConnectResult.Success);
	}

	private void SetConnectResult(EConnectResult result)
	{
		Log.Instance.Info((ELogModule)18, (ELogAuthor)31, "Kcp连接结果:", ("result", (object)result));
		if (ConnectTimeoutTimer != null && TimerSystem.Instance.Has(ConnectTimeoutTimer))
		{
			TimerSystem.Instance.Remove(ConnectTimeoutTimer);
			ConnectTimeoutTimer = null;
		}
		if ((result != EConnectResult.Timeout || !Instance.HandleConnectTimeout(ignoreTcp: false)) && ((result != EConnectResult.TCPConnectFailed && result != EConnectResult.TCPConnectTimeOut) || !Instance.HandleConnectTimeout(ignoreTcp: true)))
		{
			if (ConnectCallback != null)
			{
				ConnectCallback(result);
				ConnectCallback = null;
			}
			SetKcpConnectStatus((result == EConnectResult.Success) ? EKcpConnectStatus.Connected : EKcpConnectStatus.NoConnect);
		}
	}

	private void OnError(int code1, int code2, int code3, int code4, int code5)
	{
		switch ((EKcpErrorCodeLevel1)code1)
		{
		case EKcpErrorCodeLevel1.SocketReceiveError:
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("errorCode", code2);
			buffer2[1] = ("Size", code3);
			buffer2[2] = ("Read", code4);
			instance2.Info((ELogModule)18, (ELogAuthor)31, "SocketError", buffer2);
			if (code2 != 0)
			{
				Instance.NetErrorHandle?.Invoke(code2);
			}
			break;
		}
		case EKcpErrorCodeLevel1.DecryptError:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Result", code2);
			buffer[1] = ("Type", code3);
			buffer[2] = ("RpcId", code4);
			buffer[3] = ("MessageId", code5);
			instance.Info((ELogModule)18, (ELogAuthor)31, "DecryptError", buffer);
			break;
		}
		case EKcpErrorCodeLevel1.KcpRecvError:
			HandleKcpRecvError(code2);
			break;
		case EKcpErrorCodeLevel1.PayloadError:
			break;
		}
	}

	private void HandleKcpRecvError(int code)
	{
		Log.Instance.Info((ELogModule)18, (ELogAuthor)64, "KcpRecvError", ("ErrorCode", (object)code));
		if (code == -4)
		{
			NetInfo.Instance.DisableCrc = true;
			UKuroVariableFunctionLibrary.SetBoolValue("DisableCrc", true);
		}
	}

	private void OnReceiveResponse(int seqNo, short rpcId, ushort messageId, FArrayBuffer messageBuffer)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		ProcessReceiveMessage(EMessageType.Response, seqNo, messageId, messageBuffer, rpcId);
	}

	private void OnReceiveException(int seqNo, short rpcId, uint errorCode, FArrayBuffer stringBuffer)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		ProcessReceiveMessage(EMessageType.Exception, seqNo, (int)errorCode, stringBuffer, rpcId);
	}

	private void OnReceiveTcpException(uint errorCode)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("TcpHosts", NetHostInfoExtensions.FormatNetHostInfo(NetInfo.Instance.TcpHosts));
		buffer[1] = ("ErrorCode", errorCode);
		instance.Error((ELogModule)18, (ELogAuthor)64, "TCP连接建立失败:", buffer);
		SetConnectResult(EConnectResult.TCPConnectFailed);
	}

	private void OnReceivePush(int seqNo, ushort messageId, FArrayBuffer messageBuffer)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		ProcessReceiveMessage(EMessageType.Push, seqNo, messageId, messageBuffer);
	}

	private bool ProcessReceiveMessage(EMessageType messageType, int serverSeqNo, int messageIdOrErrorCode, FArrayBuffer messageBuffer, int? rpcId = null, bool recvFromTs = false)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Expected I4, but got Unknown
		Span<byte> span = ArrayBufferExtension.ToSpan(messageBuffer);
		SetDownStreamSeqNo(serverSeqNo);
		LinkedNode<SendMessageCache> nodeRequestMsg = null;
		IMessage val = null;
		IMessageCallBack messageCallBack = null;
		EMessageId val2 = (EMessageId)messageIdOrErrorCode;
		Nullable requestId = null;
		if ((int)val2 == 3729)
		{
			ProcessKcpConvResponseMessage(val2, span);
			return true;
		}
		bool flag = false;
		long num = (LastReceiveTimeMsInternal = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
		if (rpcId.HasValue)
		{
			RequestMessageMap.TryGetValue(rpcId.Value, out nodeRequestMsg);
			if (nodeRequestMsg != null)
			{
				DeleteServerReceivedRequest(nodeRequestMsg);
				SendMessageCache element = nodeRequestMsg.Element;
				long num2 = num - element.SendTimeMs;
				requestId = (ERequestMessageId)element.MessageId;
				NetInfo.Instance.SetRttMs((int)num2);
				if (num2 > 300)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray6<(string, object)> buffer = default;
					buffer[0] = ("requestId", requestId);
					buffer[1] = ("rpcId", rpcId);
					buffer[2] = ("seqNo", element.SeqNo);
					buffer[3] = ("serverSeqNo", serverSeqNo);
					buffer[4] = ("rtt", num2);
					buffer[5] = ("deltaTime", Time.Instance.DeltaTime);
					instance.Warn((ELogModule)18, (ELogAuthor)31, "RTT过高", buffer);
				}
				messageCallBack = element.Handle;
				if (element.TimeoutHandle != null)
				{
					TimerSystem.Instance.Remove(element.TimeoutHandle);
				}
			}
			else if (!recvFromTs)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("rpcId", rpcId);
				buffer2[1] = ("messageId", messageIdOrErrorCode);
				instance2.Error((ELogModule)18, (ELogAuthor)1, "网络 rpc 响应不存在", buffer2);
			}
		}
		else
		{
			NotifyHandles.TryGetValue((ENotifyMessageId)val2, out IMessageCallBack value);
			messageCallBack = value;
			if (messageCallBack == null && IsNetLogEnabled && !recvFromTs)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("Id", val2);
				buffer3[1] = ("Name", MessageIdNameMap.GetValueOrDefault(val2, ""));
				instance3.Warn((ELogModule)18, (ELogAuthor)1, "网络 notify 响应不存在", buffer3);
			}
			flag = true;
		}
		if (messageType == EMessageType.Exception)
		{
			string errMessage = "[异常信息:" + Encoding.UTF8.GetString(span) + "]";
			IMessageCallBack originalHandle = messageCallBack;
			messageCallBack = new MessageCallback((IMessage? resp, CallbackStatus? status) =>
			{
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_006a: Expected I4, but got Unknown
				ExceptionHandle?.Invoke(rpcId ?? 0, messageIdOrErrorCode, (int)requestId.Value, (nodeRequestMsg != null) ? ParseToMessage((EMessageId)requestId.Value, nodeRequestMsg.Element.EncodeMessage) : null, errMessage);
				originalHandle?.Invoke(null, null);
			});
		}
		else
		{
			val = ParseToMessage(val2, span);
			if (val == null)
			{
				Log.Instance.Error((ELogModule)18, (ELogAuthor)1, "协议解析异常", ("messageId", (object)val2));
			}
		}
		if (val != null && IsNetLogEnabled)
		{
			LogNet((int)val2, serverSeqNo, rpcId, val);
		}
		CallbackQueueItem callbackQueueItem = new CallbackQueueItem(val2, flag, num, requestId, rpcId, messageCallBack, val);
		if (UseBudget)
		{
			CallbackList.AddTail(callbackQueueItem);
			NonePausedCallbackCount += ((!flag) ? 1 : 0);
		}
		else
		{
			while (!callbackQueueItem.DoCallback())
			{
			}
		}
		return true;
	}

	private unsafe bool DoSend(EMessageType msgType, int seqNo, int? rpcId, EMessageId msgId, Span<byte> encodedMsg, IMessage? originalMessage = null)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected I4, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (IsNetLogEnabled)
		{
			IMessage message = originalMessage ?? ParseToMessage(msgId, encodedMsg);
			LogNet((int)msgId, seqNo, rpcId, message);
		}
		fixed (byte* data = encodedMsg)
		{
			FArrayBuffer val = new FArrayBuffer
			{
				Data = data,
				Length = (ulong)encodedMsg.Length
			};
			return KcpClient.SendM((sbyte)msgType, seqNo, (short)(rpcId ?? 0), (short)msgId, ref val, (NetDefine.ProtoConfig[msgId] & 0x20) == 0);
		}
	}

	private void CleanMessageCaches()
	{
		RequestLock.Clear();
		RequestMessageMap.Clear();
		SendMessageCache.DisposeAllAndClear(MessageCacheList);
	}

	private void LogNet(int id, int seqNo, int? rpcId, object? message)
	{
		if ((IsHeartLogEnabled || (id != 1650 && id != 1651 && id != 25350)) && id != 18855 && id != 17980 && id != 18826 && id != 21168 && id != 23069 && id != 23936 && id != 28799 && id != 28031 && id != 18938 && (IsSyncLogEnabled || (id != 29999 && id != 23977 && id != 19018 && id != 24670 && id != 18681 && id != 20922 && id != 26497 && id != 29973 && id != 24289)))
		{
			_ = IsNetLogEnabled;
		}
	}

	public IMessage? ParseToMessage(EMessageId messageId, Span<byte> encodedMsg)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected I4, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IMessage val = NetDefine.CreateMessageById((int)messageId);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)64, "未注册的消息类型->请重新导出网络消息", ("messageId:", (object)messageId));
			return null;
		}
		try
		{
			MessageExtensions.MergeFrom(val, (ReadOnlySpan<byte>)encodedMsg);
			return val;
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("messageId:", messageId);
			buffer[1] = ("ex:", ex.ToString());
			instance.Error((ELogModule)18, (ELogAuthor)64, "Net.ParseToMessage->解析消息异常", buffer);
			return null;
		}
	}

	private bool HandleConnectTimeout(bool ignoreTcp)
	{
		if (!ignoreTcp)
		{
			int num = 10000;
			int num2 = 0;
			bool flag = NetInfo.Instance.TcpRatio >= num;
			if (NetInfo.Instance.TcpRatio < num && NetInfo.Instance.TcpRatio > 0)
			{
				num2 = SharedRandom.Next(0, num);
				flag = num2 < NetInfo.Instance.TcpRatio && NetInfo.Instance.TcpRetry < NetInfo.Instance.TcpMaxRetry;
			}
			bool flag2 = NetInfo.Instance.TcpRetry >= NetInfo.Instance.TcpMaxRetry;
			if (flag && !flag2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("TcpRatio", NetInfo.Instance.TcpRatio);
				buffer[1] = ("RandomValue", num2);
				buffer[2] = ("RetryCount", ConnectRetryCount);
				buffer[3] = ("TcpRetry", NetInfo.Instance.TcpRetry);
				instance.Info((ELogModule)18, (ELogAuthor)64, "kcp会话id使用Tcp获取:", buffer);
				StartTcpConnect();
				return true;
			}
		}
		if (ConnectRetryCount >= ConnectMaxRetryCount)
		{
			return false;
		}
		ConnectRetryCount++;
		SetKcpConnectStatus(EKcpConnectStatus.NoConnect);
		DoConnect();
		return true;
	}

	private void StartTcpConnect()
	{
		if (KcpClient == null)
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)64, "KCP未初始化,无法启动TCP连接", default(ReadOnlySpan<(string, object)>));
		}
		else if (KcpConnectStatus == EKcpConnectStatus.Connected)
		{
			Log.Instance.Warn((ELogModule)18, (ELogAuthor)64, "KCP已连接,无需建立TCP连接", default(ReadOnlySpan<(string, object)>));
		}
		else if (NetInfo.Instance.TcpHosts == null || NetInfo.Instance.TcpHosts.Count == 0)
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)64, "TCP服务器列表为空, 无法建立TCP连接", default(ReadOnlySpan<(string, object)>));
		}
		else if (KcpClient != null)
		{
			KcpClient.CloseTcpConnect();
			string host = NetInfo.Instance.TcpHosts[0].host;
			int port = NetInfo.Instance.TcpHosts[0].port;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("addr", host);
			buffer[1] = ("port", port);
			buffer[2] = ("TcpHosts", NetHostInfoExtensions.FormatNetHostInfo(NetInfo.Instance.TcpHosts));
			buffer[3] = ("LoginTraceId", NetInfo.Instance.LoginTraceId);
			instance.Info((ELogModule)18, (ELogAuthor)64, "开始建立TCP连接:", buffer);
			KcpClient.OnTcpConnected.Add((Action)OnTcpConnected);
			KcpClient.OnTcpConnectFailed.Add((Action)OnTcpConnectFailed);
			KcpClient.StartTcpConnect(host, port);
			ConnectTimeoutTimer = TimerSystem.Instance.Delay((float id) =>
			{
				SetConnectResult(EConnectResult.TCPConnectTimeOut);
			}, ConnectTimeoutMsPerTry);
			NetInfo.Instance.TcpRetry++;
		}
	}

	private unsafe void OnTcpConnected()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("TcpHosts", NetHostInfoExtensions.FormatNetHostInfo(NetInfo.Instance.TcpHosts));
		buffer[1] = ("LoginTraceId", NetInfo.Instance.LoginTraceId);
		instance.Info((ELogModule)18, (ELogAuthor)64, "TCP连接建立成功:", buffer);
		if (Instance.KcpClient == null)
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)64, "获取KCPConv失败,KCP实例不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		KcpConvRequest message = new KcpConvRequest
		{
			LoginTraceId = NetInfo.Instance.LoginTraceId,
			DeviceId = NetInfo.Instance.DeviceId,
			UdpPort = ConnectServerPort,
			Token = NetInfo.Instance.Token
		};
		using MessageSerializationBuffer messageSerializationBuffer = MessageSerializationBuffer.GetBuffer((EMessageId)3728, (IMessage)(object)message);
		fixed (byte* data = messageSerializationBuffer.MessageSpan)
		{
			FArrayBuffer val = new FArrayBuffer
			{
				Data = data,
				Length = (ulong)messageSerializationBuffer.Length
			};
			Instance.KcpClient.SendTcpMessage((short)0, (short)3728, ref val);
		}
	}

	private void OnTcpConnectFailed()
	{
		Log.Instance.Info((ELogModule)18, (ELogAuthor)64, "TCP连接建立失败:", ("TcpHosts", (object)NetHostInfoExtensions.FormatNetHostInfo(NetInfo.Instance.TcpHosts)));
		Instance.SetConnectResult(EConnectResult.TCPConnectFailed);
	}

	private void ProcessKcpConvResponseMessage(EMessageId messageId, Span<byte> bufferSpan)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		IMessage? val = ParseToMessage(messageId, bufferSpan);
		KcpConvResponse val2 = (KcpConvResponse)(object)((val is KcpConvResponse) ? val : null);
		if (val2 == null || (int)val2.Code != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("TcpHosts", NetHostInfoExtensions.FormatNetHostInfo(NetInfo.Instance.TcpHosts));
			buffer[1] = ("Code", (val2 != null) ? new Nullable(val2.Code) : ((Nullable)null));
			instance.Error((ELogModule)18, (ELogAuthor)64, "TCP连接建立失败:", buffer);
			SetConnectResult(EConnectResult.TCPConnectFailed);
		}
		else
		{
			uint conv = val2.Conv;
			KcpClient.CloseTcpConnect();
			KcpClient.RemoteMtu = (uint)val2.KcpMtu;
			KcpClient.HandleKcpConnect((uint)val2.CrcCheck, conv);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Net? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static Net()
	{
		SharedRandom = new Random();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
