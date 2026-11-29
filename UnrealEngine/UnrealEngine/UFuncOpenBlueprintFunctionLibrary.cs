using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFuncOpenLibrary.FuncOpenBlueprintFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UFuncOpenBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroFuncOpenLibrary.FuncOpenBlueprintFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UFuncOpenBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UFuncOpenBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void TryOpen(FArrayBuffer InArrayBuffer);

	public unsafe static void SetIsCheckEncrypt(string Str)
	{
		FString Str2 = FString.AllocTemp(Str);
		__SetIsCheckEncrypt_Internal(in Str2);
		FString.NativeDestruct(&Str2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetFirstTimestamp(long timestamp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FArrayBuffer GetEBuffer();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void FreeArrayBuffer(FArrayBuffer InArrayBuffer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsCheckEncrypt_Internal(in FString Str);

	static UFuncOpenBlueprintFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFuncOpenLibrary.FuncOpenBlueprintFunctionLibrary");
	}

	protected UFuncOpenBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
