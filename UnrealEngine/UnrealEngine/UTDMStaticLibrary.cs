using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroTDM.TDMStaticLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UTDMStaticLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroTDM.TDMStaticLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTDMStaticLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTDMStaticLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void SetRouterAddress(bool isTest, string address)
	{
		FString address2 = FString.AllocTemp(address);
		__SetRouterAddress_Internal(isTest, in address2);
		FString.NativeDestruct(&address2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RegisterLifeCycle();

	public unsafe static bool Initialize(string appId, string appChannel, string appKey)
	{
		FString appId2 = FString.AllocTemp(appId);
		FString appChannel2 = FString.AllocTemp(appChannel);
		FString appKey2 = FString.AllocTemp(appKey);
		bool result = __Initialize_Internal(in appId2, in appChannel2, in appKey2);
		FString.NativeDestruct(&appId2);
		FString.NativeDestruct(&appChannel2);
		FString.NativeDestruct(&appKey2);
		return result;
	}

	public unsafe static string GetDeviceInfo()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDeviceInfo_Internal());
	}

	public unsafe static int EnableDeviceInfoCollect(string model, bool state)
	{
		FString model2 = FString.AllocTemp(model);
		int result = __EnableDeviceInfoCollect_Internal(in model2, state);
		FString.NativeDestruct(&model2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnableDeviceInfo(bool enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRouterAddress_Internal(bool isTest, in FString address);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Initialize_Internal(in FString appId, in FString appChannel, in FString appKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDeviceInfo_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __EnableDeviceInfoCollect_Internal(in FString model, bool state);

	static UTDMStaticLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroTDM.TDMStaticLibrary");
	}

	protected UTDMStaticLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
