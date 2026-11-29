#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SharpherealTest.TestClass_UFunction_Direct_Interface")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class UTestClass_UFunction_Direct_Interface : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetInterfaceArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InInterfaceArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetInterface2Array_FunctionParams
	{
		[FieldOffset(0)]
		public byte InInterface2Array;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetInterface2_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface InInterface2;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetInterface_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface InInterface;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutInterfaceArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutInterfaceArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutInterface2Array_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutInterface2Array;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutInterface2_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface OutInterface2;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutInterface_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface OutInterface;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InInterfaceArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InInterfaceArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InInterface2Array_FunctionParams
	{
		[FieldOffset(0)]
		public byte InInterface2Array;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InInterface2_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface InInterface2;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InInterface_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface InInterface;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetInterfaceArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetInterface2Array_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetInterface2_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetInterface_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface __Result;
	}

	public new const string __ObjectPath = "/Script/SharpherealTest.TestClass_UFunction_Direct_Interface";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Object;

	internal static int __PropertyOffset_ObjectCmp;

	internal static int __PropertyOffset_Interface;

	internal static int __PropertyOffset_InterfaceArray;

	private TArray<ISharpherealTestInterface>? _InterfaceArray;

	internal static int __PropertyOffset_Interface2;

	internal static int __PropertyOffset_Interface2Array;

	private TArray<ISharpherealTestInterface2>? _Interface2Array;

	private static nint __SetInterfaceArray_NativeFunctionPtr;

	private static nint __SetInterface2Array_NativeFunctionPtr;

	private static nint __SetInterface2_NativeFunctionPtr;

	private static nint __SetInterface_NativeFunctionPtr;

	private static nint __OutInterfaceArray_NativeFunctionPtr;

	private static nint __OutInterface2Array_NativeFunctionPtr;

	private static nint __OutInterface2_NativeFunctionPtr;

	private static nint __OutInterface_NativeFunctionPtr;

	private static nint __InInterfaceArray_NativeFunctionPtr;

	private static nint __InInterface2Array_NativeFunctionPtr;

	private static nint __InInterface2_NativeFunctionPtr;

	private static nint __InInterface_NativeFunctionPtr;

	private static nint __GetInterfaceArray_NativeFunctionPtr;

	private static nint __GetInterface2Array_NativeFunctionPtr;

	private static nint __GetInterface2_NativeFunctionPtr;

	private static nint __GetInterface_NativeFunctionPtr;

	public unsafe USharpherealTestSimpleClass? Object
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USharpherealTestSimpleClass>((void**)(NativePtr + __PropertyOffset_Object));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Object), value);
		}
	}

	public unsafe USharpherealTestSimpleClass? ObjectCmp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USharpherealTestSimpleClass>((void**)(NativePtr + __PropertyOffset_ObjectCmp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ObjectCmp), value);
		}
	}

	public unsafe ISharpherealTestInterface? Interface
	{
		get
		{
			return (ISharpherealTestInterface)BuiltinUtils.GetOrCreateUObjectByNativePointer(*(nint*)(NativePtr + __PropertyOffset_Interface));
		}
		set
		{
			*(FScriptInterface*)(NativePtr + __PropertyOffset_Interface) = new FScriptInterface(value, value?.InterfaceOffset() ?? 0);
		}
	}

	public TArray<ISharpherealTestInterface> InterfaceArray
	{
		get
		{
			FastCheckIsValid();
			return _InterfaceArray ?? (_InterfaceArray = new TArray<ISharpherealTestInterface>(NativePtr + __PropertyOffset_InterfaceArray, this));
		}
		set
		{
			InterfaceArray.CopyAssign(value);
		}
	}

	public unsafe ISharpherealTestInterface2? Interface2
	{
		get
		{
			return (ISharpherealTestInterface2)BuiltinUtils.GetOrCreateUObjectByNativePointer(*(nint*)(NativePtr + __PropertyOffset_Interface2));
		}
		set
		{
			*(FScriptInterface*)(NativePtr + __PropertyOffset_Interface2) = new FScriptInterface(value, value?.InterfaceOffset() ?? 0);
		}
	}

	public TArray<ISharpherealTestInterface2> Interface2Array
	{
		get
		{
			FastCheckIsValid();
			return _Interface2Array ?? (_Interface2Array = new TArray<ISharpherealTestInterface2>(NativePtr + __PropertyOffset_Interface2Array, this));
		}
		set
		{
			Interface2Array.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTestClass_UFunction_Direct_Interface()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTestClass_UFunction_Direct_Interface(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetInterfaceArray(TArray<ISharpherealTestInterface>? InInterfaceArray)
	{
		__SetInterfaceArray_FunctionParams* ptr = (__SetInterfaceArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetInterfaceArray_NativeFunctionPtr, ptr);
		InInterfaceArray?.CopyTo((nint)(&ptr->InInterfaceArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetInterfaceArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetInterfaceArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetInterface2Array(TArray<ISharpherealTestInterface2>? InInterface2Array)
	{
		__SetInterface2Array_FunctionParams* ptr = (__SetInterface2Array_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetInterface2Array_NativeFunctionPtr, ptr);
		InInterface2Array?.CopyTo((nint)(&ptr->InInterface2Array));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetInterface2Array_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetInterface2Array_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetInterface2(ISharpherealTestInterface2? InInterface2)
	{
		__SetInterface2_FunctionParams* ptr = (__SetInterface2_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetInterface2_NativeFunctionPtr, ptr);
		ptr->InInterface2 = new FScriptInterface(InInterface2, InInterface2?.InterfaceOffset() ?? 0);
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetInterface2_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetInterface(ISharpherealTestInterface? InInterface)
	{
		__SetInterface_FunctionParams* ptr = (__SetInterface_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetInterface_NativeFunctionPtr, ptr);
		ptr->InInterface = new FScriptInterface(InInterface, InInterface?.InterfaceOffset() ?? 0);
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetInterface_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutInterfaceArray(ref TArray<ISharpherealTestInterface>? OutInterfaceArray)
	{
		__OutInterfaceArray_FunctionParams* ptr = (__OutInterfaceArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutInterfaceArray_NativeFunctionPtr, ptr);
		TArray<ISharpherealTestInterface>? obj = OutInterfaceArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutInterfaceArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutInterfaceArray_NativeFunctionPtr, ptr);
		OutInterfaceArray?.MoveAssign((nint)(&ptr->OutInterfaceArray));
		UnrealReflectionUtils.DestroyStruct(__OutInterfaceArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutInterface2Array(ref TArray<ISharpherealTestInterface2>? OutInterface2Array)
	{
		__OutInterface2Array_FunctionParams* ptr = (__OutInterface2Array_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutInterface2Array_NativeFunctionPtr, ptr);
		TArray<ISharpherealTestInterface2>? obj = OutInterface2Array;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutInterface2Array));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutInterface2Array_NativeFunctionPtr, ptr);
		OutInterface2Array?.MoveAssign((nint)(&ptr->OutInterface2Array));
		UnrealReflectionUtils.DestroyStruct(__OutInterface2Array_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutInterface2(ref ISharpherealTestInterface2? OutInterface2)
	{
		__OutInterface2_FunctionParams* ptr = (__OutInterface2_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutInterface2_NativeFunctionPtr, ptr);
		ptr->OutInterface2 = new FScriptInterface(OutInterface2, OutInterface2?.InterfaceOffset() ?? 0);
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutInterface2_NativeFunctionPtr, ptr);
		OutInterface2 = BuiltinUtils.GetOrCreateUObjectByNativePointer(ptr->OutInterface2.ObjectPointer) as ISharpherealTestInterface2;
	}

	[SkipLocalsInit]
	public unsafe void OutInterface(ref ISharpherealTestInterface? OutInterface)
	{
		__OutInterface_FunctionParams* ptr = (__OutInterface_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutInterface_NativeFunctionPtr, ptr);
		ptr->OutInterface = new FScriptInterface(OutInterface, OutInterface?.InterfaceOffset() ?? 0);
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutInterface_NativeFunctionPtr, ptr);
		OutInterface = BuiltinUtils.GetOrCreateUObjectByNativePointer(ptr->OutInterface.ObjectPointer) as ISharpherealTestInterface;
	}

	[SkipLocalsInit]
	public unsafe void InInterfaceArray(in TArray<ISharpherealTestInterface>? InInterfaceArray)
	{
		__InInterfaceArray_FunctionParams* ptr = (__InInterfaceArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InInterfaceArray_NativeFunctionPtr, ptr);
		TArray<ISharpherealTestInterface>? obj = InInterfaceArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InInterfaceArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InInterfaceArray_NativeFunctionPtr, ptr);
		InInterfaceArray?.MoveAssign((nint)(&ptr->InInterfaceArray));
		UnrealReflectionUtils.DestroyStruct(__InInterfaceArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InInterface2Array(in TArray<ISharpherealTestInterface2>? InInterface2Array)
	{
		__InInterface2Array_FunctionParams* ptr = (__InInterface2Array_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InInterface2Array_NativeFunctionPtr, ptr);
		TArray<ISharpherealTestInterface2>? obj = InInterface2Array;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InInterface2Array));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InInterface2Array_NativeFunctionPtr, ptr);
		InInterface2Array?.MoveAssign((nint)(&ptr->InInterface2Array));
		UnrealReflectionUtils.DestroyStruct(__InInterface2Array_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InInterface2(in ISharpherealTestInterface2? InInterface2)
	{
		__InInterface2_FunctionParams* ptr = (__InInterface2_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InInterface2_NativeFunctionPtr, ptr);
		ptr->InInterface2 = new FScriptInterface(InInterface2, InInterface2?.InterfaceOffset() ?? 0);
		UnrealReflectionUtils.CallUFunction(NativePtr, __InInterface2_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InInterface(in ISharpherealTestInterface? InInterface)
	{
		__InInterface_FunctionParams* ptr = (__InInterface_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InInterface_NativeFunctionPtr, ptr);
		ptr->InInterface = new FScriptInterface(InInterface, InInterface?.InterfaceOffset() ?? 0);
		UnrealReflectionUtils.CallUFunction(NativePtr, __InInterface_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe TArray<ISharpherealTestInterface> GetInterfaceArray()
	{
		__GetInterfaceArray_FunctionParams* ptr = (__GetInterfaceArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetInterfaceArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetInterfaceArray_NativeFunctionPtr, ptr);
		TArray<ISharpherealTestInterface> result = new TArray<ISharpherealTestInterface>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetInterfaceArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<ISharpherealTestInterface2> GetInterface2Array()
	{
		__GetInterface2Array_FunctionParams* ptr = (__GetInterface2Array_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetInterface2Array_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetInterface2Array_NativeFunctionPtr, ptr);
		TArray<ISharpherealTestInterface2> result = new TArray<ISharpherealTestInterface2>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetInterface2Array_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe ISharpherealTestInterface2? GetInterface2()
	{
		__GetInterface2_FunctionParams* ptr = (__GetInterface2_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetInterface2_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetInterface2_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer(ptr->__Result.ObjectPointer) as ISharpherealTestInterface2;
	}

	[SkipLocalsInit]
	public unsafe ISharpherealTestInterface? GetInterface()
	{
		__GetInterface_FunctionParams* ptr = (__GetInterface_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetInterface_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetInterface_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer(ptr->__Result.ObjectPointer) as ISharpherealTestInterface;
	}

	static UTestClass_UFunction_Direct_Interface()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SharpherealTest.TestClass_UFunction_Direct_Interface");
	}

	protected UTestClass_UFunction_Direct_Interface(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
