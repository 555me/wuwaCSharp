using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroGasStaticLibraryLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroGasStaticLibraryLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroGasStaticLibraryLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroGasStaticLibraryLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroGasStaticLibraryLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void SetMultiAttributesValue(UBaseAttributeSet? AttributeSet, ref TArray<int>? AttributeTypes, ref TArray<float>? BaseValues, ref TArray<float>? CurrentValues)
	{
		__SetMultiAttributesValue_Internal(AttributeSet?.NativePtr ?? IntPtr.Zero, (AttributeTypes ?? new TArray<int>()).NativePtr, (BaseValues ?? new TArray<float>()).NativePtr, (CurrentValues ?? new TArray<float>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMultiAttributesValue_Internal(nint AttributeSet, nint AttributeTypes, nint BaseValues, nint CurrentValues);

	static UKuroGasStaticLibraryLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroGasStaticLibraryLibrary");
	}

	protected UKuroGasStaticLibraryLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
