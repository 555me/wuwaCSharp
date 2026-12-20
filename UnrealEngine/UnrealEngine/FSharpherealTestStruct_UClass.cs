#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestStruct_UClass")]
[UnrealStructLayout(1000, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 1000)]
public class FSharpherealTestStruct_UClass : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestStruct_UClass";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_DiffKey;

	internal static int __PropertyOffset_Class;

	internal static int __PropertyOffset_SoftClass;

	internal static int __PropertyOffset_SubClass;

	internal static int __PropertyOffset_ClassPath;

	private FSoftClassPath? _ClassPath;

	internal static int __PropertyOffset_ClassArray;

	private TArray<UClass>? _ClassArray;

	internal static int __PropertyOffset_SoftClassArray;

	private TArray<TSoftClassPtr<USharpherealTestSimpleClass>>? _SoftClassArray;

	internal static int __PropertyOffset_SubClassArray;

	private TArray<TSubclassOf<USharpherealTestSimpleClass>>? _SubClassArray;

	internal static int __PropertyOffset_ClassPathArray;

	private TArray<FSoftClassPath>? _ClassPathArray;

	internal static int __PropertyOffset_ClassFixedArray;

	private TFixedArray<UClass>? _ClassFixedArray;

	internal static int __PropertyOffset_SoftClassFixedArray;

	private TFixedArray<TSoftClassPtr<USharpherealTestSimpleClass>>? _SoftClassFixedArray;

	internal static int __PropertyOffset_SubClassFixedArray;

	private TFixedArray<TSubclassOf<USharpherealTestSimpleClass>>? _SubClassFixedArray;

	internal static int __PropertyOffset_ClassPathFixedArray;

	private TFixedArray<FSoftClassPath>? _ClassPathFixedArray;

	internal static int __PropertyOffset_ClassSet;

	private TSet<UClass>? _ClassSet;

	internal static int __PropertyOffset_SoftClassSet;

	private TSet<TSoftClassPtr<USharpherealTestSimpleClass>>? _SoftClassSet;

	internal static int __PropertyOffset_SubClassSet;

	private TSet<TSubclassOf<USharpherealTestSimpleClass>>? _SubClassSet;

	internal static int __PropertyOffset_ClassPathSet;

	private TSet<FSoftClassPath>? _ClassPathSet;

	internal static int __PropertyOffset_ClassMap;

	private TMap<UClass, int>? _ClassMap;

	internal static int __PropertyOffset_SoftClassMap;

	private TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int>? _SoftClassMap;

	internal static int __PropertyOffset_SubClassMap;

	private TMap<TSubclassOf<USharpherealTestSimpleClass>, int>? _SubClassMap;

	internal static int __PropertyOffset_ClassPathMap;

	private TMap<FSoftClassPath, int>? _ClassPathMap;

	public unsafe int DiffKey
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DiffKey);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DiffKey) = value;
		}
	}

	public unsafe UClassStackOnlyPtr Class
	{
		get
		{
			return *(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_Class);
		}
		set
		{
			*(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_Class) = value;
		}
	}

	public TSoftClassPtr<USharpherealTestSimpleClass> SoftClass
	{
		get
		{
			return new TSoftClassPtr<USharpherealTestSimpleClass>(NativePtr + __PropertyOffset_SoftClass, MemoryOwner ?? this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_SoftClass, value?.NativePtr ?? IntPtr.Zero);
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

	public FSoftClassPath ClassPath
	{
		get
		{
			FastCheckIsValid();
			return _ClassPath ?? (_ClassPath = new FSoftClassPath(NativePtr + __PropertyOffset_ClassPath, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftClassPath.StaticStruct(), NativePtr + __PropertyOffset_ClassPath, value.NativePtr);
		}
	}

	public TArray<UClass> ClassArray
	{
		get
		{
			FastCheckIsValid();
			return _ClassArray ?? (_ClassArray = new TArray<UClass>(NativePtr + __PropertyOffset_ClassArray, MemoryOwner ?? this));
		}
		set
		{
			ClassArray.CopyAssign(value);
		}
	}

	public TArray<TSoftClassPtr<USharpherealTestSimpleClass>> SoftClassArray
	{
		get
		{
			FastCheckIsValid();
			return _SoftClassArray ?? (_SoftClassArray = new TArray<TSoftClassPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SoftClassArray, MemoryOwner ?? this));
		}
		set
		{
			SoftClassArray.CopyAssign(value);
		}
	}

	public TArray<TSubclassOf<USharpherealTestSimpleClass>> SubClassArray
	{
		get
		{
			FastCheckIsValid();
			return _SubClassArray ?? (_SubClassArray = new TArray<TSubclassOf<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SubClassArray, MemoryOwner ?? this));
		}
		set
		{
			SubClassArray.CopyAssign(value);
		}
	}

	public TArray<FSoftClassPath> ClassPathArray
	{
		get
		{
			FastCheckIsValid();
			return _ClassPathArray ?? (_ClassPathArray = new TArray<FSoftClassPath>(NativePtr + __PropertyOffset_ClassPathArray, MemoryOwner ?? this));
		}
		set
		{
			ClassPathArray.CopyAssign(value);
		}
	}

	public TFixedArray<UClass> ClassFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _ClassFixedArray ?? (_ClassFixedArray = new TFixedArray<UClass>(NativePtr + __PropertyOffset_ClassFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			ClassFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<TSoftClassPtr<USharpherealTestSimpleClass>> SoftClassFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _SoftClassFixedArray ?? (_SoftClassFixedArray = new TFixedArray<TSoftClassPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SoftClassFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			SoftClassFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<TSubclassOf<USharpherealTestSimpleClass>> SubClassFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _SubClassFixedArray ?? (_SubClassFixedArray = new TFixedArray<TSubclassOf<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SubClassFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			SubClassFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<FSoftClassPath> ClassPathFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _ClassPathFixedArray ?? (_ClassPathFixedArray = new TFixedArray<FSoftClassPath>(NativePtr + __PropertyOffset_ClassPathFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			ClassPathFixedArray.CopyAssign(value);
		}
	}

	public TSet<UClass> ClassSet
	{
		get
		{
			FastCheckIsValid();
			return _ClassSet ?? (_ClassSet = new TSet<UClass>(NativePtr + __PropertyOffset_ClassSet, MemoryOwner ?? this));
		}
		set
		{
			ClassSet.CopyAssign(value);
		}
	}

	public TSet<TSoftClassPtr<USharpherealTestSimpleClass>> SoftClassSet
	{
		get
		{
			FastCheckIsValid();
			return _SoftClassSet ?? (_SoftClassSet = new TSet<TSoftClassPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SoftClassSet, MemoryOwner ?? this));
		}
		set
		{
			SoftClassSet.CopyAssign(value);
		}
	}

	public TSet<TSubclassOf<USharpherealTestSimpleClass>> SubClassSet
	{
		get
		{
			FastCheckIsValid();
			return _SubClassSet ?? (_SubClassSet = new TSet<TSubclassOf<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SubClassSet, MemoryOwner ?? this));
		}
		set
		{
			SubClassSet.CopyAssign(value);
		}
	}

	public TSet<FSoftClassPath> ClassPathSet
	{
		get
		{
			FastCheckIsValid();
			return _ClassPathSet ?? (_ClassPathSet = new TSet<FSoftClassPath>(NativePtr + __PropertyOffset_ClassPathSet, MemoryOwner ?? this));
		}
		set
		{
			ClassPathSet.CopyAssign(value);
		}
	}

	public TMap<UClass, int> ClassMap
	{
		get
		{
			FastCheckIsValid();
			return _ClassMap ?? (_ClassMap = new TMap<UClass, int>(NativePtr + __PropertyOffset_ClassMap, MemoryOwner ?? this));
		}
		set
		{
			ClassMap.CopyAssign(value);
		}
	}

	public TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int> SoftClassMap
	{
		get
		{
			FastCheckIsValid();
			return _SoftClassMap ?? (_SoftClassMap = new TMap<TSoftClassPtr<USharpherealTestSimpleClass>, int>(NativePtr + __PropertyOffset_SoftClassMap, MemoryOwner ?? this));
		}
		set
		{
			SoftClassMap.CopyAssign(value);
		}
	}

	public TMap<TSubclassOf<USharpherealTestSimpleClass>, int> SubClassMap
	{
		get
		{
			FastCheckIsValid();
			return _SubClassMap ?? (_SubClassMap = new TMap<TSubclassOf<USharpherealTestSimpleClass>, int>(NativePtr + __PropertyOffset_SubClassMap, MemoryOwner ?? this));
		}
		set
		{
			SubClassMap.CopyAssign(value);
		}
	}

	public TMap<FSoftClassPath, int> ClassPathMap
	{
		get
		{
			FastCheckIsValid();
			return _ClassPathMap ?? (_ClassPathMap = new TMap<FSoftClassPath, int>(NativePtr + __PropertyOffset_ClassPathMap, MemoryOwner ?? this));
		}
		set
		{
			ClassPathMap.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SharpherealTest.SharpherealTestStruct_UClass", ref _ScriptStructPtr);
	}

	public FSharpherealTestStruct_UClass()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealTestStruct_UClass(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealTestStruct_UClass(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealTestStruct_UClass(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealTestStruct_UClass(Pointer, MemoryOwner);
	}
}
