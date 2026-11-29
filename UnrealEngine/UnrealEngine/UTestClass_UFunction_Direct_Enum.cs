#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SharpherealTest.TestClass_UFunction_Direct_Enum")]
[UnrealStructLayout(416, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 416)]
public class UTestClass_UFunction_Direct_Enum : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetEnumSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InEnumSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetEnumMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InEnumMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetEnumAsByteSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InEnumAsByteSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetEnumAsByteMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InEnumAsByteMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEnumAsByteArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InEnumAsByteArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetEnumAsByte_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<FSharpherealTestCEnum> InEnumAsByte;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEnumArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InEnumArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetEnum_FunctionParams
	{
		[FieldOffset(0)]
		public FSharpherealTestEnum InEnum;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutEnumSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutEnumSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutEnumMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutEnumMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutEnumAsByteSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutEnumAsByteSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutEnumAsByteMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutEnumAsByteMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutEnumAsByteArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutEnumAsByteArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OutEnumAsByte_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<FSharpherealTestCEnum> OutEnumAsByte;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutEnumArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutEnumArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OutEnum_FunctionParams
	{
		[FieldOffset(0)]
		public FSharpherealTestEnum OutEnum;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InEnumSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InEnumSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InEnumMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InEnumMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InEnumAsByteSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InEnumAsByteSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InEnumAsByteMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InEnumAsByteMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InEnumAsByteArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InEnumAsByteArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __InEnumAsByte_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<FSharpherealTestCEnum> InEnumAsByte;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InEnumArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InEnumArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __InEnum_FunctionParams
	{
		[FieldOffset(0)]
		public FSharpherealTestEnum InEnum;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetEnumSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetEnumMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetEnumAsByteSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetEnumAsByteMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetEnumAsByteArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetEnumAsByte_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<FSharpherealTestCEnum> __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetEnumArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetEnum_FunctionParams
	{
		[FieldOffset(0)]
		public FSharpherealTestEnum __Result;
	}

	public new const string __ObjectPath = "/Script/SharpherealTest.TestClass_UFunction_Direct_Enum";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EnumAsByte;

	internal static int __PropertyOffset_EnumAsByteArray;

	private TArray<TEnumAsByte<FSharpherealTestCEnum>>? _EnumAsByteArray;

	internal static int __PropertyOffset_EnumAsByteSet;

	private TSet<TEnumAsByte<FSharpherealTestCEnum>>? _EnumAsByteSet;

	internal static int __PropertyOffset_EnumAsByteMap;

	private TMap<TEnumAsByte<FSharpherealTestCEnum>, int>? _EnumAsByteMap;

	internal static int __PropertyOffset_Enum;

	internal static int __PropertyOffset_EnumArray;

	private TArray<FSharpherealTestEnum>? _EnumArray;

	internal static int __PropertyOffset_EnumSet;

	private TSet<FSharpherealTestEnum>? _EnumSet;

	internal static int __PropertyOffset_EnumMap;

	private TMap<FSharpherealTestEnum, int>? _EnumMap;

	private static nint __SetEnumSet_NativeFunctionPtr;

	private static nint __SetEnumMap_NativeFunctionPtr;

	private static nint __SetEnumAsByteSet_NativeFunctionPtr;

	private static nint __SetEnumAsByteMap_NativeFunctionPtr;

	private static nint __SetEnumAsByteArray_NativeFunctionPtr;

	private static nint __SetEnumAsByte_NativeFunctionPtr;

	private static nint __SetEnumArray_NativeFunctionPtr;

	private static nint __SetEnum_NativeFunctionPtr;

	private static nint __OutEnumSet_NativeFunctionPtr;

	private static nint __OutEnumMap_NativeFunctionPtr;

	private static nint __OutEnumAsByteSet_NativeFunctionPtr;

	private static nint __OutEnumAsByteMap_NativeFunctionPtr;

	private static nint __OutEnumAsByteArray_NativeFunctionPtr;

	private static nint __OutEnumAsByte_NativeFunctionPtr;

	private static nint __OutEnumArray_NativeFunctionPtr;

	private static nint __OutEnum_NativeFunctionPtr;

	private static nint __InEnumSet_NativeFunctionPtr;

	private static nint __InEnumMap_NativeFunctionPtr;

	private static nint __InEnumAsByteSet_NativeFunctionPtr;

	private static nint __InEnumAsByteMap_NativeFunctionPtr;

	private static nint __InEnumAsByteArray_NativeFunctionPtr;

	private static nint __InEnumAsByte_NativeFunctionPtr;

	private static nint __InEnumArray_NativeFunctionPtr;

	private static nint __InEnum_NativeFunctionPtr;

	private static nint __GetEnumSet_NativeFunctionPtr;

	private static nint __GetEnumMap_NativeFunctionPtr;

	private static nint __GetEnumAsByteSet_NativeFunctionPtr;

	private static nint __GetEnumAsByteMap_NativeFunctionPtr;

	private static nint __GetEnumAsByteArray_NativeFunctionPtr;

	private static nint __GetEnumAsByte_NativeFunctionPtr;

	private static nint __GetEnumArray_NativeFunctionPtr;

	private static nint __GetEnum_NativeFunctionPtr;

	public unsafe TEnumAsByte<FSharpherealTestCEnum> EnumAsByte
	{
		get
		{
			return *(TEnumAsByte<FSharpherealTestCEnum>*)(NativePtr + __PropertyOffset_EnumAsByte);
		}
		set
		{
			*(TEnumAsByte<FSharpherealTestCEnum>*)(NativePtr + __PropertyOffset_EnumAsByte) = value;
		}
	}

	public TArray<TEnumAsByte<FSharpherealTestCEnum>> EnumAsByteArray
	{
		get
		{
			FastCheckIsValid();
			return _EnumAsByteArray ?? (_EnumAsByteArray = new TArray<TEnumAsByte<FSharpherealTestCEnum>>(NativePtr + __PropertyOffset_EnumAsByteArray, this));
		}
		set
		{
			EnumAsByteArray.CopyAssign(value);
		}
	}

	public TSet<TEnumAsByte<FSharpherealTestCEnum>> EnumAsByteSet
	{
		get
		{
			FastCheckIsValid();
			return _EnumAsByteSet ?? (_EnumAsByteSet = new TSet<TEnumAsByte<FSharpherealTestCEnum>>(NativePtr + __PropertyOffset_EnumAsByteSet, this));
		}
		set
		{
			EnumAsByteSet.CopyAssign(value);
		}
	}

	public TMap<TEnumAsByte<FSharpherealTestCEnum>, int> EnumAsByteMap
	{
		get
		{
			FastCheckIsValid();
			return _EnumAsByteMap ?? (_EnumAsByteMap = new TMap<TEnumAsByte<FSharpherealTestCEnum>, int>(NativePtr + __PropertyOffset_EnumAsByteMap, this));
		}
		set
		{
			EnumAsByteMap.CopyAssign(value);
		}
	}

	public unsafe FSharpherealTestEnum Enum
	{
		get
		{
			return *(FSharpherealTestEnum*)(NativePtr + __PropertyOffset_Enum);
		}
		set
		{
			*(FSharpherealTestEnum*)(NativePtr + __PropertyOffset_Enum) = value;
		}
	}

	public TArray<FSharpherealTestEnum> EnumArray
	{
		get
		{
			FastCheckIsValid();
			return _EnumArray ?? (_EnumArray = new TArray<FSharpherealTestEnum>(NativePtr + __PropertyOffset_EnumArray, this));
		}
		set
		{
			EnumArray.CopyAssign(value);
		}
	}

	public TSet<FSharpherealTestEnum> EnumSet
	{
		get
		{
			FastCheckIsValid();
			return _EnumSet ?? (_EnumSet = new TSet<FSharpherealTestEnum>(NativePtr + __PropertyOffset_EnumSet, this));
		}
		set
		{
			EnumSet.CopyAssign(value);
		}
	}

	public TMap<FSharpherealTestEnum, int> EnumMap
	{
		get
		{
			FastCheckIsValid();
			return _EnumMap ?? (_EnumMap = new TMap<FSharpherealTestEnum, int>(NativePtr + __PropertyOffset_EnumMap, this));
		}
		set
		{
			EnumMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTestClass_UFunction_Direct_Enum()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTestClass_UFunction_Direct_Enum(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetEnumSet(TSet<FSharpherealTestEnum>? InEnumSet)
	{
		__SetEnumSet_FunctionParams* ptr = (__SetEnumSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEnumSet_NativeFunctionPtr, ptr);
		InEnumSet?.CopyTo((nint)(&ptr->InEnumSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetEnumSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetEnumSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetEnumMap(TMap<FSharpherealTestEnum, int>? InEnumMap)
	{
		__SetEnumMap_FunctionParams* ptr = (__SetEnumMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEnumMap_NativeFunctionPtr, ptr);
		InEnumMap?.CopyTo((nint)(&ptr->InEnumMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetEnumMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetEnumMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetEnumAsByteSet(TSet<TEnumAsByte<FSharpherealTestCEnum>>? InEnumAsByteSet)
	{
		__SetEnumAsByteSet_FunctionParams* ptr = (__SetEnumAsByteSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEnumAsByteSet_NativeFunctionPtr, ptr);
		InEnumAsByteSet?.CopyTo((nint)(&ptr->InEnumAsByteSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetEnumAsByteSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetEnumAsByteSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetEnumAsByteMap(TMap<TEnumAsByte<FSharpherealTestCEnum>, int>? InEnumAsByteMap)
	{
		__SetEnumAsByteMap_FunctionParams* ptr = (__SetEnumAsByteMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEnumAsByteMap_NativeFunctionPtr, ptr);
		InEnumAsByteMap?.CopyTo((nint)(&ptr->InEnumAsByteMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetEnumAsByteMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetEnumAsByteMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetEnumAsByteArray(TArray<TEnumAsByte<FSharpherealTestCEnum>>? InEnumAsByteArray)
	{
		__SetEnumAsByteArray_FunctionParams* ptr = (__SetEnumAsByteArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEnumAsByteArray_NativeFunctionPtr, ptr);
		InEnumAsByteArray?.CopyTo((nint)(&ptr->InEnumAsByteArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetEnumAsByteArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetEnumAsByteArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetEnumAsByte(FSharpherealTestCEnum InEnumAsByte)
	{
		__SetEnumAsByte_FunctionParams* ptr = (__SetEnumAsByte_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEnumAsByte_NativeFunctionPtr, ptr);
		ptr->InEnumAsByte = InEnumAsByte;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetEnumAsByte_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetEnumArray(TArray<FSharpherealTestEnum>? InEnumArray)
	{
		__SetEnumArray_FunctionParams* ptr = (__SetEnumArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEnumArray_NativeFunctionPtr, ptr);
		InEnumArray?.CopyTo((nint)(&ptr->InEnumArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetEnumArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetEnumArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetEnum(FSharpherealTestEnum InEnum)
	{
		__SetEnum_FunctionParams* ptr = (__SetEnum_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEnum_NativeFunctionPtr, ptr);
		ptr->InEnum = InEnum;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetEnum_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutEnumSet(ref TSet<FSharpherealTestEnum>? OutEnumSet)
	{
		__OutEnumSet_FunctionParams* ptr = (__OutEnumSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutEnumSet_NativeFunctionPtr, ptr);
		TSet<FSharpherealTestEnum>? obj = OutEnumSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutEnumSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutEnumSet_NativeFunctionPtr, ptr);
		OutEnumSet?.MoveAssign((nint)(&ptr->OutEnumSet));
		UnrealReflectionUtils.DestroyStruct(__OutEnumSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutEnumMap(ref TMap<FSharpherealTestEnum, int>? OutEnumMap)
	{
		__OutEnumMap_FunctionParams* ptr = (__OutEnumMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutEnumMap_NativeFunctionPtr, ptr);
		TMap<FSharpherealTestEnum, int>? obj = OutEnumMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutEnumMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutEnumMap_NativeFunctionPtr, ptr);
		OutEnumMap?.MoveAssign((nint)(&ptr->OutEnumMap));
		UnrealReflectionUtils.DestroyStruct(__OutEnumMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutEnumAsByteSet(ref TSet<TEnumAsByte<FSharpherealTestCEnum>>? OutEnumAsByteSet)
	{
		__OutEnumAsByteSet_FunctionParams* ptr = (__OutEnumAsByteSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutEnumAsByteSet_NativeFunctionPtr, ptr);
		TSet<TEnumAsByte<FSharpherealTestCEnum>>? obj = OutEnumAsByteSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutEnumAsByteSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutEnumAsByteSet_NativeFunctionPtr, ptr);
		OutEnumAsByteSet?.MoveAssign((nint)(&ptr->OutEnumAsByteSet));
		UnrealReflectionUtils.DestroyStruct(__OutEnumAsByteSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutEnumAsByteMap(ref TMap<TEnumAsByte<FSharpherealTestCEnum>, int>? OutEnumAsByteMap)
	{
		__OutEnumAsByteMap_FunctionParams* ptr = (__OutEnumAsByteMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutEnumAsByteMap_NativeFunctionPtr, ptr);
		TMap<TEnumAsByte<FSharpherealTestCEnum>, int>? obj = OutEnumAsByteMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutEnumAsByteMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutEnumAsByteMap_NativeFunctionPtr, ptr);
		OutEnumAsByteMap?.MoveAssign((nint)(&ptr->OutEnumAsByteMap));
		UnrealReflectionUtils.DestroyStruct(__OutEnumAsByteMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutEnumAsByteArray(ref TArray<TEnumAsByte<FSharpherealTestCEnum>>? OutEnumAsByteArray)
	{
		__OutEnumAsByteArray_FunctionParams* ptr = (__OutEnumAsByteArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutEnumAsByteArray_NativeFunctionPtr, ptr);
		TArray<TEnumAsByte<FSharpherealTestCEnum>>? obj = OutEnumAsByteArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutEnumAsByteArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutEnumAsByteArray_NativeFunctionPtr, ptr);
		OutEnumAsByteArray?.MoveAssign((nint)(&ptr->OutEnumAsByteArray));
		UnrealReflectionUtils.DestroyStruct(__OutEnumAsByteArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutEnumAsByte(ref FSharpherealTestCEnum OutEnumAsByte)
	{
		__OutEnumAsByte_FunctionParams* ptr = (__OutEnumAsByte_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutEnumAsByte_NativeFunctionPtr, ptr);
		ptr->OutEnumAsByte = OutEnumAsByte;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutEnumAsByte_NativeFunctionPtr, ptr);
		OutEnumAsByte = ptr->OutEnumAsByte;
	}

	[SkipLocalsInit]
	public unsafe void OutEnumArray(ref TArray<FSharpherealTestEnum>? OutEnumArray)
	{
		__OutEnumArray_FunctionParams* ptr = (__OutEnumArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutEnumArray_NativeFunctionPtr, ptr);
		TArray<FSharpherealTestEnum>? obj = OutEnumArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutEnumArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutEnumArray_NativeFunctionPtr, ptr);
		OutEnumArray?.MoveAssign((nint)(&ptr->OutEnumArray));
		UnrealReflectionUtils.DestroyStruct(__OutEnumArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutEnum(ref FSharpherealTestEnum OutEnum)
	{
		__OutEnum_FunctionParams* ptr = (__OutEnum_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutEnum_NativeFunctionPtr, ptr);
		ptr->OutEnum = OutEnum;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutEnum_NativeFunctionPtr, ptr);
		OutEnum = ptr->OutEnum;
	}

	[SkipLocalsInit]
	public unsafe void InEnumSet(in TSet<FSharpherealTestEnum>? InEnumSet)
	{
		__InEnumSet_FunctionParams* ptr = (__InEnumSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InEnumSet_NativeFunctionPtr, ptr);
		TSet<FSharpherealTestEnum>? obj = InEnumSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InEnumSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InEnumSet_NativeFunctionPtr, ptr);
		InEnumSet?.MoveAssign((nint)(&ptr->InEnumSet));
		UnrealReflectionUtils.DestroyStruct(__InEnumSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InEnumMap(in TMap<FSharpherealTestEnum, int>? InEnumMap)
	{
		__InEnumMap_FunctionParams* ptr = (__InEnumMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InEnumMap_NativeFunctionPtr, ptr);
		TMap<FSharpherealTestEnum, int>? obj = InEnumMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InEnumMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InEnumMap_NativeFunctionPtr, ptr);
		InEnumMap?.MoveAssign((nint)(&ptr->InEnumMap));
		UnrealReflectionUtils.DestroyStruct(__InEnumMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InEnumAsByteSet(in TSet<TEnumAsByte<FSharpherealTestCEnum>>? InEnumAsByteSet)
	{
		__InEnumAsByteSet_FunctionParams* ptr = (__InEnumAsByteSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InEnumAsByteSet_NativeFunctionPtr, ptr);
		TSet<TEnumAsByte<FSharpherealTestCEnum>>? obj = InEnumAsByteSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InEnumAsByteSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InEnumAsByteSet_NativeFunctionPtr, ptr);
		InEnumAsByteSet?.MoveAssign((nint)(&ptr->InEnumAsByteSet));
		UnrealReflectionUtils.DestroyStruct(__InEnumAsByteSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InEnumAsByteMap(in TMap<TEnumAsByte<FSharpherealTestCEnum>, int>? InEnumAsByteMap)
	{
		__InEnumAsByteMap_FunctionParams* ptr = (__InEnumAsByteMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InEnumAsByteMap_NativeFunctionPtr, ptr);
		TMap<TEnumAsByte<FSharpherealTestCEnum>, int>? obj = InEnumAsByteMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InEnumAsByteMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InEnumAsByteMap_NativeFunctionPtr, ptr);
		InEnumAsByteMap?.MoveAssign((nint)(&ptr->InEnumAsByteMap));
		UnrealReflectionUtils.DestroyStruct(__InEnumAsByteMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InEnumAsByteArray(in TArray<TEnumAsByte<FSharpherealTestCEnum>>? InEnumAsByteArray)
	{
		__InEnumAsByteArray_FunctionParams* ptr = (__InEnumAsByteArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InEnumAsByteArray_NativeFunctionPtr, ptr);
		TArray<TEnumAsByte<FSharpherealTestCEnum>>? obj = InEnumAsByteArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InEnumAsByteArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InEnumAsByteArray_NativeFunctionPtr, ptr);
		InEnumAsByteArray?.MoveAssign((nint)(&ptr->InEnumAsByteArray));
		UnrealReflectionUtils.DestroyStruct(__InEnumAsByteArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InEnumAsByte(in FSharpherealTestCEnum InEnumAsByte)
	{
		__InEnumAsByte_FunctionParams* ptr = (__InEnumAsByte_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InEnumAsByte_NativeFunctionPtr, ptr);
		ptr->InEnumAsByte = InEnumAsByte;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InEnumAsByte_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InEnumArray(in TArray<FSharpherealTestEnum>? InEnumArray)
	{
		__InEnumArray_FunctionParams* ptr = (__InEnumArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InEnumArray_NativeFunctionPtr, ptr);
		TArray<FSharpherealTestEnum>? obj = InEnumArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InEnumArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InEnumArray_NativeFunctionPtr, ptr);
		InEnumArray?.MoveAssign((nint)(&ptr->InEnumArray));
		UnrealReflectionUtils.DestroyStruct(__InEnumArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InEnum(in FSharpherealTestEnum InEnum)
	{
		__InEnum_FunctionParams* ptr = (__InEnum_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InEnum_NativeFunctionPtr, ptr);
		ptr->InEnum = InEnum;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InEnum_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe TSet<FSharpherealTestEnum> GetEnumSet()
	{
		__GetEnumSet_FunctionParams* ptr = (__GetEnumSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEnumSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetEnumSet_NativeFunctionPtr, ptr);
		TSet<FSharpherealTestEnum> result = new TSet<FSharpherealTestEnum>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetEnumSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<FSharpherealTestEnum, int> GetEnumMap()
	{
		__GetEnumMap_FunctionParams* ptr = (__GetEnumMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEnumMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetEnumMap_NativeFunctionPtr, ptr);
		TMap<FSharpherealTestEnum, int> result = new TMap<FSharpherealTestEnum, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetEnumMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TSet<TEnumAsByte<FSharpherealTestCEnum>> GetEnumAsByteSet()
	{
		__GetEnumAsByteSet_FunctionParams* ptr = (__GetEnumAsByteSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEnumAsByteSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetEnumAsByteSet_NativeFunctionPtr, ptr);
		TSet<TEnumAsByte<FSharpherealTestCEnum>> result = new TSet<TEnumAsByte<FSharpherealTestCEnum>>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetEnumAsByteSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<TEnumAsByte<FSharpherealTestCEnum>, int> GetEnumAsByteMap()
	{
		__GetEnumAsByteMap_FunctionParams* ptr = (__GetEnumAsByteMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEnumAsByteMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetEnumAsByteMap_NativeFunctionPtr, ptr);
		TMap<TEnumAsByte<FSharpherealTestCEnum>, int> result = new TMap<TEnumAsByte<FSharpherealTestCEnum>, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetEnumAsByteMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<TEnumAsByte<FSharpherealTestCEnum>> GetEnumAsByteArray()
	{
		__GetEnumAsByteArray_FunctionParams* ptr = (__GetEnumAsByteArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEnumAsByteArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetEnumAsByteArray_NativeFunctionPtr, ptr);
		TArray<TEnumAsByte<FSharpherealTestCEnum>> result = new TArray<TEnumAsByte<FSharpherealTestCEnum>>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetEnumAsByteArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TEnumAsByte<FSharpherealTestCEnum> GetEnumAsByte()
	{
		__GetEnumAsByte_FunctionParams* ptr = (__GetEnumAsByte_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEnumAsByte_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetEnumAsByte_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe TArray<FSharpherealTestEnum> GetEnumArray()
	{
		__GetEnumArray_FunctionParams* ptr = (__GetEnumArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEnumArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetEnumArray_NativeFunctionPtr, ptr);
		TArray<FSharpherealTestEnum> result = new TArray<FSharpherealTestEnum>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetEnumArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe FSharpherealTestEnum GetEnum()
	{
		__GetEnum_FunctionParams* ptr = (__GetEnum_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEnum_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetEnum_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UTestClass_UFunction_Direct_Enum()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SharpherealTest.TestClass_UFunction_Direct_Enum");
	}

	protected UTestClass_UFunction_Direct_Enum(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
