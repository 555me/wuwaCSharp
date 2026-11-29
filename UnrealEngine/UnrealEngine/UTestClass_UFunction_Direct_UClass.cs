#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SharpherealTest.TestClass_UFunction_Direct_UClass")]
[UnrealStructLayout(848, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 848)]
public class UTestClass_UFunction_Direct_UClass : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SetSubPathString_FunctionParams
	{
		[FieldOffset(0)]
		public byte ObjectPtr;

		[FieldOffset(48)]
		public FString SubPathString;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetSubClassSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSubClassSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetSubClassMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSubClassMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetSubClassArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSubClassArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetSubClass_FunctionParams
	{
		[FieldOffset(0)]
		public TSubclassOf<USharpherealTestSimpleClass> InSubClass;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetStClassSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InStClassSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetStClassMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InStClassMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetStClassArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InStClassArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetStClass_FunctionParams
	{
		[FieldOffset(0)]
		public UClassStackOnlyPtr InStClass;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetSoftClassSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftClassSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetSoftClassMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftClassMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetSoftClassArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftClassArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SetSoftClass_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftClass;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetClassPathSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InClassPathSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetClassPathMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InClassPathMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetClassPathArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InClassPathArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetClassPath_FunctionParams
	{
		[FieldOffset(0)]
		public byte InClassPath;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutSubClassSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSubClassSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutSubClassMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSubClassMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutSubClassArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSubClassArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OutSubClass_FunctionParams
	{
		[FieldOffset(0)]
		public TSubclassOf<USharpherealTestSimpleClass> OutSubClass;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutStClassSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutStClassSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutStClassMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutStClassMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutStClassArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutStClassArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OutStClass_FunctionParams
	{
		[FieldOffset(0)]
		public UClassStackOnlyPtr OutStClass;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutSoftClassSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSoftClassSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutSoftClassMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSoftClassMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutSoftClassArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSoftClassArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __OutSoftClass_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSoftClass;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutClassPathSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutClassPathSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutClassPathMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutClassPathMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutClassPathArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutClassPathArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OutClassPath_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutClassPath;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InSubClassSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSubClassSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InSubClassMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSubClassMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InSubClassArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSubClassArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __InSubClass_FunctionParams
	{
		[FieldOffset(0)]
		public TSubclassOf<USharpherealTestSimpleClass> InSubClass;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InStClassSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InStClassSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InStClassMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InStClassMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InStClassArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InStClassArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __InStClass_FunctionParams
	{
		[FieldOffset(0)]
		public UClassStackOnlyPtr InStClass;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InSoftClassSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftClassSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InSoftClassMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftClassMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InSoftClassArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftClassArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __InSoftClass_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftClass;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InClassPathSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InClassPathSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InClassPathMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InClassPathMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InClassPathArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InClassPathArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InClassPath_FunctionParams
	{
		[FieldOffset(0)]
		public byte InClassPath;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetSubClassSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetSubClassMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSubClassArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetSubClass_FunctionParams
	{
		[FieldOffset(0)]
		public TSubclassOf<USharpherealTestSimpleClass> __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetStClassSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetStClassMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetStClassArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetStClass_FunctionParams
	{
		[FieldOffset(0)]
		public UClassStackOnlyPtr __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetSoftClassSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetSoftClassMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSoftClassArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetSoftClass_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetClassPathSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetClassPathMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetClassPathArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetClassPath_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	public new const string __ObjectPath = "/Script/SharpherealTest.TestClass_UFunction_Direct_UClass";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StClass;

	internal static int __PropertyOffset_StClassArray;

	private TArray<UClass>? _StClassArray;

	internal static int __PropertyOffset_StClassSet;

	private TSet<UClass>? _StClassSet;

	internal static int __PropertyOffset_StClassMap;

	private TMap<UClass, int>? _StClassMap;

	internal static int __PropertyOffset_SoftClass;

	internal static int __PropertyOffset_SoftClassArray;

	private TArray<TSoftClassPtr<USharpherealTestSimpleClass>>? _SoftClassArray;

	internal static int __PropertyOffset_SoftClassSet;

	private TSet<TSoftClassPtr<USharpherealTestSimpleClass>>? _SoftClassSet;

	internal static int __PropertyOffset_SoftClassMap;

	private TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int>? _SoftClassMap;

	internal static int __PropertyOffset_SubClass;

	internal static int __PropertyOffset_SubClassArray;

	private TArray<TSubclassOf<USharpherealTestSimpleClass>>? _SubClassArray;

	internal static int __PropertyOffset_SubClassSet;

	private TSet<TSubclassOf<USharpherealTestSimpleClass>>? _SubClassSet;

	internal static int __PropertyOffset_SubClassMap;

	private TMap<TSubclassOf<USharpherealTestSimpleClass>, int>? _SubClassMap;

	internal static int __PropertyOffset_ClassPath;

	private FSoftClassPath? _ClassPath;

	internal static int __PropertyOffset_ClassPathArray;

	private TArray<FSoftClassPath>? _ClassPathArray;

	internal static int __PropertyOffset_ClassPathSet;

	private TSet<FSoftClassPath>? _ClassPathSet;

	internal static int __PropertyOffset_ClassPathMap;

	private TMap<FSoftClassPath, int>? _ClassPathMap;

	private static nint __SetSubPathString_NativeFunctionPtr;

	private static nint __SetSubClassSet_NativeFunctionPtr;

	private static nint __SetSubClassMap_NativeFunctionPtr;

	private static nint __SetSubClassArray_NativeFunctionPtr;

	private static nint __SetSubClass_NativeFunctionPtr;

	private static nint __SetStClassSet_NativeFunctionPtr;

	private static nint __SetStClassMap_NativeFunctionPtr;

	private static nint __SetStClassArray_NativeFunctionPtr;

	private static nint __SetStClass_NativeFunctionPtr;

	private static nint __SetSoftClassSet_NativeFunctionPtr;

	private static nint __SetSoftClassMap_NativeFunctionPtr;

	private static nint __SetSoftClassArray_NativeFunctionPtr;

	private static nint __SetSoftClass_NativeFunctionPtr;

	private static nint __SetClassPathSet_NativeFunctionPtr;

	private static nint __SetClassPathMap_NativeFunctionPtr;

	private static nint __SetClassPathArray_NativeFunctionPtr;

	private static nint __SetClassPath_NativeFunctionPtr;

	private static nint __OutSubClassSet_NativeFunctionPtr;

	private static nint __OutSubClassMap_NativeFunctionPtr;

	private static nint __OutSubClassArray_NativeFunctionPtr;

	private static nint __OutSubClass_NativeFunctionPtr;

	private static nint __OutStClassSet_NativeFunctionPtr;

	private static nint __OutStClassMap_NativeFunctionPtr;

	private static nint __OutStClassArray_NativeFunctionPtr;

	private static nint __OutStClass_NativeFunctionPtr;

	private static nint __OutSoftClassSet_NativeFunctionPtr;

	private static nint __OutSoftClassMap_NativeFunctionPtr;

	private static nint __OutSoftClassArray_NativeFunctionPtr;

	private static nint __OutSoftClass_NativeFunctionPtr;

	private static nint __OutClassPathSet_NativeFunctionPtr;

	private static nint __OutClassPathMap_NativeFunctionPtr;

	private static nint __OutClassPathArray_NativeFunctionPtr;

	private static nint __OutClassPath_NativeFunctionPtr;

	private static nint __InSubClassSet_NativeFunctionPtr;

	private static nint __InSubClassMap_NativeFunctionPtr;

	private static nint __InSubClassArray_NativeFunctionPtr;

	private static nint __InSubClass_NativeFunctionPtr;

	private static nint __InStClassSet_NativeFunctionPtr;

	private static nint __InStClassMap_NativeFunctionPtr;

	private static nint __InStClassArray_NativeFunctionPtr;

	private static nint __InStClass_NativeFunctionPtr;

	private static nint __InSoftClassSet_NativeFunctionPtr;

	private static nint __InSoftClassMap_NativeFunctionPtr;

	private static nint __InSoftClassArray_NativeFunctionPtr;

	private static nint __InSoftClass_NativeFunctionPtr;

	private static nint __InClassPathSet_NativeFunctionPtr;

	private static nint __InClassPathMap_NativeFunctionPtr;

	private static nint __InClassPathArray_NativeFunctionPtr;

	private static nint __InClassPath_NativeFunctionPtr;

	private static nint __GetSubClassSet_NativeFunctionPtr;

	private static nint __GetSubClassMap_NativeFunctionPtr;

	private static nint __GetSubClassArray_NativeFunctionPtr;

	private static nint __GetSubClass_NativeFunctionPtr;

	private static nint __GetStClassSet_NativeFunctionPtr;

	private static nint __GetStClassMap_NativeFunctionPtr;

	private static nint __GetStClassArray_NativeFunctionPtr;

	private static nint __GetStClass_NativeFunctionPtr;

	private static nint __GetSoftClassSet_NativeFunctionPtr;

	private static nint __GetSoftClassMap_NativeFunctionPtr;

	private static nint __GetSoftClassArray_NativeFunctionPtr;

	private static nint __GetSoftClass_NativeFunctionPtr;

	private static nint __GetClassPathSet_NativeFunctionPtr;

	private static nint __GetClassPathMap_NativeFunctionPtr;

	private static nint __GetClassPathArray_NativeFunctionPtr;

	private static nint __GetClassPath_NativeFunctionPtr;

	public unsafe UClassStackOnlyPtr StClass
	{
		get
		{
			return *(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_StClass);
		}
		set
		{
			*(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_StClass) = value;
		}
	}

	public TArray<UClass> StClassArray
	{
		get
		{
			FastCheckIsValid();
			return _StClassArray ?? (_StClassArray = new TArray<UClass>(NativePtr + __PropertyOffset_StClassArray, this));
		}
		set
		{
			StClassArray.CopyAssign(value);
		}
	}

	public TSet<UClass> StClassSet
	{
		get
		{
			FastCheckIsValid();
			return _StClassSet ?? (_StClassSet = new TSet<UClass>(NativePtr + __PropertyOffset_StClassSet, this));
		}
		set
		{
			StClassSet.CopyAssign(value);
		}
	}

	public TMap<UClass, int> StClassMap
	{
		get
		{
			FastCheckIsValid();
			return _StClassMap ?? (_StClassMap = new TMap<UClass, int>(NativePtr + __PropertyOffset_StClassMap, this));
		}
		set
		{
			StClassMap.CopyAssign(value);
		}
	}

	public TSoftClassPtr<USharpherealTestSimpleClass> SoftClass
	{
		get
		{
			return new TSoftClassPtr<USharpherealTestSimpleClass>(NativePtr + __PropertyOffset_SoftClass, this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_SoftClass, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public TArray<TSoftClassPtr<USharpherealTestSimpleClass>> SoftClassArray
	{
		get
		{
			FastCheckIsValid();
			return _SoftClassArray ?? (_SoftClassArray = new TArray<TSoftClassPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SoftClassArray, this));
		}
		set
		{
			SoftClassArray.CopyAssign(value);
		}
	}

	public TSet<TSoftClassPtr<USharpherealTestSimpleClass>> SoftClassSet
	{
		get
		{
			FastCheckIsValid();
			return _SoftClassSet ?? (_SoftClassSet = new TSet<TSoftClassPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SoftClassSet, this));
		}
		set
		{
			SoftClassSet.CopyAssign(value);
		}
	}

	public TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int> SoftClassMap
	{
		get
		{
			FastCheckIsValid();
			return _SoftClassMap ?? (_SoftClassMap = new TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int>(NativePtr + __PropertyOffset_SoftClassMap, this));
		}
		set
		{
			SoftClassMap.CopyAssign(value);
		}
	}

	public unsafe TSubclassOf<USharpherealTestSimpleClass> SubClass
	{
		get
		{
			return *(TSubclassOf<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_SubClass);
		}
		set
		{
			*(TSubclassOf<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_SubClass) = value;
		}
	}

	public TArray<TSubclassOf<USharpherealTestSimpleClass>> SubClassArray
	{
		get
		{
			FastCheckIsValid();
			return _SubClassArray ?? (_SubClassArray = new TArray<TSubclassOf<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SubClassArray, this));
		}
		set
		{
			SubClassArray.CopyAssign(value);
		}
	}

	public TSet<TSubclassOf<USharpherealTestSimpleClass>> SubClassSet
	{
		get
		{
			FastCheckIsValid();
			return _SubClassSet ?? (_SubClassSet = new TSet<TSubclassOf<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SubClassSet, this));
		}
		set
		{
			SubClassSet.CopyAssign(value);
		}
	}

	public TMap<TSubclassOf<USharpherealTestSimpleClass>, int> SubClassMap
	{
		get
		{
			FastCheckIsValid();
			return _SubClassMap ?? (_SubClassMap = new TMap<TSubclassOf<USharpherealTestSimpleClass>, int>(NativePtr + __PropertyOffset_SubClassMap, this));
		}
		set
		{
			SubClassMap.CopyAssign(value);
		}
	}

	public FSoftClassPath ClassPath
	{
		get
		{
			FastCheckIsValid();
			return _ClassPath ?? (_ClassPath = new FSoftClassPath(NativePtr + __PropertyOffset_ClassPath, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftClassPath.StaticStruct(), NativePtr + __PropertyOffset_ClassPath, value.NativePtr);
		}
	}

	public TArray<FSoftClassPath> ClassPathArray
	{
		get
		{
			FastCheckIsValid();
			return _ClassPathArray ?? (_ClassPathArray = new TArray<FSoftClassPath>(NativePtr + __PropertyOffset_ClassPathArray, this));
		}
		set
		{
			ClassPathArray.CopyAssign(value);
		}
	}

	public TSet<FSoftClassPath> ClassPathSet
	{
		get
		{
			FastCheckIsValid();
			return _ClassPathSet ?? (_ClassPathSet = new TSet<FSoftClassPath>(NativePtr + __PropertyOffset_ClassPathSet, this));
		}
		set
		{
			ClassPathSet.CopyAssign(value);
		}
	}

	public TMap<FSoftClassPath, int> ClassPathMap
	{
		get
		{
			FastCheckIsValid();
			return _ClassPathMap ?? (_ClassPathMap = new TMap<FSoftClassPath, int>(NativePtr + __PropertyOffset_ClassPathMap, this));
		}
		set
		{
			ClassPathMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTestClass_UFunction_Direct_UClass()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTestClass_UFunction_Direct_UClass(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void SetSubPathString(ref TSoftClassPtr<USharpherealTestSimpleClass> ObjectPtr, string SubPathString)
	{
		__SetSubPathString_FunctionParams* ptr = (__SetSubPathString_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSubPathString_NativeFunctionPtr, ptr);
		if (ObjectPtr != null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->ObjectPtr), ObjectPtr.NativePtr);
		}
		FString.CopyFrom(&ptr->SubPathString, SubPathString);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetSubPathString_NativeFunctionPtr, ptr);
		if (ObjectPtr != null)
		{
			FSoftObjectPtr.NativeCopy(ObjectPtr.NativePtr, (nint)(&ptr->ObjectPtr));
		}
		UnrealReflectionUtils.DestroyStruct(__SetSubPathString_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSubClassSet(TSet<TSubclassOf<USharpherealTestSimpleClass>>? InSubClassSet)
	{
		__SetSubClassSet_FunctionParams* ptr = (__SetSubClassSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSubClassSet_NativeFunctionPtr, ptr);
		InSubClassSet?.CopyTo((nint)(&ptr->InSubClassSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSubClassSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSubClassSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSubClassMap(TMap<TSubclassOf<USharpherealTestSimpleClass>, int>? InSubClassMap)
	{
		__SetSubClassMap_FunctionParams* ptr = (__SetSubClassMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSubClassMap_NativeFunctionPtr, ptr);
		InSubClassMap?.CopyTo((nint)(&ptr->InSubClassMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSubClassMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSubClassMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSubClassArray(TArray<TSubclassOf<USharpherealTestSimpleClass>>? InSubClassArray)
	{
		__SetSubClassArray_FunctionParams* ptr = (__SetSubClassArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSubClassArray_NativeFunctionPtr, ptr);
		InSubClassArray?.CopyTo((nint)(&ptr->InSubClassArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSubClassArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSubClassArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSubClass(TSubclassOf<USharpherealTestSimpleClass> InSubClass)
	{
		__SetSubClass_FunctionParams* ptr = (__SetSubClass_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSubClass_NativeFunctionPtr, ptr);
		ptr->InSubClass = InSubClass;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSubClass_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetStClassSet(TSet<UClass>? InStClassSet)
	{
		__SetStClassSet_FunctionParams* ptr = (__SetStClassSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetStClassSet_NativeFunctionPtr, ptr);
		InStClassSet?.CopyTo((nint)(&ptr->InStClassSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetStClassSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetStClassSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetStClassMap(TMap<UClass, int>? InStClassMap)
	{
		__SetStClassMap_FunctionParams* ptr = (__SetStClassMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetStClassMap_NativeFunctionPtr, ptr);
		InStClassMap?.CopyTo((nint)(&ptr->InStClassMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetStClassMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetStClassMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetStClassArray(TArray<UClass>? InStClassArray)
	{
		__SetStClassArray_FunctionParams* ptr = (__SetStClassArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetStClassArray_NativeFunctionPtr, ptr);
		InStClassArray?.CopyTo((nint)(&ptr->InStClassArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetStClassArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetStClassArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetStClass(UClassStackOnlyPtr InStClass)
	{
		__SetStClass_FunctionParams* ptr = (__SetStClass_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetStClass_NativeFunctionPtr, ptr);
		ptr->InStClass = InStClass;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetStClass_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSoftClassSet(TSet<TSoftClassPtr<USharpherealTestSimpleClass>>? InSoftClassSet)
	{
		__SetSoftClassSet_FunctionParams* ptr = (__SetSoftClassSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSoftClassSet_NativeFunctionPtr, ptr);
		InSoftClassSet?.CopyTo((nint)(&ptr->InSoftClassSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSoftClassSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSoftClassSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSoftClassMap(TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int>? InSoftClassMap)
	{
		__SetSoftClassMap_FunctionParams* ptr = (__SetSoftClassMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSoftClassMap_NativeFunctionPtr, ptr);
		InSoftClassMap?.CopyTo((nint)(&ptr->InSoftClassMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSoftClassMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSoftClassMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSoftClassArray(TArray<TSoftClassPtr<USharpherealTestSimpleClass>>? InSoftClassArray)
	{
		__SetSoftClassArray_FunctionParams* ptr = (__SetSoftClassArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSoftClassArray_NativeFunctionPtr, ptr);
		InSoftClassArray?.CopyTo((nint)(&ptr->InSoftClassArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSoftClassArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSoftClassArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSoftClass(TSoftClassPtr<USharpherealTestSimpleClass> InSoftClass)
	{
		__SetSoftClass_FunctionParams* ptr = (__SetSoftClass_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSoftClass_NativeFunctionPtr, ptr);
		if (InSoftClass != null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->InSoftClass), InSoftClass.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSoftClass_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSoftClass_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetClassPathSet(TSet<FSoftClassPath>? InClassPathSet)
	{
		__SetClassPathSet_FunctionParams* ptr = (__SetClassPathSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetClassPathSet_NativeFunctionPtr, ptr);
		InClassPathSet?.CopyTo((nint)(&ptr->InClassPathSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetClassPathSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetClassPathSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetClassPathMap(TMap<FSoftClassPath, int>? InClassPathMap)
	{
		__SetClassPathMap_FunctionParams* ptr = (__SetClassPathMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetClassPathMap_NativeFunctionPtr, ptr);
		InClassPathMap?.CopyTo((nint)(&ptr->InClassPathMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetClassPathMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetClassPathMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetClassPathArray(TArray<FSoftClassPath>? InClassPathArray)
	{
		__SetClassPathArray_FunctionParams* ptr = (__SetClassPathArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetClassPathArray_NativeFunctionPtr, ptr);
		InClassPathArray?.CopyTo((nint)(&ptr->InClassPathArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetClassPathArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetClassPathArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetClassPath(FSoftClassPath? InClassPath)
	{
		__SetClassPath_FunctionParams* ptr = (__SetClassPath_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetClassPath_NativeFunctionPtr, ptr);
		if (InClassPath != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftClassPath.StaticStruct(), (nint)(&ptr->InClassPath), InClassPath.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetClassPath_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetClassPath_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSubClassSet(ref TSet<TSubclassOf<USharpherealTestSimpleClass>>? OutSubClassSet)
	{
		__OutSubClassSet_FunctionParams* ptr = (__OutSubClassSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSubClassSet_NativeFunctionPtr, ptr);
		TSet<TSubclassOf<USharpherealTestSimpleClass>>? obj = OutSubClassSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSubClassSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSubClassSet_NativeFunctionPtr, ptr);
		OutSubClassSet?.MoveAssign((nint)(&ptr->OutSubClassSet));
		UnrealReflectionUtils.DestroyStruct(__OutSubClassSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSubClassMap(ref TMap<TSubclassOf<USharpherealTestSimpleClass>, int>? OutSubClassMap)
	{
		__OutSubClassMap_FunctionParams* ptr = (__OutSubClassMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSubClassMap_NativeFunctionPtr, ptr);
		TMap<TSubclassOf<USharpherealTestSimpleClass>, int>? obj = OutSubClassMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSubClassMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSubClassMap_NativeFunctionPtr, ptr);
		OutSubClassMap?.MoveAssign((nint)(&ptr->OutSubClassMap));
		UnrealReflectionUtils.DestroyStruct(__OutSubClassMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSubClassArray(ref TArray<TSubclassOf<USharpherealTestSimpleClass>>? OutSubClassArray)
	{
		__OutSubClassArray_FunctionParams* ptr = (__OutSubClassArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSubClassArray_NativeFunctionPtr, ptr);
		TArray<TSubclassOf<USharpherealTestSimpleClass>>? obj = OutSubClassArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSubClassArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSubClassArray_NativeFunctionPtr, ptr);
		OutSubClassArray?.MoveAssign((nint)(&ptr->OutSubClassArray));
		UnrealReflectionUtils.DestroyStruct(__OutSubClassArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSubClass(ref TSubclassOf<USharpherealTestSimpleClass> OutSubClass)
	{
		__OutSubClass_FunctionParams* ptr = (__OutSubClass_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSubClass_NativeFunctionPtr, ptr);
		ptr->OutSubClass = OutSubClass;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSubClass_NativeFunctionPtr, ptr);
		OutSubClass = ptr->OutSubClass;
	}

	[SkipLocalsInit]
	public unsafe void OutStClassSet(ref TSet<UClass>? OutStClassSet)
	{
		__OutStClassSet_FunctionParams* ptr = (__OutStClassSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutStClassSet_NativeFunctionPtr, ptr);
		TSet<UClass>? obj = OutStClassSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutStClassSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutStClassSet_NativeFunctionPtr, ptr);
		OutStClassSet?.MoveAssign((nint)(&ptr->OutStClassSet));
		UnrealReflectionUtils.DestroyStruct(__OutStClassSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutStClassMap(ref TMap<UClass, int>? OutStClassMap)
	{
		__OutStClassMap_FunctionParams* ptr = (__OutStClassMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutStClassMap_NativeFunctionPtr, ptr);
		TMap<UClass, int>? obj = OutStClassMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutStClassMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutStClassMap_NativeFunctionPtr, ptr);
		OutStClassMap?.MoveAssign((nint)(&ptr->OutStClassMap));
		UnrealReflectionUtils.DestroyStruct(__OutStClassMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutStClassArray(ref TArray<UClass>? OutStClassArray)
	{
		__OutStClassArray_FunctionParams* ptr = (__OutStClassArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutStClassArray_NativeFunctionPtr, ptr);
		TArray<UClass>? obj = OutStClassArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutStClassArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutStClassArray_NativeFunctionPtr, ptr);
		OutStClassArray?.MoveAssign((nint)(&ptr->OutStClassArray));
		UnrealReflectionUtils.DestroyStruct(__OutStClassArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutStClass(ref UClassStackOnlyPtr OutStClass)
	{
		__OutStClass_FunctionParams* ptr = (__OutStClass_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutStClass_NativeFunctionPtr, ptr);
		ptr->OutStClass = OutStClass;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutStClass_NativeFunctionPtr, ptr);
		OutStClass = ptr->OutStClass;
	}

	[SkipLocalsInit]
	public unsafe void OutSoftClassSet(ref TSet<TSoftClassPtr<USharpherealTestSimpleClass>>? OutSoftClassSet)
	{
		__OutSoftClassSet_FunctionParams* ptr = (__OutSoftClassSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSoftClassSet_NativeFunctionPtr, ptr);
		TSet<TSoftClassPtr<USharpherealTestSimpleClass>>? obj = OutSoftClassSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSoftClassSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSoftClassSet_NativeFunctionPtr, ptr);
		OutSoftClassSet?.MoveAssign((nint)(&ptr->OutSoftClassSet));
		UnrealReflectionUtils.DestroyStruct(__OutSoftClassSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSoftClassMap(ref TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int>? OutSoftClassMap)
	{
		__OutSoftClassMap_FunctionParams* ptr = (__OutSoftClassMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSoftClassMap_NativeFunctionPtr, ptr);
		TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int>? obj = OutSoftClassMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSoftClassMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSoftClassMap_NativeFunctionPtr, ptr);
		OutSoftClassMap?.MoveAssign((nint)(&ptr->OutSoftClassMap));
		UnrealReflectionUtils.DestroyStruct(__OutSoftClassMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSoftClassArray(ref TArray<TSoftClassPtr<USharpherealTestSimpleClass>>? OutSoftClassArray)
	{
		__OutSoftClassArray_FunctionParams* ptr = (__OutSoftClassArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSoftClassArray_NativeFunctionPtr, ptr);
		TArray<TSoftClassPtr<USharpherealTestSimpleClass>>? obj = OutSoftClassArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSoftClassArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSoftClassArray_NativeFunctionPtr, ptr);
		OutSoftClassArray?.MoveAssign((nint)(&ptr->OutSoftClassArray));
		UnrealReflectionUtils.DestroyStruct(__OutSoftClassArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSoftClass(ref TSoftClassPtr<USharpherealTestSimpleClass> OutSoftClass)
	{
		__OutSoftClass_FunctionParams* ptr = (__OutSoftClass_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSoftClass_NativeFunctionPtr, ptr);
		if (OutSoftClass != null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->OutSoftClass), OutSoftClass.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSoftClass_NativeFunctionPtr, ptr);
		if (OutSoftClass != null)
		{
			FSoftObjectPtr.NativeCopy(OutSoftClass.NativePtr, (nint)(&ptr->OutSoftClass));
		}
		UnrealReflectionUtils.DestroyStruct(__OutSoftClass_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutClassPathSet(ref TSet<FSoftClassPath>? OutClassPathSet)
	{
		__OutClassPathSet_FunctionParams* ptr = (__OutClassPathSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutClassPathSet_NativeFunctionPtr, ptr);
		TSet<FSoftClassPath>? obj = OutClassPathSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutClassPathSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutClassPathSet_NativeFunctionPtr, ptr);
		OutClassPathSet?.MoveAssign((nint)(&ptr->OutClassPathSet));
		UnrealReflectionUtils.DestroyStruct(__OutClassPathSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutClassPathMap(ref TMap<FSoftClassPath, int>? OutClassPathMap)
	{
		__OutClassPathMap_FunctionParams* ptr = (__OutClassPathMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutClassPathMap_NativeFunctionPtr, ptr);
		TMap<FSoftClassPath, int>? obj = OutClassPathMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutClassPathMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutClassPathMap_NativeFunctionPtr, ptr);
		OutClassPathMap?.MoveAssign((nint)(&ptr->OutClassPathMap));
		UnrealReflectionUtils.DestroyStruct(__OutClassPathMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutClassPathArray(ref TArray<FSoftClassPath>? OutClassPathArray)
	{
		__OutClassPathArray_FunctionParams* ptr = (__OutClassPathArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutClassPathArray_NativeFunctionPtr, ptr);
		TArray<FSoftClassPath>? obj = OutClassPathArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutClassPathArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutClassPathArray_NativeFunctionPtr, ptr);
		OutClassPathArray?.MoveAssign((nint)(&ptr->OutClassPathArray));
		UnrealReflectionUtils.DestroyStruct(__OutClassPathArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutClassPath(ref FSoftClassPath? OutClassPath)
	{
		__OutClassPath_FunctionParams* ptr = (__OutClassPath_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutClassPath_NativeFunctionPtr, ptr);
		if (OutClassPath != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftClassPath.StaticStruct(), (nint)(&ptr->OutClassPath), OutClassPath.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutClassPath_NativeFunctionPtr, ptr);
		if (OutClassPath != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftClassPath.StaticStruct(), OutClassPath.NativePtr, (nint)(&ptr->OutClassPath));
		}
		UnrealReflectionUtils.DestroyStruct(__OutClassPath_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSubClassSet(in TSet<TSubclassOf<USharpherealTestSimpleClass>>? InSubClassSet)
	{
		__InSubClassSet_FunctionParams* ptr = (__InSubClassSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSubClassSet_NativeFunctionPtr, ptr);
		TSet<TSubclassOf<USharpherealTestSimpleClass>>? obj = InSubClassSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSubClassSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSubClassSet_NativeFunctionPtr, ptr);
		InSubClassSet?.MoveAssign((nint)(&ptr->InSubClassSet));
		UnrealReflectionUtils.DestroyStruct(__InSubClassSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSubClassMap(in TMap<TSubclassOf<USharpherealTestSimpleClass>, int>? InSubClassMap)
	{
		__InSubClassMap_FunctionParams* ptr = (__InSubClassMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSubClassMap_NativeFunctionPtr, ptr);
		TMap<TSubclassOf<USharpherealTestSimpleClass>, int>? obj = InSubClassMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSubClassMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSubClassMap_NativeFunctionPtr, ptr);
		InSubClassMap?.MoveAssign((nint)(&ptr->InSubClassMap));
		UnrealReflectionUtils.DestroyStruct(__InSubClassMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSubClassArray(in TArray<TSubclassOf<USharpherealTestSimpleClass>>? InSubClassArray)
	{
		__InSubClassArray_FunctionParams* ptr = (__InSubClassArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSubClassArray_NativeFunctionPtr, ptr);
		TArray<TSubclassOf<USharpherealTestSimpleClass>>? obj = InSubClassArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSubClassArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSubClassArray_NativeFunctionPtr, ptr);
		InSubClassArray?.MoveAssign((nint)(&ptr->InSubClassArray));
		UnrealReflectionUtils.DestroyStruct(__InSubClassArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSubClass(in TSubclassOf<USharpherealTestSimpleClass> InSubClass)
	{
		__InSubClass_FunctionParams* ptr = (__InSubClass_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSubClass_NativeFunctionPtr, ptr);
		ptr->InSubClass = InSubClass;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSubClass_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InStClassSet(in TSet<UClass>? InStClassSet)
	{
		__InStClassSet_FunctionParams* ptr = (__InStClassSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InStClassSet_NativeFunctionPtr, ptr);
		TSet<UClass>? obj = InStClassSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InStClassSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InStClassSet_NativeFunctionPtr, ptr);
		InStClassSet?.MoveAssign((nint)(&ptr->InStClassSet));
		UnrealReflectionUtils.DestroyStruct(__InStClassSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InStClassMap(in TMap<UClass, int>? InStClassMap)
	{
		__InStClassMap_FunctionParams* ptr = (__InStClassMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InStClassMap_NativeFunctionPtr, ptr);
		TMap<UClass, int>? obj = InStClassMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InStClassMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InStClassMap_NativeFunctionPtr, ptr);
		InStClassMap?.MoveAssign((nint)(&ptr->InStClassMap));
		UnrealReflectionUtils.DestroyStruct(__InStClassMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InStClassArray(in TArray<UClass>? InStClassArray)
	{
		__InStClassArray_FunctionParams* ptr = (__InStClassArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InStClassArray_NativeFunctionPtr, ptr);
		TArray<UClass>? obj = InStClassArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InStClassArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InStClassArray_NativeFunctionPtr, ptr);
		InStClassArray?.MoveAssign((nint)(&ptr->InStClassArray));
		UnrealReflectionUtils.DestroyStruct(__InStClassArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InStClass(in UClassStackOnlyPtr InStClass)
	{
		__InStClass_FunctionParams* ptr = (__InStClass_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InStClass_NativeFunctionPtr, ptr);
		ptr->InStClass = InStClass;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InStClass_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSoftClassSet(in TSet<TSoftClassPtr<USharpherealTestSimpleClass>>? InSoftClassSet)
	{
		__InSoftClassSet_FunctionParams* ptr = (__InSoftClassSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSoftClassSet_NativeFunctionPtr, ptr);
		TSet<TSoftClassPtr<USharpherealTestSimpleClass>>? obj = InSoftClassSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSoftClassSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSoftClassSet_NativeFunctionPtr, ptr);
		InSoftClassSet?.MoveAssign((nint)(&ptr->InSoftClassSet));
		UnrealReflectionUtils.DestroyStruct(__InSoftClassSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSoftClassMap(in TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int>? InSoftClassMap)
	{
		__InSoftClassMap_FunctionParams* ptr = (__InSoftClassMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSoftClassMap_NativeFunctionPtr, ptr);
		TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int>? obj = InSoftClassMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSoftClassMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSoftClassMap_NativeFunctionPtr, ptr);
		InSoftClassMap?.MoveAssign((nint)(&ptr->InSoftClassMap));
		UnrealReflectionUtils.DestroyStruct(__InSoftClassMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSoftClassArray(in TArray<TSoftClassPtr<USharpherealTestSimpleClass>>? InSoftClassArray)
	{
		__InSoftClassArray_FunctionParams* ptr = (__InSoftClassArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSoftClassArray_NativeFunctionPtr, ptr);
		TArray<TSoftClassPtr<USharpherealTestSimpleClass>>? obj = InSoftClassArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSoftClassArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSoftClassArray_NativeFunctionPtr, ptr);
		InSoftClassArray?.MoveAssign((nint)(&ptr->InSoftClassArray));
		UnrealReflectionUtils.DestroyStruct(__InSoftClassArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSoftClass(in TSoftClassPtr<USharpherealTestSimpleClass> InSoftClass)
	{
		__InSoftClass_FunctionParams* ptr = (__InSoftClass_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSoftClass_NativeFunctionPtr, ptr);
		if (InSoftClass != null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->InSoftClass), InSoftClass.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSoftClass_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__InSoftClass_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InClassPathSet(in TSet<FSoftClassPath>? InClassPathSet)
	{
		__InClassPathSet_FunctionParams* ptr = (__InClassPathSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InClassPathSet_NativeFunctionPtr, ptr);
		TSet<FSoftClassPath>? obj = InClassPathSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InClassPathSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InClassPathSet_NativeFunctionPtr, ptr);
		InClassPathSet?.MoveAssign((nint)(&ptr->InClassPathSet));
		UnrealReflectionUtils.DestroyStruct(__InClassPathSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InClassPathMap(in TMap<FSoftClassPath, int>? InClassPathMap)
	{
		__InClassPathMap_FunctionParams* ptr = (__InClassPathMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InClassPathMap_NativeFunctionPtr, ptr);
		TMap<FSoftClassPath, int>? obj = InClassPathMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InClassPathMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InClassPathMap_NativeFunctionPtr, ptr);
		InClassPathMap?.MoveAssign((nint)(&ptr->InClassPathMap));
		UnrealReflectionUtils.DestroyStruct(__InClassPathMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InClassPathArray(in TArray<FSoftClassPath>? InClassPathArray)
	{
		__InClassPathArray_FunctionParams* ptr = (__InClassPathArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InClassPathArray_NativeFunctionPtr, ptr);
		TArray<FSoftClassPath>? obj = InClassPathArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InClassPathArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InClassPathArray_NativeFunctionPtr, ptr);
		InClassPathArray?.MoveAssign((nint)(&ptr->InClassPathArray));
		UnrealReflectionUtils.DestroyStruct(__InClassPathArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InClassPath(in FSoftClassPath? InClassPath)
	{
		__InClassPath_FunctionParams* ptr = (__InClassPath_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InClassPath_NativeFunctionPtr, ptr);
		if (InClassPath != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftClassPath.StaticStruct(), (nint)(&ptr->InClassPath), InClassPath.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InClassPath_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__InClassPath_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe TSet<TSubclassOf<USharpherealTestSimpleClass>> GetSubClassSet()
	{
		__GetSubClassSet_FunctionParams* ptr = (__GetSubClassSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSubClassSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSubClassSet_NativeFunctionPtr, ptr);
		TSet<TSubclassOf<USharpherealTestSimpleClass>> result = new TSet<TSubclassOf<USharpherealTestSimpleClass>>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSubClassSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<TSubclassOf<USharpherealTestSimpleClass>, int> GetSubClassMap()
	{
		__GetSubClassMap_FunctionParams* ptr = (__GetSubClassMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSubClassMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSubClassMap_NativeFunctionPtr, ptr);
		TMap<TSubclassOf<USharpherealTestSimpleClass>, int> result = new TMap<TSubclassOf<USharpherealTestSimpleClass>, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSubClassMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<TSubclassOf<USharpherealTestSimpleClass>> GetSubClassArray()
	{
		__GetSubClassArray_FunctionParams* ptr = (__GetSubClassArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSubClassArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSubClassArray_NativeFunctionPtr, ptr);
		TArray<TSubclassOf<USharpherealTestSimpleClass>> result = new TArray<TSubclassOf<USharpherealTestSimpleClass>>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSubClassArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TSubclassOf<USharpherealTestSimpleClass> GetSubClass()
	{
		__GetSubClass_FunctionParams* ptr = (__GetSubClass_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSubClass_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSubClass_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe TSet<UClass> GetStClassSet()
	{
		__GetStClassSet_FunctionParams* ptr = (__GetStClassSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStClassSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStClassSet_NativeFunctionPtr, ptr);
		TSet<UClass> result = new TSet<UClass>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetStClassSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<UClass, int> GetStClassMap()
	{
		__GetStClassMap_FunctionParams* ptr = (__GetStClassMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStClassMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStClassMap_NativeFunctionPtr, ptr);
		TMap<UClass, int> result = new TMap<UClass, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetStClassMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<UClass> GetStClassArray()
	{
		__GetStClassArray_FunctionParams* ptr = (__GetStClassArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStClassArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStClassArray_NativeFunctionPtr, ptr);
		TArray<UClass> result = new TArray<UClass>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetStClassArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe UClassStackOnlyPtr GetStClass()
	{
		__GetStClass_FunctionParams* ptr = (__GetStClass_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStClass_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStClass_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe TSet<TSoftClassPtr<USharpherealTestSimpleClass>> GetSoftClassSet()
	{
		__GetSoftClassSet_FunctionParams* ptr = (__GetSoftClassSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSoftClassSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSoftClassSet_NativeFunctionPtr, ptr);
		TSet<TSoftClassPtr<USharpherealTestSimpleClass>> result = new TSet<TSoftClassPtr<USharpherealTestSimpleClass>>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSoftClassSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int> GetSoftClassMap()
	{
		__GetSoftClassMap_FunctionParams* ptr = (__GetSoftClassMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSoftClassMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSoftClassMap_NativeFunctionPtr, ptr);
		TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int> result = new TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSoftClassMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<TSoftClassPtr<USharpherealTestSimpleClass>> GetSoftClassArray()
	{
		__GetSoftClassArray_FunctionParams* ptr = (__GetSoftClassArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSoftClassArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSoftClassArray_NativeFunctionPtr, ptr);
		TArray<TSoftClassPtr<USharpherealTestSimpleClass>> result = new TArray<TSoftClassPtr<USharpherealTestSimpleClass>>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSoftClassArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TSoftClassPtr<USharpherealTestSimpleClass> GetSoftClass()
	{
		__GetSoftClass_FunctionParams* ptr = (__GetSoftClass_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSoftClass_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSoftClass_NativeFunctionPtr, ptr);
		TSoftClassPtr<USharpherealTestSimpleClass> result = new TSoftClassPtr<USharpherealTestSimpleClass>((nint)(&ptr->__Result));
		UnrealReflectionUtils.DestroyStruct(__GetSoftClass_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TSet<FSoftClassPath> GetClassPathSet()
	{
		__GetClassPathSet_FunctionParams* ptr = (__GetClassPathSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetClassPathSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetClassPathSet_NativeFunctionPtr, ptr);
		TSet<FSoftClassPath> result = new TSet<FSoftClassPath>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetClassPathSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<FSoftClassPath, int> GetClassPathMap()
	{
		__GetClassPathMap_FunctionParams* ptr = (__GetClassPathMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetClassPathMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetClassPathMap_NativeFunctionPtr, ptr);
		TMap<FSoftClassPath, int> result = new TMap<FSoftClassPath, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetClassPathMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<FSoftClassPath> GetClassPathArray()
	{
		__GetClassPathArray_FunctionParams* ptr = (__GetClassPathArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetClassPathArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetClassPathArray_NativeFunctionPtr, ptr);
		TArray<FSoftClassPath> result = new TArray<FSoftClassPath>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetClassPathArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe FSoftClassPath GetClassPath()
	{
		__GetClassPath_FunctionParams* ptr = (__GetClassPath_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetClassPath_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetClassPath_NativeFunctionPtr, ptr);
		FSoftClassPath result = new FSoftClassPath((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetClassPath_NativeFunctionPtr, ptr);
		return result;
	}

	static UTestClass_UFunction_Direct_UClass()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SharpherealTest.TestClass_UFunction_Direct_UClass");
	}

	protected UTestClass_UFunction_Direct_UClass(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
