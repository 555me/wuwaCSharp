using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Sharphereal.SharpherealReflectionBPL")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class USharpherealReflectionBPL : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __GetStructDefine_FunctionParams
	{
		[FieldOffset(0)]
		public nint Struct;

		[FieldOffset(8)]
		public byte OutDefine;

		[FieldOffset(56)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetClassDefine_FunctionParams
	{
		[FieldOffset(0)]
		public UClassStackOnlyPtr Class;

		[FieldOffset(8)]
		public byte OutDefine;

		[FieldOffset(72)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAllBlueprintProxy_FunctionParams
	{
		[FieldOffset(0)]
		public byte Classes;
	}

	public new const string __ObjectPath = "/Script/Sharphereal.SharpherealReflectionBPL";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __GetStructDefine_NativeFunctionPtr;

	private static nint __GetClassDefine_NativeFunctionPtr;

	private static nint __GetAllBlueprintProxy_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static bool GetStructDefine(UStruct? Struct, ref FSharpherealReflectionStructGenerateDefine? OutDefine)
	{
		__GetStructDefine_FunctionParams* ptr = (__GetStructDefine_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStructDefine_NativeFunctionPtr, ptr);
		ptr->Struct = Struct?.NativePtr ?? IntPtr.Zero;
		if (OutDefine != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSharpherealReflectionStructGenerateDefine.StaticStruct(), (nint)(&ptr->OutDefine), OutDefine.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetStructDefine_NativeFunctionPtr, ptr);
		if (OutDefine != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSharpherealReflectionStructGenerateDefine.StaticStruct(), OutDefine.NativePtr, (nint)(&ptr->OutDefine));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetStructDefine_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetClassDefine(UClassStackOnlyPtr Class, ref FSharpherealReflectionClassGenerateDefine? OutDefine)
	{
		__GetClassDefine_FunctionParams* ptr = (__GetClassDefine_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetClassDefine_NativeFunctionPtr, ptr);
		ptr->Class = Class;
		if (OutDefine != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSharpherealReflectionClassGenerateDefine.StaticStruct(), (nint)(&ptr->OutDefine), OutDefine.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetClassDefine_NativeFunctionPtr, ptr);
		if (OutDefine != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSharpherealReflectionClassGenerateDefine.StaticStruct(), OutDefine.NativePtr, (nint)(&ptr->OutDefine));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetClassDefine_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void GetAllBlueprintProxy(ref TArray<UClass>? Classes)
	{
		__GetAllBlueprintProxy_FunctionParams* ptr = (__GetAllBlueprintProxy_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllBlueprintProxy_NativeFunctionPtr, ptr);
		TArray<UClass>? obj = Classes;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Classes));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAllBlueprintProxy_NativeFunctionPtr, ptr);
		Classes?.MoveAssign((nint)(&ptr->Classes));
		UnrealReflectionUtils.DestroyStruct(__GetAllBlueprintProxy_NativeFunctionPtr, ptr);
	}

	static USharpherealReflectionBPL()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Sharphereal.SharpherealReflectionBPL");
	}

	protected USharpherealReflectionBPL(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
