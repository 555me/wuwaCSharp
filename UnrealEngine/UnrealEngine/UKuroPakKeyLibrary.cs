using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroPakKey.KuroPakKeyLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroPakKeyLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroPakKey.KuroPakKeyLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPakKeyLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPakKeyLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnbindPakMountedCallback();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnbindLoadCallback();

	public unsafe static void SetRSAPublicKey(string PublicKey)
	{
		FString PublicKey2 = FString.AllocTemp(PublicKey);
		__SetRSAPublicKey_Internal(in PublicKey2);
		FString.NativeDestruct(&PublicKey2);
	}

	public static void SetLoadCallback(FKuroKeysLoadComplete? Callback)
	{
		__SetLoadCallback_Internal(Callback?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NeedExtPakKeys();

	public unsafe static void LoadPakKeysFromFile(string FilePath)
	{
		FString FilePath2 = FString.AllocTemp(FilePath);
		__LoadPakKeysFromFile_Internal(in FilePath2);
		FString.NativeDestruct(&FilePath2);
	}

	public unsafe static void LoadKeys(string RSAPubKey, string FilePath, string Tag)
	{
		FString RSAPubKey2 = FString.AllocTemp(RSAPubKey);
		FString FilePath2 = FString.AllocTemp(FilePath);
		FString Tag2 = FString.AllocTemp(Tag);
		__LoadKeys_Internal(in RSAPubKey2, in FilePath2, in Tag2);
		FString.NativeDestruct(&RSAPubKey2);
		FString.NativeDestruct(&FilePath2);
		FString.NativeDestruct(&Tag2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasPendingEncryptedPaks();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetUpdateInterval();

	public static void BindPakMountedCallback(FKuroPakMountedCallback? Callback)
	{
		__BindPakMountedCallback_Internal(Callback?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRSAPublicKey_Internal(in FString PublicKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLoadCallback_Internal(nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LoadPakKeysFromFile_Internal(in FString FilePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LoadKeys_Internal(in FString RSAPubKey, in FString FilePath, in FString Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindPakMountedCallback_Internal(nint Callback);

	static UKuroPakKeyLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroPakKey.KuroPakKeyLibrary");
	}

	protected UKuroPakKeyLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
