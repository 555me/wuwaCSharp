using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroNetwork.KuroUdp")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroUdp : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroNetwork.KuroUdp";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroUdp()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroUdp(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void SendUdpMessage(string Ip, int Port, string Message, int MaxRecvSize, FUdpDelegate? Callback)
	{
		FString Ip2 = FString.AllocTemp(Ip);
		FString Message2 = FString.AllocTemp(Message);
		__SendUdpMessage_Internal(in Ip2, Port, in Message2, MaxRecvSize, Callback?.NativePtr ?? 0);
		FString.NativeDestruct(&Ip2);
		FString.NativeDestruct(&Message2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SendUdpMessage_Internal(in FString Ip, int Port, in FString Message, int MaxRecvSize, nint Callback);

	static UKuroUdp()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroNetwork.KuroUdp");
	}

	protected UKuroUdp(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
