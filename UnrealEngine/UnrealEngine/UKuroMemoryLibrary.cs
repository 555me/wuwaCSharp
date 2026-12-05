using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroMemoryLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroMemoryLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __PrintUObjectMemoryInfo_FunctionParams
	{
		[FieldOffset(0)]
		public nint Object;
	}

	public new const string __ObjectPath = "/Script/KuroUtility.KuroMemoryLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __PrintUObjectMemoryInfo_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroMemoryLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroMemoryLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void PrintUObjectMemoryInfo(UObject? Object)
	{
		__PrintUObjectMemoryInfo_FunctionParams* ptr = (__PrintUObjectMemoryInfo_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PrintUObjectMemoryInfo_NativeFunctionPtr, ptr);
		ptr->Object = Object?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PrintUObjectMemoryInfo_NativeFunctionPtr, ptr);
	}

	static UKuroMemoryLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroMemoryLibrary");
	}

	protected UKuroMemoryLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
