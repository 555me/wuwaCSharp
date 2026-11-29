#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestStruct_Delegate")]
[UnrealStructLayout(480, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 480)]
public class USharpherealTestStruct_Delegate : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetKey_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ExecuteDynMulti1Array_FunctionParams
	{
		[FieldOffset(0)]
		public int Val;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ExecuteDyn1Array_FunctionParams
	{
		[FieldOffset(0)]
		public int Val;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ExecuteDyn0Array_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __CopyMultiDelegate_FunctionParams
	{
		[FieldOffset(0)]
		public byte NewDyn1;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __CopyDelegate_FunctionParams
	{
		[FieldOffset(0)]
		public byte NewDyn0;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __AddKey_FunctionParams
	{
		[FieldOffset(0)]
		public int Val;
	}

	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __AddFTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform A;

		[FieldOffset(48)]
		public FTransform B;

		[FieldOffset(96)]
		public FTransform __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __AddFQuat_FunctionParams
	{
		[FieldOffset(0)]
		public FQuat A;

		[FieldOffset(16)]
		public FQuat B;

		[FieldOffset(32)]
		public FQuat __Result;
	}

	public new const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestStruct_Delegate";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Key;

	internal static int __PropertyOffset_Dyn0;

	private FSharpherealTestDynDelegate0? _Dyn0;

	internal static int __PropertyOffset_Dyn0Array;

	private TArray<FSharpherealTestDynDelegate0>? _Dyn0Array;

	internal static int __PropertyOffset_Dyn1;

	private FSharpherealTestDynDelegate1? _Dyn1;

	internal static int __PropertyOffset_Dyn1Array;

	private TArray<FSharpherealTestDynDelegate1>? _Dyn1Array;

	internal static int __PropertyOffset_DynMulti0;

	private FSharpherealTestDynMultiDelegate0? _DynMulti0;

	internal static int __PropertyOffset_DynMulti0Array;

	private TArray<FSharpherealTestDynMultiDelegate0>? _DynMulti0Array;

	internal static int __PropertyOffset_DynMulti1;

	private FSharpherealTestDynMultiDelegate1? _DynMulti1;

	internal static int __PropertyOffset_DynMulti1Array;

	private TArray<FSharpherealTestDynMultiDelegate1>? _DynMulti1Array;

	internal static int __PropertyOffset_SparseMulti1;

	private FSharpherealTestSparseMultiDelegate1? _SparseMulti1;

	internal static int __PropertyOffset_SparseMulti1Array;

	private TArray<FSharpherealTestSparseMultiDelegate1>? _SparseMulti1Array;

	internal static int __PropertyOffset_DynDelegate_FQuat;

	private FSharpherealTestDynDelegate_FQuat? _DynDelegate_FQuat;

	internal static int __PropertyOffset_DynDelegate_FTransform;

	private FSharpherealTestDynDelegate_FTransform? _DynDelegate_FTransform;

	private static nint __IncKey_NativeFunctionPtr;

	private static nint __GetKey_NativeFunctionPtr;

	private static nint __ExecuteDynMulti1Array_NativeFunctionPtr;

	private static nint __ExecuteDynMulti0Array_NativeFunctionPtr;

	private static nint __ExecuteDyn1Array_NativeFunctionPtr;

	private static nint __ExecuteDyn0Array_NativeFunctionPtr;

	private static nint __CopyMultiDelegate_NativeFunctionPtr;

	private static nint __CopyDelegate_NativeFunctionPtr;

	private static nint __AddKey_NativeFunctionPtr;

	private static nint __AddFTransform_NativeFunctionPtr;

	private static nint __AddFQuat_NativeFunctionPtr;

	public unsafe int Key
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Key);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Key) = value;
		}
	}

	public FSharpherealTestDynDelegate0 Dyn0
	{
		get
		{
			FastCheckIsValid();
			return _Dyn0 ?? (_Dyn0 = new FSharpherealTestDynDelegate0(NativePtr + __PropertyOffset_Dyn0, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_Dyn0, value?.NativePtr ?? 0);
		}
	}

	public TArray<FSharpherealTestDynDelegate0> Dyn0Array
	{
		get
		{
			FastCheckIsValid();
			return _Dyn0Array ?? (_Dyn0Array = new TArray<FSharpherealTestDynDelegate0>(NativePtr + __PropertyOffset_Dyn0Array, this));
		}
		set
		{
			Dyn0Array.CopyAssign(value);
		}
	}

	public FSharpherealTestDynDelegate1 Dyn1
	{
		get
		{
			FastCheckIsValid();
			return _Dyn1 ?? (_Dyn1 = new FSharpherealTestDynDelegate1(NativePtr + __PropertyOffset_Dyn1, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_Dyn1, value?.NativePtr ?? 0);
		}
	}

	public TArray<FSharpherealTestDynDelegate1> Dyn1Array
	{
		get
		{
			FastCheckIsValid();
			return _Dyn1Array ?? (_Dyn1Array = new TArray<FSharpherealTestDynDelegate1>(NativePtr + __PropertyOffset_Dyn1Array, this));
		}
		set
		{
			Dyn1Array.CopyAssign(value);
		}
	}

	public FSharpherealTestDynMultiDelegate0 DynMulti0
	{
		get
		{
			FastCheckIsValid();
			return _DynMulti0 ?? (_DynMulti0 = new FSharpherealTestDynMultiDelegate0(NativePtr + __PropertyOffset_DynMulti0, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_DynMulti0, value?.NativePtr ?? 0);
		}
	}

	public TArray<FSharpherealTestDynMultiDelegate0> DynMulti0Array
	{
		get
		{
			FastCheckIsValid();
			return _DynMulti0Array ?? (_DynMulti0Array = new TArray<FSharpherealTestDynMultiDelegate0>(NativePtr + __PropertyOffset_DynMulti0Array, this));
		}
		set
		{
			DynMulti0Array.CopyAssign(value);
		}
	}

	public FSharpherealTestDynMultiDelegate1 DynMulti1
	{
		get
		{
			FastCheckIsValid();
			return _DynMulti1 ?? (_DynMulti1 = new FSharpherealTestDynMultiDelegate1(NativePtr + __PropertyOffset_DynMulti1, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_DynMulti1, value?.NativePtr ?? 0);
		}
	}

	public TArray<FSharpherealTestDynMultiDelegate1> DynMulti1Array
	{
		get
		{
			FastCheckIsValid();
			return _DynMulti1Array ?? (_DynMulti1Array = new TArray<FSharpherealTestDynMultiDelegate1>(NativePtr + __PropertyOffset_DynMulti1Array, this));
		}
		set
		{
			DynMulti1Array.CopyAssign(value);
		}
	}

	public FSharpherealTestSparseMultiDelegate1 SparseMulti1
	{
		get
		{
			FastCheckIsValid();
			return _SparseMulti1 ?? (_SparseMulti1 = new FSharpherealTestSparseMultiDelegate1(NativePtr + __PropertyOffset_SparseMulti1, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_SparseMulti1, value?.NativePtr ?? 0);
		}
	}

	public TArray<FSharpherealTestSparseMultiDelegate1> SparseMulti1Array
	{
		get
		{
			FastCheckIsValid();
			return _SparseMulti1Array ?? (_SparseMulti1Array = new TArray<FSharpherealTestSparseMultiDelegate1>(NativePtr + __PropertyOffset_SparseMulti1Array, this));
		}
		set
		{
			SparseMulti1Array.CopyAssign(value);
		}
	}

	public FSharpherealTestDynDelegate_FQuat DynDelegate_FQuat
	{
		get
		{
			FastCheckIsValid();
			return _DynDelegate_FQuat ?? (_DynDelegate_FQuat = new FSharpherealTestDynDelegate_FQuat(NativePtr + __PropertyOffset_DynDelegate_FQuat, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_DynDelegate_FQuat, value?.NativePtr ?? 0);
		}
	}

	public FSharpherealTestDynDelegate_FTransform DynDelegate_FTransform
	{
		get
		{
			FastCheckIsValid();
			return _DynDelegate_FTransform ?? (_DynDelegate_FTransform = new FSharpherealTestDynDelegate_FTransform(NativePtr + __PropertyOffset_DynDelegate_FTransform, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_DynDelegate_FTransform, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USharpherealTestStruct_Delegate()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USharpherealTestStruct_Delegate(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void IncKey()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __IncKey_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe int GetKey()
	{
		__GetKey_FunctionParams* ptr = (__GetKey_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetKey_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetKey_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void ExecuteDynMulti1Array(int Val)
	{
		__ExecuteDynMulti1Array_FunctionParams* ptr = (__ExecuteDynMulti1Array_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ExecuteDynMulti1Array_NativeFunctionPtr, ptr);
		ptr->Val = Val;
		UnrealReflectionUtils.CallUFunction(NativePtr, __ExecuteDynMulti1Array_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void ExecuteDynMulti0Array()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __ExecuteDynMulti0Array_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void ExecuteDyn1Array(int Val)
	{
		__ExecuteDyn1Array_FunctionParams* ptr = (__ExecuteDyn1Array_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ExecuteDyn1Array_NativeFunctionPtr, ptr);
		ptr->Val = Val;
		UnrealReflectionUtils.CallUFunction(NativePtr, __ExecuteDyn1Array_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe int ExecuteDyn0Array()
	{
		__ExecuteDyn0Array_FunctionParams* ptr = (__ExecuteDyn0Array_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ExecuteDyn0Array_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __ExecuteDyn0Array_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void CopyMultiDelegate(in FSharpherealTestDynMultiDelegate1? NewDyn1)
	{
		__CopyMultiDelegate_FunctionParams* ptr = (__CopyMultiDelegate_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CopyMultiDelegate_NativeFunctionPtr, ptr);
		FMulticastScriptDelegate.NativeMove((nint)(&ptr->NewDyn1), NewDyn1?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(NativePtr, __CopyMultiDelegate_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__CopyMultiDelegate_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void CopyDelegate(in FSharpherealTestDynDelegate0? NewDyn0)
	{
		__CopyDelegate_FunctionParams* ptr = (__CopyDelegate_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CopyDelegate_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->NewDyn0), NewDyn0?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(NativePtr, __CopyDelegate_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__CopyDelegate_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void AddKey(int Val)
	{
		__AddKey_FunctionParams* ptr = (__AddKey_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddKey_NativeFunctionPtr, ptr);
		ptr->Val = Val;
		UnrealReflectionUtils.CallUFunction(NativePtr, __AddKey_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe FTransform AddFTransform(in FTransform A, in FTransform B)
	{
		__AddFTransform_FunctionParams* ptr = (__AddFTransform_FunctionParams*)(((long)stackalloc byte[159] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddFTransform_NativeFunctionPtr, ptr);
		ptr->A = A;
		ptr->B = B;
		UnrealReflectionUtils.CallUFunction(NativePtr, __AddFTransform_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FQuat AddFQuat(in FQuat A, in FQuat B)
	{
		__AddFQuat_FunctionParams* ptr = (__AddFQuat_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddFQuat_NativeFunctionPtr, ptr);
		ptr->A = A;
		ptr->B = B;
		UnrealReflectionUtils.CallUFunction(NativePtr, __AddFQuat_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static USharpherealTestStruct_Delegate()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SharpherealTest.SharpherealTestStruct_Delegate");
	}

	protected USharpherealTestStruct_Delegate(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
