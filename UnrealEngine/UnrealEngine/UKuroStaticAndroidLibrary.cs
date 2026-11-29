using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroStaticAndroidLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroStaticAndroidLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroStaticAndroidLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroStaticAndroidLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroStaticAndroidLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void OpenAppWithUrl(string schema, string failSchema)
	{
		FString schema2 = FString.AllocTemp(schema);
		FString failSchema2 = FString.AllocTemp(failSchema);
		__OpenAppWithUrl_Internal(in schema2, in failSchema2);
		FString.NativeDestruct(&schema2);
		FString.NativeDestruct(&failSchema2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsScreenFolded();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsHarmonyOS();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsFoldableScreen();

	public unsafe static string GetHarmonyOSVersion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetHarmonyOSVersion_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetDeviceIsRooted();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetDeviceIsEmulator();

	public unsafe static string GetCustomChannel()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCustomChannel_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearAndroidScreenChangeDelegate();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearAndroidFoldStateChangeDelegate();

	public static void AddAndroidScreenChangeDelegate(in FAndroidScreenChangeHandler? Handler)
	{
		__AddAndroidScreenChangeDelegate_Internal(Handler?.NativePtr ?? 0);
	}

	public static void AddAndroidFoldStateChangeDelegate(in FAndroidFoldStateChangeHandler? Handler)
	{
		__AddAndroidFoldStateChangeDelegate_Internal(Handler?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenAppWithUrl_Internal(in FString schema, in FString failSchema);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetHarmonyOSVersion_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCustomChannel_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddAndroidScreenChangeDelegate_Internal(nint Handler);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddAndroidFoldStateChangeDelegate_Internal(nint Handler);

	static UKuroStaticAndroidLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroStaticAndroidLibrary");
	}

	protected UKuroStaticAndroidLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
