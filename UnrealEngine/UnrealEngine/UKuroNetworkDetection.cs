using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroNetwork.KuroNetworkDetection")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroNetworkDetection : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroNetwork.KuroNetworkDetection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroNetworkDetection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroNetworkDetection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void TestUdpReachable(string IpAddress, in TArray<int>? Ports, FTestUdpResultDelegate? ResultDelegate)
	{
		FString IpAddress2 = FString.AllocTemp(IpAddress);
		__TestUdpReachable_Internal(in IpAddress2, (Ports ?? new TArray<int>()).NativePtr, ResultDelegate?.NativePtr ?? 0);
		FString.NativeDestruct(&IpAddress2);
	}

	public unsafe static void SetCDNConfig(string CDNConfig)
	{
		FString CDNConfig2 = FString.AllocTemp(CDNConfig);
		__SetCDNConfig_Internal(in CDNConfig2);
		FString.NativeDestruct(&CDNConfig2);
	}

	public unsafe static void ResolveDomainName(string DomainName, FResolveDomainDelegate? Callback)
	{
		FString DomainName2 = FString.AllocTemp(DomainName);
		__ResolveDomainName_Internal(in DomainName2, Callback?.NativePtr ?? 0);
		FString.NativeDestruct(&DomainName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ResolveDomainFinish();

	public unsafe static string GetDetectionConfig(string ServerName)
	{
		FString ServerName2 = FString.AllocTemp(ServerName);
		string result = FString.ToStringAndDeleteNativePtr(__GetDetectionConfig_Internal(in ServerName2));
		FString.NativeDestruct(&ServerName2);
		return result;
	}

	public unsafe static string GetCurrentProxyAddress()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurrentProxyAddress_Internal());
	}

	public unsafe static void GatewayUdpReachable(string IpAddress, in TArray<int>? Ports, string Payload, FTestUdpResultDelegate? ResultDelegate)
	{
		FString IpAddress2 = FString.AllocTemp(IpAddress);
		FString Payload2 = FString.AllocTemp(Payload);
		__GatewayUdpReachable_Internal(in IpAddress2, (Ports ?? new TArray<int>()).NativePtr, in Payload2, ResultDelegate?.NativePtr ?? 0);
		FString.NativeDestruct(&IpAddress2);
		FString.NativeDestruct(&Payload2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DetectionFinish(bool bSuccess);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void AbortGatewayUdpReachable();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TestUdpReachable_Internal(in FString IpAddress, nint Ports, nint ResultDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCDNConfig_Internal(in FString CDNConfig);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResolveDomainName_Internal(in FString DomainName, nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDetectionConfig_Internal(in FString ServerName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurrentProxyAddress_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GatewayUdpReachable_Internal(in FString IpAddress, nint Ports, in FString Payload, nint ResultDelegate);

	static UKuroNetworkDetection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroNetwork.KuroNetworkDetection");
	}

	protected UKuroNetworkDetection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
