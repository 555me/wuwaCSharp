#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroNetwork.KuroTcpClient")]
[UnrealStructLayout(624, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 624)]
public class UKuroTcpClient : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroNetwork.KuroTcpClient";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_IsTickDrivenOutside;

	internal static int __PropertyOffset_UseNewResolveIp;

	internal static int __PropertyOffset_OnConnected;

	private FOnTcpConnectSuccessDelegate? _OnConnected;

	internal static int __PropertyOffset_OnConnectFailed;

	private FOnTcpConnectFailureDelegate? _OnConnectFailed;

	internal static int __PropertyOffset_OnRecResp;

	private FOnTcpReceivedResponseDelegate? _OnRecResp;

	internal static int __PropertyOffset_OnRecException;

	private FOnTcpReceivedExceptionDelegate? _OnRecException;

	internal static int __PropertyOffset_OnRecPush;

	private FOnTcpReceivedPushDelegate? _OnRecPush;

	internal static int __PropertyOffset_OnRecTcpException;

	private FOnTcpExceptionDelegate? _OnRecTcpException;

	internal static int __PropertyOffset_RecvData;

	private TArray<byte>? _RecvData;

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

	public FOnTcpConnectSuccessDelegate OnConnected
	{
		get
		{
			FastCheckIsValid();
			return _OnConnected ?? (_OnConnected = new FOnTcpConnectSuccessDelegate(NativePtr + __PropertyOffset_OnConnected, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnConnected, value?.NativePtr ?? 0);
		}
	}

	public FOnTcpConnectFailureDelegate OnConnectFailed
	{
		get
		{
			FastCheckIsValid();
			return _OnConnectFailed ?? (_OnConnectFailed = new FOnTcpConnectFailureDelegate(NativePtr + __PropertyOffset_OnConnectFailed, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnConnectFailed, value?.NativePtr ?? 0);
		}
	}

	public FOnTcpReceivedResponseDelegate OnRecResp
	{
		get
		{
			FastCheckIsValid();
			return _OnRecResp ?? (_OnRecResp = new FOnTcpReceivedResponseDelegate(NativePtr + __PropertyOffset_OnRecResp, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnRecResp, value?.NativePtr ?? 0);
		}
	}

	public FOnTcpReceivedExceptionDelegate OnRecException
	{
		get
		{
			FastCheckIsValid();
			return _OnRecException ?? (_OnRecException = new FOnTcpReceivedExceptionDelegate(NativePtr + __PropertyOffset_OnRecException, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnRecException, value?.NativePtr ?? 0);
		}
	}

	public FOnTcpReceivedPushDelegate OnRecPush
	{
		get
		{
			FastCheckIsValid();
			return _OnRecPush ?? (_OnRecPush = new FOnTcpReceivedPushDelegate(NativePtr + __PropertyOffset_OnRecPush, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnRecPush, value?.NativePtr ?? 0);
		}
	}

	public FOnTcpExceptionDelegate OnRecTcpException
	{
		get
		{
			FastCheckIsValid();
			return _OnRecTcpException ?? (_OnRecTcpException = new FOnTcpExceptionDelegate(NativePtr + __PropertyOffset_OnRecTcpException, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnRecTcpException, value?.NativePtr ?? 0);
		}
	}

	public TArray<byte> RecvData
	{
		get
		{
			FastCheckIsValid();
			return _RecvData ?? (_RecvData = new TArray<byte>(NativePtr + __PropertyOffset_RecvData, this));
		}
		set
		{
			RecvData.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroTcpClient()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroTcpClient(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void TickOutside(float DeltaSeconds)
	{
		__TickOutside_Internal(NativePtr, DeltaSeconds);
	}

	public void ShutDownSocket()
	{
		__ShutDownSocket_Internal(NativePtr);
	}

	public bool SetK(byte Type, in FArrayBuffer KeyBuffer)
	{
		return __SetK_Internal(NativePtr, Type, in KeyBuffer);
	}

	public void SetEnType(byte Type, short MsgId)
	{
		__SetEnType_Internal(NativePtr, Type, MsgId);
	}

	public bool SendM(sbyte MsgType, int SeqNo, short RpcId, short MsgId, in FArrayBuffer ArrayBuffer)
	{
		return __SendM_Internal(NativePtr, MsgType, SeqNo, RpcId, MsgId, in ArrayBuffer);
	}

	public bool IsStartConnect()
	{
		return __IsStartConnect_Internal(NativePtr);
	}

	public bool IsConnected()
	{
		return __IsConnected_Internal(NativePtr);
	}

	public void Disconnect()
	{
		__Disconnect_Internal(NativePtr);
	}

	public unsafe void Connect(string Addr, int Port)
	{
		FString Addr2 = FString.AllocTemp(Addr);
		__Connect_Internal(NativePtr, in Addr2, Port);
		FString.NativeDestruct(&Addr2);
	}

	public void CloseSocket()
	{
		__CloseSocket_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TickOutside_Internal(nint @this, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShutDownSocket_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetK_Internal(nint @this, byte Type, in FArrayBuffer KeyBuffer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnType_Internal(nint @this, byte Type, short MsgId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SendM_Internal(nint @this, sbyte MsgType, int SeqNo, short RpcId, short MsgId, in FArrayBuffer ArrayBuffer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStartConnect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsConnected_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Disconnect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Connect_Internal(nint @this, in FString Addr, int Port);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CloseSocket_Internal(nint @this);

	static UKuroTcpClient()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroNetwork.KuroTcpClient");
	}

	protected UKuroTcpClient(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
