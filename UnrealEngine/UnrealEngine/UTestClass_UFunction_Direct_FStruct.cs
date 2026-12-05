#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SharpherealTest.TestClass_UFunction_Direct_FStruct")]
[UnrealStructLayout(544, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 544)]
public class UTestClass_UFunction_Direct_FStruct : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetVectorSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InVectorSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetVectorMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InVectorMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetVectorArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InVectorArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __SetVector_FunctionParams
	{
		[FieldOffset(0)]
		public FVector InVector;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetTransformArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InTransformArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SetTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform InTransform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetSimpleStructSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleStructSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetSimpleStructMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleStructMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetSimpleStructArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleStructArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetSimpleStruct_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleStruct;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetQuatArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InQuatArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetQuat_FunctionParams
	{
		[FieldOffset(0)]
		public FQuat InQuat;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutVectorSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutVectorSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutVectorMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutVectorMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutVectorArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutVectorArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __OutVector_FunctionParams
	{
		[FieldOffset(0)]
		public FVector OutVector;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutTransformArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutTransformArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __OutTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform OutTransform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutSimpleStructSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSimpleStructSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutSimpleStructMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSimpleStructMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutSimpleStructArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSimpleStructArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OutSimpleStruct_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSimpleStruct;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutQuatArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutQuatArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutQuat_FunctionParams
	{
		[FieldOffset(0)]
		public FQuat OutQuat;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InVectorSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InVectorSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InVectorMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InVectorMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InVectorArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InVectorArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __InVector_FunctionParams
	{
		[FieldOffset(0)]
		public FVector InVector;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InTransformArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InTransformArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __InTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform InTransform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InSimpleStructSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleStructSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InSimpleStructMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleStructMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InSimpleStructArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleStructArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InSimpleStruct_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleStruct;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InQuatArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InQuatArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InQuat_FunctionParams
	{
		[FieldOffset(0)]
		public FQuat InQuat;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetVectorSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetVectorMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetVectorArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetVector_FunctionParams
	{
		[FieldOffset(0)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetTransformArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetSimpleStructSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetSimpleStructMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSimpleStructArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetSimpleStruct_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetQuatArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetQuat_FunctionParams
	{
		[FieldOffset(0)]
		public FQuat __Result;
	}

	public new const string __ObjectPath = "/Script/SharpherealTest.TestClass_UFunction_Direct_FStruct";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Vector;

	internal static int __PropertyOffset_VectorArray;

	private TArray<FVector>? _VectorArray;

	internal static int __PropertyOffset_VectorSet;

	private TSet<FVector>? _VectorSet;

	internal static int __PropertyOffset_VectorMap;

	private TMap<FVector, int>? _VectorMap;

	internal static int __PropertyOffset_Quat;

	internal static int __PropertyOffset_QuatArray;

	private TArray<FQuat>? _QuatArray;

	internal static int __PropertyOffset_Transform;

	internal static int __PropertyOffset_TransformArray;

	private TArray<FTransform>? _TransformArray;

	internal static int __PropertyOffset_SimpleStruct;

	private FSharpherealTestSimpleStruct? _SimpleStruct;

	internal static int __PropertyOffset_SimpleStructArray;

	private TArray<FSharpherealTestSimpleStruct>? _SimpleStructArray;

	internal static int __PropertyOffset_SimpleStructSet;

	private TSet<FSharpherealTestSimpleStruct>? _SimpleStructSet;

	internal static int __PropertyOffset_SimpleStructMap;

	private TMap<FSharpherealTestSimpleStruct, int>? _SimpleStructMap;

	private static nint __SetVectorSet_NativeFunctionPtr;

	private static nint __SetVectorMap_NativeFunctionPtr;

	private static nint __SetVectorArray_NativeFunctionPtr;

	private static nint __SetVector_NativeFunctionPtr;

	private static nint __SetTransformArray_NativeFunctionPtr;

	private static nint __SetTransform_NativeFunctionPtr;

	private static nint __SetSimpleStructSet_NativeFunctionPtr;

	private static nint __SetSimpleStructMap_NativeFunctionPtr;

	private static nint __SetSimpleStructArray_NativeFunctionPtr;

	private static nint __SetSimpleStruct_NativeFunctionPtr;

	private static nint __SetQuatArray_NativeFunctionPtr;

	private static nint __SetQuat_NativeFunctionPtr;

	private static nint __OutVectorSet_NativeFunctionPtr;

	private static nint __OutVectorMap_NativeFunctionPtr;

	private static nint __OutVectorArray_NativeFunctionPtr;

	private static nint __OutVector_NativeFunctionPtr;

	private static nint __OutTransformArray_NativeFunctionPtr;

	private static nint __OutTransform_NativeFunctionPtr;

	private static nint __OutSimpleStructSet_NativeFunctionPtr;

	private static nint __OutSimpleStructMap_NativeFunctionPtr;

	private static nint __OutSimpleStructArray_NativeFunctionPtr;

	private static nint __OutSimpleStruct_NativeFunctionPtr;

	private static nint __OutQuatArray_NativeFunctionPtr;

	private static nint __OutQuat_NativeFunctionPtr;

	private static nint __InVectorSet_NativeFunctionPtr;

	private static nint __InVectorMap_NativeFunctionPtr;

	private static nint __InVectorArray_NativeFunctionPtr;

	private static nint __InVector_NativeFunctionPtr;

	private static nint __InTransformArray_NativeFunctionPtr;

	private static nint __InTransform_NativeFunctionPtr;

	private static nint __InSimpleStructSet_NativeFunctionPtr;

	private static nint __InSimpleStructMap_NativeFunctionPtr;

	private static nint __InSimpleStructArray_NativeFunctionPtr;

	private static nint __InSimpleStruct_NativeFunctionPtr;

	private static nint __InQuatArray_NativeFunctionPtr;

	private static nint __InQuat_NativeFunctionPtr;

	private static nint __GetVectorSet_NativeFunctionPtr;

	private static nint __GetVectorMap_NativeFunctionPtr;

	private static nint __GetVectorArray_NativeFunctionPtr;

	private static nint __GetVector_NativeFunctionPtr;

	private static nint __GetTransformArray_NativeFunctionPtr;

	private static nint __GetTransform_NativeFunctionPtr;

	private static nint __GetSimpleStructSet_NativeFunctionPtr;

	private static nint __GetSimpleStructMap_NativeFunctionPtr;

	private static nint __GetSimpleStructArray_NativeFunctionPtr;

	private static nint __GetSimpleStruct_NativeFunctionPtr;

	private static nint __GetQuatArray_NativeFunctionPtr;

	private static nint __GetQuat_NativeFunctionPtr;

	public unsafe FVector Vector
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Vector);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Vector) = value;
		}
	}

	public TArray<FVector> VectorArray
	{
		get
		{
			FastCheckIsValid();
			return _VectorArray ?? (_VectorArray = new TArray<FVector>(NativePtr + __PropertyOffset_VectorArray, this));
		}
		set
		{
			VectorArray.CopyAssign(value);
		}
	}

	public TSet<FVector> VectorSet
	{
		get
		{
			FastCheckIsValid();
			return _VectorSet ?? (_VectorSet = new TSet<FVector>(NativePtr + __PropertyOffset_VectorSet, this));
		}
		set
		{
			VectorSet.CopyAssign(value);
		}
	}

	public TMap<FVector, int> VectorMap
	{
		get
		{
			FastCheckIsValid();
			return _VectorMap ?? (_VectorMap = new TMap<FVector, int>(NativePtr + __PropertyOffset_VectorMap, this));
		}
		set
		{
			VectorMap.CopyAssign(value);
		}
	}

	public unsafe FQuat Quat
	{
		get
		{
			return *(FQuat*)(NativePtr + __PropertyOffset_Quat);
		}
		set
		{
			*(FQuat*)(NativePtr + __PropertyOffset_Quat) = value;
		}
	}

	public TArray<FQuat> QuatArray
	{
		get
		{
			FastCheckIsValid();
			return _QuatArray ?? (_QuatArray = new TArray<FQuat>(NativePtr + __PropertyOffset_QuatArray, this));
		}
		set
		{
			QuatArray.CopyAssign(value);
		}
	}

	public unsafe FTransform Transform
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_Transform);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_Transform) = value;
		}
	}

	public TArray<FTransform> TransformArray
	{
		get
		{
			FastCheckIsValid();
			return _TransformArray ?? (_TransformArray = new TArray<FTransform>(NativePtr + __PropertyOffset_TransformArray, this));
		}
		set
		{
			TransformArray.CopyAssign(value);
		}
	}

	public FSharpherealTestSimpleStruct SimpleStruct
	{
		get
		{
			FastCheckIsValid();
			return _SimpleStruct ?? (_SimpleStruct = new FSharpherealTestSimpleStruct(NativePtr + __PropertyOffset_SimpleStruct, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSharpherealTestSimpleStruct.StaticStruct(), NativePtr + __PropertyOffset_SimpleStruct, value.NativePtr);
		}
	}

	public TArray<FSharpherealTestSimpleStruct> SimpleStructArray
	{
		get
		{
			FastCheckIsValid();
			return _SimpleStructArray ?? (_SimpleStructArray = new TArray<FSharpherealTestSimpleStruct>(NativePtr + __PropertyOffset_SimpleStructArray, this));
		}
		set
		{
			SimpleStructArray.CopyAssign(value);
		}
	}

	public TSet<FSharpherealTestSimpleStruct> SimpleStructSet
	{
		get
		{
			FastCheckIsValid();
			return _SimpleStructSet ?? (_SimpleStructSet = new TSet<FSharpherealTestSimpleStruct>(NativePtr + __PropertyOffset_SimpleStructSet, this));
		}
		set
		{
			SimpleStructSet.CopyAssign(value);
		}
	}

	public TMap<FSharpherealTestSimpleStruct, int> SimpleStructMap
	{
		get
		{
			FastCheckIsValid();
			return _SimpleStructMap ?? (_SimpleStructMap = new TMap<FSharpherealTestSimpleStruct, int>(NativePtr + __PropertyOffset_SimpleStructMap, this));
		}
		set
		{
			SimpleStructMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTestClass_UFunction_Direct_FStruct()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTestClass_UFunction_Direct_FStruct(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetVectorSet(TSet<FVector>? InVectorSet)
	{
		__SetVectorSet_FunctionParams* ptr = (__SetVectorSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetVectorSet_NativeFunctionPtr, ptr);
		InVectorSet?.CopyTo((nint)(&ptr->InVectorSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetVectorSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetVectorSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetVectorMap(TMap<FVector, int>? InVectorMap)
	{
		__SetVectorMap_FunctionParams* ptr = (__SetVectorMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetVectorMap_NativeFunctionPtr, ptr);
		InVectorMap?.CopyTo((nint)(&ptr->InVectorMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetVectorMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetVectorMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetVectorArray(TArray<FVector>? InVectorArray)
	{
		__SetVectorArray_FunctionParams* ptr = (__SetVectorArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetVectorArray_NativeFunctionPtr, ptr);
		InVectorArray?.CopyTo((nint)(&ptr->InVectorArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetVectorArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetVectorArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetVector(FVector InVector)
	{
		__SetVector_FunctionParams* ptr = (__SetVector_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetVector_NativeFunctionPtr, ptr);
		ptr->InVector = InVector;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetVector_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetTransformArray(TArray<FTransform>? InTransformArray)
	{
		__SetTransformArray_FunctionParams* ptr = (__SetTransformArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTransformArray_NativeFunctionPtr, ptr);
		InTransformArray?.CopyTo((nint)(&ptr->InTransformArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetTransformArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetTransformArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetTransform(FTransform InTransform)
	{
		__SetTransform_FunctionParams* ptr = (__SetTransform_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTransform_NativeFunctionPtr, ptr);
		ptr->InTransform = InTransform;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetTransform_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSimpleStructSet(TSet<FSharpherealTestSimpleStruct>? InSimpleStructSet)
	{
		__SetSimpleStructSet_FunctionParams* ptr = (__SetSimpleStructSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSimpleStructSet_NativeFunctionPtr, ptr);
		InSimpleStructSet?.CopyTo((nint)(&ptr->InSimpleStructSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSimpleStructSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSimpleStructSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSimpleStructMap(TMap<FSharpherealTestSimpleStruct, int>? InSimpleStructMap)
	{
		__SetSimpleStructMap_FunctionParams* ptr = (__SetSimpleStructMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSimpleStructMap_NativeFunctionPtr, ptr);
		InSimpleStructMap?.CopyTo((nint)(&ptr->InSimpleStructMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSimpleStructMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSimpleStructMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSimpleStructArray(TArray<FSharpherealTestSimpleStruct>? InSimpleStructArray)
	{
		__SetSimpleStructArray_FunctionParams* ptr = (__SetSimpleStructArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSimpleStructArray_NativeFunctionPtr, ptr);
		InSimpleStructArray?.CopyTo((nint)(&ptr->InSimpleStructArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSimpleStructArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSimpleStructArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSimpleStruct(FSharpherealTestSimpleStruct? InSimpleStruct)
	{
		__SetSimpleStruct_FunctionParams* ptr = (__SetSimpleStruct_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSimpleStruct_NativeFunctionPtr, ptr);
		if (InSimpleStruct != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSharpherealTestSimpleStruct.StaticStruct(), (nint)(&ptr->InSimpleStruct), InSimpleStruct.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSimpleStruct_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSimpleStruct_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetQuatArray(TArray<FQuat>? InQuatArray)
	{
		__SetQuatArray_FunctionParams* ptr = (__SetQuatArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetQuatArray_NativeFunctionPtr, ptr);
		InQuatArray?.CopyTo((nint)(&ptr->InQuatArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetQuatArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetQuatArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetQuat(FQuat InQuat)
	{
		__SetQuat_FunctionParams* ptr = (__SetQuat_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetQuat_NativeFunctionPtr, ptr);
		ptr->InQuat = InQuat;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetQuat_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutVectorSet(ref TSet<FVector>? OutVectorSet)
	{
		__OutVectorSet_FunctionParams* ptr = (__OutVectorSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutVectorSet_NativeFunctionPtr, ptr);
		TSet<FVector>? obj = OutVectorSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutVectorSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutVectorSet_NativeFunctionPtr, ptr);
		OutVectorSet?.MoveAssign((nint)(&ptr->OutVectorSet));
		UnrealReflectionUtils.DestroyStruct(__OutVectorSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutVectorMap(ref TMap<FVector, int>? OutVectorMap)
	{
		__OutVectorMap_FunctionParams* ptr = (__OutVectorMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutVectorMap_NativeFunctionPtr, ptr);
		TMap<FVector, int>? obj = OutVectorMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutVectorMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutVectorMap_NativeFunctionPtr, ptr);
		OutVectorMap?.MoveAssign((nint)(&ptr->OutVectorMap));
		UnrealReflectionUtils.DestroyStruct(__OutVectorMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutVectorArray(ref TArray<FVector>? OutVectorArray)
	{
		__OutVectorArray_FunctionParams* ptr = (__OutVectorArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutVectorArray_NativeFunctionPtr, ptr);
		TArray<FVector>? obj = OutVectorArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutVectorArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutVectorArray_NativeFunctionPtr, ptr);
		OutVectorArray?.MoveAssign((nint)(&ptr->OutVectorArray));
		UnrealReflectionUtils.DestroyStruct(__OutVectorArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutVector(ref FVector OutVector)
	{
		__OutVector_FunctionParams* ptr = (__OutVector_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutVector_NativeFunctionPtr, ptr);
		ptr->OutVector = OutVector;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutVector_NativeFunctionPtr, ptr);
		OutVector = ptr->OutVector;
	}

	[SkipLocalsInit]
	public unsafe void OutTransformArray(ref TArray<FTransform>? OutTransformArray)
	{
		__OutTransformArray_FunctionParams* ptr = (__OutTransformArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutTransformArray_NativeFunctionPtr, ptr);
		TArray<FTransform>? obj = OutTransformArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutTransformArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutTransformArray_NativeFunctionPtr, ptr);
		OutTransformArray?.MoveAssign((nint)(&ptr->OutTransformArray));
		UnrealReflectionUtils.DestroyStruct(__OutTransformArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutTransform(ref FTransform OutTransform)
	{
		__OutTransform_FunctionParams* ptr = (__OutTransform_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutTransform_NativeFunctionPtr, ptr);
		ptr->OutTransform = OutTransform;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutTransform_NativeFunctionPtr, ptr);
		OutTransform = ptr->OutTransform;
	}

	[SkipLocalsInit]
	public unsafe void OutSimpleStructSet(ref TSet<FSharpherealTestSimpleStruct>? OutSimpleStructSet)
	{
		__OutSimpleStructSet_FunctionParams* ptr = (__OutSimpleStructSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSimpleStructSet_NativeFunctionPtr, ptr);
		TSet<FSharpherealTestSimpleStruct>? obj = OutSimpleStructSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSimpleStructSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSimpleStructSet_NativeFunctionPtr, ptr);
		OutSimpleStructSet?.MoveAssign((nint)(&ptr->OutSimpleStructSet));
		UnrealReflectionUtils.DestroyStruct(__OutSimpleStructSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSimpleStructMap(ref TMap<FSharpherealTestSimpleStruct, int>? OutSimpleStructMap)
	{
		__OutSimpleStructMap_FunctionParams* ptr = (__OutSimpleStructMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSimpleStructMap_NativeFunctionPtr, ptr);
		TMap<FSharpherealTestSimpleStruct, int>? obj = OutSimpleStructMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSimpleStructMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSimpleStructMap_NativeFunctionPtr, ptr);
		OutSimpleStructMap?.MoveAssign((nint)(&ptr->OutSimpleStructMap));
		UnrealReflectionUtils.DestroyStruct(__OutSimpleStructMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSimpleStructArray(ref TArray<FSharpherealTestSimpleStruct>? OutSimpleStructArray)
	{
		__OutSimpleStructArray_FunctionParams* ptr = (__OutSimpleStructArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSimpleStructArray_NativeFunctionPtr, ptr);
		TArray<FSharpherealTestSimpleStruct>? obj = OutSimpleStructArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSimpleStructArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSimpleStructArray_NativeFunctionPtr, ptr);
		OutSimpleStructArray?.MoveAssign((nint)(&ptr->OutSimpleStructArray));
		UnrealReflectionUtils.DestroyStruct(__OutSimpleStructArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSimpleStruct(ref FSharpherealTestSimpleStruct? OutSimpleStruct)
	{
		__OutSimpleStruct_FunctionParams* ptr = (__OutSimpleStruct_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSimpleStruct_NativeFunctionPtr, ptr);
		if (OutSimpleStruct != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSharpherealTestSimpleStruct.StaticStruct(), (nint)(&ptr->OutSimpleStruct), OutSimpleStruct.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSimpleStruct_NativeFunctionPtr, ptr);
		if (OutSimpleStruct != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSharpherealTestSimpleStruct.StaticStruct(), OutSimpleStruct.NativePtr, (nint)(&ptr->OutSimpleStruct));
		}
		UnrealReflectionUtils.DestroyStruct(__OutSimpleStruct_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutQuatArray(ref TArray<FQuat>? OutQuatArray)
	{
		__OutQuatArray_FunctionParams* ptr = (__OutQuatArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutQuatArray_NativeFunctionPtr, ptr);
		TArray<FQuat>? obj = OutQuatArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutQuatArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutQuatArray_NativeFunctionPtr, ptr);
		OutQuatArray?.MoveAssign((nint)(&ptr->OutQuatArray));
		UnrealReflectionUtils.DestroyStruct(__OutQuatArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutQuat(ref FQuat OutQuat)
	{
		__OutQuat_FunctionParams* ptr = (__OutQuat_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutQuat_NativeFunctionPtr, ptr);
		ptr->OutQuat = OutQuat;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutQuat_NativeFunctionPtr, ptr);
		OutQuat = ptr->OutQuat;
	}

	[SkipLocalsInit]
	public unsafe void InVectorSet(in TSet<FVector>? InVectorSet)
	{
		__InVectorSet_FunctionParams* ptr = (__InVectorSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InVectorSet_NativeFunctionPtr, ptr);
		TSet<FVector>? obj = InVectorSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InVectorSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InVectorSet_NativeFunctionPtr, ptr);
		InVectorSet?.MoveAssign((nint)(&ptr->InVectorSet));
		UnrealReflectionUtils.DestroyStruct(__InVectorSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InVectorMap(in TMap<FVector, int>? InVectorMap)
	{
		__InVectorMap_FunctionParams* ptr = (__InVectorMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InVectorMap_NativeFunctionPtr, ptr);
		TMap<FVector, int>? obj = InVectorMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InVectorMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InVectorMap_NativeFunctionPtr, ptr);
		InVectorMap?.MoveAssign((nint)(&ptr->InVectorMap));
		UnrealReflectionUtils.DestroyStruct(__InVectorMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InVectorArray(in TArray<FVector>? InVectorArray)
	{
		__InVectorArray_FunctionParams* ptr = (__InVectorArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InVectorArray_NativeFunctionPtr, ptr);
		TArray<FVector>? obj = InVectorArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InVectorArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InVectorArray_NativeFunctionPtr, ptr);
		InVectorArray?.MoveAssign((nint)(&ptr->InVectorArray));
		UnrealReflectionUtils.DestroyStruct(__InVectorArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InVector(in FVector InVector)
	{
		__InVector_FunctionParams* ptr = (__InVector_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InVector_NativeFunctionPtr, ptr);
		ptr->InVector = InVector;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InVector_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InTransformArray(in TArray<FTransform>? InTransformArray)
	{
		__InTransformArray_FunctionParams* ptr = (__InTransformArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InTransformArray_NativeFunctionPtr, ptr);
		TArray<FTransform>? obj = InTransformArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InTransformArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InTransformArray_NativeFunctionPtr, ptr);
		InTransformArray?.MoveAssign((nint)(&ptr->InTransformArray));
		UnrealReflectionUtils.DestroyStruct(__InTransformArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InTransform(in FTransform InTransform)
	{
		__InTransform_FunctionParams* ptr = (__InTransform_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InTransform_NativeFunctionPtr, ptr);
		ptr->InTransform = InTransform;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InTransform_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSimpleStructSet(in TSet<FSharpherealTestSimpleStruct>? InSimpleStructSet)
	{
		__InSimpleStructSet_FunctionParams* ptr = (__InSimpleStructSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSimpleStructSet_NativeFunctionPtr, ptr);
		TSet<FSharpherealTestSimpleStruct>? obj = InSimpleStructSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSimpleStructSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSimpleStructSet_NativeFunctionPtr, ptr);
		InSimpleStructSet?.MoveAssign((nint)(&ptr->InSimpleStructSet));
		UnrealReflectionUtils.DestroyStruct(__InSimpleStructSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSimpleStructMap(in TMap<FSharpherealTestSimpleStruct, int>? InSimpleStructMap)
	{
		__InSimpleStructMap_FunctionParams* ptr = (__InSimpleStructMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSimpleStructMap_NativeFunctionPtr, ptr);
		TMap<FSharpherealTestSimpleStruct, int>? obj = InSimpleStructMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSimpleStructMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSimpleStructMap_NativeFunctionPtr, ptr);
		InSimpleStructMap?.MoveAssign((nint)(&ptr->InSimpleStructMap));
		UnrealReflectionUtils.DestroyStruct(__InSimpleStructMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSimpleStructArray(in TArray<FSharpherealTestSimpleStruct>? InSimpleStructArray)
	{
		__InSimpleStructArray_FunctionParams* ptr = (__InSimpleStructArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSimpleStructArray_NativeFunctionPtr, ptr);
		TArray<FSharpherealTestSimpleStruct>? obj = InSimpleStructArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSimpleStructArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSimpleStructArray_NativeFunctionPtr, ptr);
		InSimpleStructArray?.MoveAssign((nint)(&ptr->InSimpleStructArray));
		UnrealReflectionUtils.DestroyStruct(__InSimpleStructArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSimpleStruct(in FSharpherealTestSimpleStruct? InSimpleStruct)
	{
		__InSimpleStruct_FunctionParams* ptr = (__InSimpleStruct_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSimpleStruct_NativeFunctionPtr, ptr);
		if (InSimpleStruct != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSharpherealTestSimpleStruct.StaticStruct(), (nint)(&ptr->InSimpleStruct), InSimpleStruct.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSimpleStruct_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__InSimpleStruct_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InQuatArray(in TArray<FQuat>? InQuatArray)
	{
		__InQuatArray_FunctionParams* ptr = (__InQuatArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InQuatArray_NativeFunctionPtr, ptr);
		TArray<FQuat>? obj = InQuatArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InQuatArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InQuatArray_NativeFunctionPtr, ptr);
		InQuatArray?.MoveAssign((nint)(&ptr->InQuatArray));
		UnrealReflectionUtils.DestroyStruct(__InQuatArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InQuat(in FQuat InQuat)
	{
		__InQuat_FunctionParams* ptr = (__InQuat_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InQuat_NativeFunctionPtr, ptr);
		ptr->InQuat = InQuat;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InQuat_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe TSet<FVector> GetVectorSet()
	{
		__GetVectorSet_FunctionParams* ptr = (__GetVectorSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetVectorSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetVectorSet_NativeFunctionPtr, ptr);
		TSet<FVector> result = new TSet<FVector>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetVectorSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<FVector, int> GetVectorMap()
	{
		__GetVectorMap_FunctionParams* ptr = (__GetVectorMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetVectorMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetVectorMap_NativeFunctionPtr, ptr);
		TMap<FVector, int> result = new TMap<FVector, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetVectorMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<FVector> GetVectorArray()
	{
		__GetVectorArray_FunctionParams* ptr = (__GetVectorArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetVectorArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetVectorArray_NativeFunctionPtr, ptr);
		TArray<FVector> result = new TArray<FVector>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetVectorArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe FVector GetVector()
	{
		__GetVector_FunctionParams* ptr = (__GetVector_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetVector_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetVector_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe TArray<FTransform> GetTransformArray()
	{
		__GetTransformArray_FunctionParams* ptr = (__GetTransformArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTransformArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetTransformArray_NativeFunctionPtr, ptr);
		TArray<FTransform> result = new TArray<FTransform>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetTransformArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe FTransform GetTransform()
	{
		__GetTransform_FunctionParams* ptr = (__GetTransform_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTransform_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetTransform_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe TSet<FSharpherealTestSimpleStruct> GetSimpleStructSet()
	{
		__GetSimpleStructSet_FunctionParams* ptr = (__GetSimpleStructSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSimpleStructSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSimpleStructSet_NativeFunctionPtr, ptr);
		TSet<FSharpherealTestSimpleStruct> result = new TSet<FSharpherealTestSimpleStruct>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSimpleStructSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<FSharpherealTestSimpleStruct, int> GetSimpleStructMap()
	{
		__GetSimpleStructMap_FunctionParams* ptr = (__GetSimpleStructMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSimpleStructMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSimpleStructMap_NativeFunctionPtr, ptr);
		TMap<FSharpherealTestSimpleStruct, int> result = new TMap<FSharpherealTestSimpleStruct, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSimpleStructMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<FSharpherealTestSimpleStruct> GetSimpleStructArray()
	{
		__GetSimpleStructArray_FunctionParams* ptr = (__GetSimpleStructArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSimpleStructArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSimpleStructArray_NativeFunctionPtr, ptr);
		TArray<FSharpherealTestSimpleStruct> result = new TArray<FSharpherealTestSimpleStruct>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSimpleStructArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe FSharpherealTestSimpleStruct GetSimpleStruct()
	{
		__GetSimpleStruct_FunctionParams* ptr = (__GetSimpleStruct_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSimpleStruct_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSimpleStruct_NativeFunctionPtr, ptr);
		FSharpherealTestSimpleStruct result = new FSharpherealTestSimpleStruct((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSimpleStruct_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<FQuat> GetQuatArray()
	{
		__GetQuatArray_FunctionParams* ptr = (__GetQuatArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetQuatArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetQuatArray_NativeFunctionPtr, ptr);
		TArray<FQuat> result = new TArray<FQuat>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetQuatArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe FQuat GetQuat()
	{
		__GetQuat_FunctionParams* ptr = (__GetQuat_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetQuat_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetQuat_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UTestClass_UFunction_Direct_FStruct()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SharpherealTest.TestClass_UFunction_Direct_FStruct");
	}

	protected UTestClass_UFunction_Direct_FStruct(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
