using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Sharphereal.SharpherealReflectionBPL")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class USharpherealReflectionBPL : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Sharphereal.SharpherealReflectionBPL";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USharpherealReflectionBPL()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USharpherealReflectionBPL(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static bool GetStructDefine(UStruct? Struct, ref FSharpherealReflectionStructGenerateDefine? OutDefine)
	{
		return __GetStructDefine_Internal(Struct?.NativePtr ?? IntPtr.Zero, (OutDefine ?? new FSharpherealReflectionStructGenerateDefine()).NativePtr);
	}

	public static bool GetClassDefine(UClassStackOnlyPtr Class, ref FSharpherealReflectionClassGenerateDefine? OutDefine)
	{
		return __GetClassDefine_Internal(Class._NativePtr, (OutDefine ?? new FSharpherealReflectionClassGenerateDefine()).NativePtr);
	}

	public static void GetAllBlueprintProxy(ref TArray<UClass>? Classes)
	{
		__GetAllBlueprintProxy_Internal((Classes ?? new TArray<UClass>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetStructDefine_Internal(nint Struct, nint OutDefine);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetClassDefine_Internal(nint Class, nint OutDefine);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllBlueprintProxy_Internal(nint Classes);

	static USharpherealReflectionBPL()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Sharphereal.SharpherealReflectionBPL");
	}

	protected USharpherealReflectionBPL(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
