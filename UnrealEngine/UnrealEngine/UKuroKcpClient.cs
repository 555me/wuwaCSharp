#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroNetwork.KuroKcpClient")]
[UnrealStructLayout(984, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 984)]
public class UKuroKcpClient : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroNetwork.KuroKcpClient";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnConnectSuccess;

	private FOnKcpConnectSuccessDelegate? _OnConnectSuccess;

	internal static int __PropertyOffset_OnRecResp;

	private FOnReceivedResponseDelegate? _OnRecResp;

	internal static int __PropertyOffset_OnRecException;

	private FOnReceivedExceptionDelegate? _OnRecException;

	internal static int __PropertyOffset_OnRecPush;

	private FOnReceivedPushDelegate? _OnRecPush;

	internal static int __PropertyOffset_OnRecTcpException;

	private FOnReceivedTcpExceptionDelegate? _OnRecTcpException;

	internal static int __PropertyOffset_OnError;

	private FOnError? _OnError;

	internal static int __PropertyOffset_RemoteMtu;

	internal static int __PropertyOffset_UseNewResolveIp;

	internal static int __PropertyOffset_IsMultiThreaded;

	internal static int __PropertyOffset_IsTickDrivenOutside;

	internal static int __PropertyOffset_OpenSendVerify;

	internal static int __PropertyOffset_OnTcpConnected;

	private FOnKcpConnectTcpSuccessDelegate? _OnTcpConnected;

	internal static int __PropertyOffset_OnTcpConnectFailed;

	private FOnKcpConnectTcpFailedDelegate? _OnTcpConnectFailed;

	public FOnKcpConnectSuccessDelegate OnConnectSuccess
	{
		get
		{
			FastCheckIsValid();
			return _OnConnectSuccess ?? (_OnConnectSuccess = new FOnKcpConnectSuccessDelegate(NativePtr + __PropertyOffset_OnConnectSuccess, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnConnectSuccess, value?.NativePtr ?? 0);
		}
	}

	public FOnReceivedResponseDelegate OnRecResp
	{
		get
		{
			FastCheckIsValid();
			return _OnRecResp ?? (_OnRecResp = new FOnReceivedResponseDelegate(NativePtr + __PropertyOffset_OnRecResp, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnRecResp, value?.NativePtr ?? 0);
		}
	}

	public FOnReceivedExceptionDelegate OnRecException
	{
		get
		{
			FastCheckIsValid();
			return _OnRecException ?? (_OnRecException = new FOnReceivedExceptionDelegate(NativePtr + __PropertyOffset_OnRecException, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnRecException, value?.NativePtr ?? 0);
		}
	}

	public FOnReceivedPushDelegate OnRecPush
	{
		get
		{
			FastCheckIsValid();
			return _OnRecPush ?? (_OnRecPush = new FOnReceivedPushDelegate(NativePtr + __PropertyOffset_OnRecPush, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnRecPush, value?.NativePtr ?? 0);
		}
	}

	public FOnReceivedTcpExceptionDelegate OnRecTcpException
	{
		get
		{
			FastCheckIsValid();
			return _OnRecTcpException ?? (_OnRecTcpException = new FOnReceivedTcpExceptionDelegate(NativePtr + __PropertyOffset_OnRecTcpException, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnRecTcpException, value?.NativePtr ?? 0);
		}
	}

	public FOnError OnError
	{
		get
		{
			FastCheckIsValid();
			return _OnError ?? (_OnError = new FOnError(NativePtr + __PropertyOffset_OnError, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnError, value?.NativePtr ?? 0);
		}
	}

	public unsafe uint RemoteMtu
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_RemoteMtu);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_RemoteMtu) = value;
		}
	}

	public unsafe bool UseNewResolveIp
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseNewResolveIp);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseNewResolveIp) = value;
		}
	}

	public unsafe bool IsMultiThreaded
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsMultiThreaded);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsMultiThreaded) = value;
		}
	}

	public unsafe bool IsTickDrivenOutside
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsTickDrivenOutside);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsTickDrivenOutside) = value;
		}
	}

	public unsafe bool OpenSendVerify
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_OpenSendVerify);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_OpenSendVerify) = value;
		}
	}

	public FOnKcpConnectTcpSuccessDelegate OnTcpConnected
	{
		get
		{
			FastCheckIsValid();
			return _OnTcpConnected ?? (_OnTcpConnected = new FOnKcpConnectTcpSuccessDelegate(NativePtr + __PropertyOffset_OnTcpConnected, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTcpConnected, value?.NativePtr ?? 0);
		}
	}

	public FOnKcpConnectTcpFailedDelegate OnTcpConnectFailed
	{
		get
		{
			FastCheckIsValid();
			return _OnTcpConnectFailed ?? (_OnTcpConnectFailed = new FOnKcpConnectTcpFailedDelegate(NativePtr + __PropertyOffset_OnTcpConnectFailed, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTcpConnectFailed, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroKcpClient()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroKcpClient(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void TickOutside(float DeltaSeconds)
	{
		__TickOutside_Internal(NativePtr, DeltaSeconds);
	}

	public unsafe void StartTcpConnect(string Addr, int Port)
	{
		FString Addr2 = FString.AllocTemp(Addr);
		__StartTcpConnect_Internal(NativePtr, in Addr2, Port);
		FString.NativeDestruct(&Addr2);
	}

	public void SetKcpWndSize(int SndWnd, int RcvWnd)
	{
		__SetKcpWndSize_Internal(NativePtr, SndWnd, RcvWnd);
	}

	public void SetKcpStream(bool bStream)
	{
		__SetKcpStream_Internal(NativePtr, bStream);
	}

	public void SetKcpSegmentSize(int SegmentSize)
	{
		__SetKcpSegmentSize_Internal(NativePtr, SegmentSize);
	}

	public void SetKcpNoDelay(int NoDelay, int Interval, int Resend, int Nc)
	{
		__SetKcpNoDelay_Internal(NativePtr, NoDelay, Interval, Resend, Nc);
	}

	public void SetKcpMtu(int Mtu)
	{
		__SetKcpMtu_Internal(NativePtr, Mtu);
	}

	public bool SetK(byte Type, in FArrayBuffer KeyBuffer)
	{
		return __SetK_Internal(NativePtr, Type, in KeyBuffer);
	}

	public void SetEnType(byte Type, short MsgId)
	{
		__SetEnType_Internal(NativePtr, Type, MsgId);
	}

	public void SendTcpMessage(short RpcId, short MsgId, in FArrayBuffer ArrayBuffer)
	{
		__SendTcpMessage_Internal(NativePtr, RpcId, MsgId, in ArrayBuffer);
	}

	public bool SendM(sbyte MsgType, int SeqNo, short RpcId, short MsgId, in FArrayBuffer ArrayBuffer, bool UseKcp)
	{
		return __SendM_Internal(NativePtr, MsgType, SeqNo, RpcId, MsgId, in ArrayBuffer, UseKcp);
	}

	public bool IsTcpConnectStart()
	{
		return __IsTcpConnectStart_Internal(NativePtr);
	}

	public void HandleTcpConnectFailed()
	{
		__HandleTcpConnectFailed_Internal(NativePtr);
	}

	public void HandleTcpConnected()
	{
		__HandleTcpConnected_Internal(NativePtr);
	}

	public void HandleKcpConnect(uint NeedCrcCheck, uint Conv)
	{
		__HandleKcpConnect_Internal(NativePtr, NeedCrcCheck, Conv);
	}

	public unsafe string GetDebugString(in FArrayBuffer ArrayBuffer, string Separator, short MsgId, int SeqNo)
	{
		FString Separator2 = FString.AllocTemp(Separator);
		string result = FString.ToStringAndDeleteNativePtr(__GetDebugString_Internal(NativePtr, in ArrayBuffer, in Separator2, MsgId, SeqNo));
		FString.NativeDestruct(&Separator2);
		return result;
	}

	public unsafe bool DoConnect(string Addr, int Port, bool CrcCheckDisable, bool bAddTraceId)
	{
		FString Addr2 = FString.AllocTemp(Addr);
		bool result = __DoConnect_Internal(NativePtr, in Addr2, Port, CrcCheckDisable, bAddTraceId);
		FString.NativeDestruct(&Addr2);
		return result;
	}

	public void Disconnect()
	{
		__Disconnect_Internal(NativePtr);
	}

	public unsafe bool Connect(string Addr, int Port, bool CrcCheckDisable)
	{
		FString Addr2 = FString.AllocTemp(Addr);
		bool result = __Connect_Internal(NativePtr, in Addr2, Port, CrcCheckDisable);
		FString.NativeDestruct(&Addr2);
		return result;
	}

	public void CloseTcpConnect()
	{
		__CloseTcpConnect_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TickOutside_Internal(nint @this, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartTcpConnect_Internal(nint @this, in FString Addr, int Port);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKcpWndSize_Internal(nint @this, int SndWnd, int RcvWnd);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKcpStream_Internal(nint @this, bool bStream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKcpSegmentSize_Internal(nint @this, int SegmentSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKcpNoDelay_Internal(nint @this, int NoDelay, int Interval, int Resend, int Nc);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKcpMtu_Internal(nint @this, int Mtu);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetK_Internal(nint @this, byte Type, in FArrayBuffer KeyBuffer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnType_Internal(nint @this, byte Type, short MsgId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SendTcpMessage_Internal(nint @this, short RpcId, short MsgId, in FArrayBuffer ArrayBuffer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SendM_Internal(nint @this, sbyte MsgType, int SeqNo, short RpcId, short MsgId, in FArrayBuffer ArrayBuffer, bool UseKcp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsTcpConnectStart_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleTcpConnectFailed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleTcpConnected_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleKcpConnect_Internal(nint @this, uint NeedCrcCheck, uint Conv);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDebugString_Internal(nint @this, in FArrayBuffer ArrayBuffer, in FString Separator, short MsgId, int SeqNo);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DoConnect_Internal(nint @this, in FString Addr, int Port, bool CrcCheckDisable, bool bAddTraceId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Disconnect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Connect_Internal(nint @this, in FString Addr, int Port, bool CrcCheckDisable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CloseTcpConnect_Internal(nint @this);

	static UKuroKcpClient()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroNetwork.KuroKcpClient");
	}

	protected UKuroKcpClient(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
