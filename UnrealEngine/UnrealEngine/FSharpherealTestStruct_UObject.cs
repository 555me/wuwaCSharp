#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestStruct_UObject")]
[UnrealStructLayout(1456, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 1456)]
public class FSharpherealTestStruct_UObject : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestStruct_UObject";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Object;

	internal static int __PropertyOffset_SimpleObject;

	internal static int __PropertyOffset_WeakObject;

	internal static int __PropertyOffset_SoftObject;

	internal static int __PropertyOffset_LazyObject;

	internal static int __PropertyOffset_ObjectPath;

	private FSoftObjectPath? _ObjectPath;

	internal static int __PropertyOffset_ObjectArray;

	private TArray<UObject>? _ObjectArray;

	internal static int __PropertyOffset_SimpleObjectArray;

	private TArray<USharpherealTestSimpleClass>? _SimpleObjectArray;

	internal static int __PropertyOffset_WeakObjectArray;

	private TArray<TWeakObjectPtr<USharpherealTestSimpleClass>>? _WeakObjectArray;

	internal static int __PropertyOffset_SoftObjectArray;

	private TArray<TSoftObjectPtr<USharpherealTestSimpleClass>>? _SoftObjectArray;

	internal static int __PropertyOffset_LazyObjectArray;

	private TArray<TLazyObjectPtr<USharpherealTestSimpleClass>>? _LazyObjectArray;

	internal static int __PropertyOffset_ObjectPathArray;

	private TArray<FSoftObjectPath>? _ObjectPathArray;

	internal static int __PropertyOffset_ObjectFixedArray;

	private TFixedArray<UObject>? _ObjectFixedArray;

	internal static int __PropertyOffset_SimpleObjectFixedArray;

	private TFixedArray<USharpherealTestSimpleClass>? _SimpleObjectFixedArray;

	internal static int __PropertyOffset_WeakObjectFixedArray;

	private TFixedArray<TWeakObjectPtr<USharpherealTestSimpleClass>>? _WeakObjectFixedArray;

	internal static int __PropertyOffset_SoftObjectFixedArray;

	private TFixedArray<TSoftObjectPtr<USharpherealTestSimpleClass>>? _SoftObjectFixedArray;

	internal static int __PropertyOffset_LazyObjectFixedArray;

	private TFixedArray<TLazyObjectPtr<USharpherealTestSimpleClass>>? _LazyObjectFixedArray;

	internal static int __PropertyOffset_ObjectPathFixedArray;

	private TFixedArray<FSoftObjectPath>? _ObjectPathFixedArray;

	internal static int __PropertyOffset_ObjectSet;

	private TSet<UObject>? _ObjectSet;

	internal static int __PropertyOffset_SimpleObjectSet;

	private TSet<USharpherealTestSimpleClass>? _SimpleObjectSet;

	internal static int __PropertyOffset_WeakObjectSet;

	private TSet<TWeakObjectPtr<USharpherealTestSimpleClass>>? _WeakObjectSet;

	internal static int __PropertyOffset_SoftObjectSet;

	private TSet<TSoftObjectPtr<USharpherealTestSimpleClass>>? _SoftObjectSet;

	internal static int __PropertyOffset_LazyObjectSet;

	private TSet<TLazyObjectPtr<USharpherealTestSimpleClass>>? _LazyObjectSet;

	internal static int __PropertyOffset_ObjectPathSet;

	private TSet<FSoftObjectPath>? _ObjectPathSet;

	internal static int __PropertyOffset_ObjectMap;

	private TMap<UObject, int>? _ObjectMap;

	internal static int __PropertyOffset_SimpleObjectMap;

	private TMap<USharpherealTestSimpleClass, int>? _SimpleObjectMap;

	internal static int __PropertyOffset_WeakObjectMap;

	private TMap<TWeakObjectPtr<USharpherealTestSimpleClass>, int>? _WeakObjectMap;

	internal static int __PropertyOffset_SoftObjectMap;

	private TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int>? _SoftObjectMap;

	internal static int __PropertyOffset_LazyObjectMap;

	private TMap<TLazyObjectPtr<USharpherealTestSimpleClass>, int>? _LazyObjectMap;

	internal static int __PropertyOffset_ObjectPathMap;

	private TMap<FSoftObjectPath, int>? _ObjectPathMap;

	public unsafe UObject? Object
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_Object));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Object), value);
		}
	}

	public unsafe USharpherealTestSimpleClass? SimpleObject
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USharpherealTestSimpleClass>((void**)(NativePtr + __PropertyOffset_SimpleObject));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SimpleObject), value);
		}
	}

	public unsafe TWeakObjectPtr<USharpherealTestSimpleClass> WeakObject
	{
		get
		{
			return *(TWeakObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_WeakObject);
		}
		set
		{
			*(TWeakObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_WeakObject) = value;
		}
	}

	public TSoftObjectPtr<USharpherealTestSimpleClass> SoftObject
	{
		get
		{
			return new TSoftObjectPtr<USharpherealTestSimpleClass>(NativePtr + __PropertyOffset_SoftObject, MemoryOwner ?? this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_SoftObject, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public unsafe TLazyObjectPtr<USharpherealTestSimpleClass> LazyObject
	{
		get
		{
			return *(TLazyObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_LazyObject);
		}
		set
		{
			*(TLazyObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_LazyObject) = value;
		}
	}

	public FSoftObjectPath ObjectPath
	{
		get
		{
			FastCheckIsValid();
			return _ObjectPath ?? (_ObjectPath = new FSoftObjectPath(NativePtr + __PropertyOffset_ObjectPath, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), NativePtr + __PropertyOffset_ObjectPath, value.NativePtr);
		}
	}

	public TArray<UObject> ObjectArray
	{
		get
		{
			FastCheckIsValid();
			return _ObjectArray ?? (_ObjectArray = new TArray<UObject>(NativePtr + __PropertyOffset_ObjectArray, MemoryOwner ?? this));
		}
		set
		{
			ObjectArray.CopyAssign(value);
		}
	}

	public TArray<USharpherealTestSimpleClass> SimpleObjectArray
	{
		get
		{
			FastCheckIsValid();
			return _SimpleObjectArray ?? (_SimpleObjectArray = new TArray<USharpherealTestSimpleClass>(NativePtr + __PropertyOffset_SimpleObjectArray, MemoryOwner ?? this));
		}
		set
		{
			SimpleObjectArray.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<USharpherealTestSimpleClass>> WeakObjectArray
	{
		get
		{
			FastCheckIsValid();
			return _WeakObjectArray ?? (_WeakObjectArray = new TArray<TWeakObjectPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_WeakObjectArray, MemoryOwner ?? this));
		}
		set
		{
			WeakObjectArray.CopyAssign(value);
		}
	}

	public TArray<TSoftObjectPtr<USharpherealTestSimpleClass>> SoftObjectArray
	{
		get
		{
			FastCheckIsValid();
			return _SoftObjectArray ?? (_SoftObjectArray = new TArray<TSoftObjectPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SoftObjectArray, MemoryOwner ?? this));
		}
		set
		{
			SoftObjectArray.CopyAssign(value);
		}
	}

	public TArray<TLazyObjectPtr<USharpherealTestSimpleClass>> LazyObjectArray
	{
		get
		{
			FastCheckIsValid();
			return _LazyObjectArray ?? (_LazyObjectArray = new TArray<TLazyObjectPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_LazyObjectArray, MemoryOwner ?? this));
		}
		set
		{
			LazyObjectArray.CopyAssign(value);
		}
	}

	public TArray<FSoftObjectPath> ObjectPathArray
	{
		get
		{
			FastCheckIsValid();
			return _ObjectPathArray ?? (_ObjectPathArray = new TArray<FSoftObjectPath>(NativePtr + __PropertyOffset_ObjectPathArray, MemoryOwner ?? this));
		}
		set
		{
			ObjectPathArray.CopyAssign(value);
		}
	}

	public TFixedArray<UObject> ObjectFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _ObjectFixedArray ?? (_ObjectFixedArray = new TFixedArray<UObject>(NativePtr + __PropertyOffset_ObjectFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			ObjectFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<USharpherealTestSimpleClass> SimpleObjectFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _SimpleObjectFixedArray ?? (_SimpleObjectFixedArray = new TFixedArray<USharpherealTestSimpleClass>(NativePtr + __PropertyOffset_SimpleObjectFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			SimpleObjectFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<TWeakObjectPtr<USharpherealTestSimpleClass>> WeakObjectFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _WeakObjectFixedArray ?? (_WeakObjectFixedArray = new TFixedArray<TWeakObjectPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_WeakObjectFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			WeakObjectFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<TSoftObjectPtr<USharpherealTestSimpleClass>> SoftObjectFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _SoftObjectFixedArray ?? (_SoftObjectFixedArray = new TFixedArray<TSoftObjectPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SoftObjectFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			SoftObjectFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<TLazyObjectPtr<USharpherealTestSimpleClass>> LazyObjectFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _LazyObjectFixedArray ?? (_LazyObjectFixedArray = new TFixedArray<TLazyObjectPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_LazyObjectFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			LazyObjectFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<FSoftObjectPath> ObjectPathFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _ObjectPathFixedArray ?? (_ObjectPathFixedArray = new TFixedArray<FSoftObjectPath>(NativePtr + __PropertyOffset_ObjectPathFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			ObjectPathFixedArray.CopyAssign(value);
		}
	}

	public TSet<UObject> ObjectSet
	{
		get
		{
			FastCheckIsValid();
			return _ObjectSet ?? (_ObjectSet = new TSet<UObject>(NativePtr + __PropertyOffset_ObjectSet, MemoryOwner ?? this));
		}
		set
		{
			ObjectSet.CopyAssign(value);
		}
	}

	public TSet<USharpherealTestSimpleClass> SimpleObjectSet
	{
		get
		{
			FastCheckIsValid();
			return _SimpleObjectSet ?? (_SimpleObjectSet = new TSet<USharpherealTestSimpleClass>(NativePtr + __PropertyOffset_SimpleObjectSet, MemoryOwner ?? this));
		}
		set
		{
			SimpleObjectSet.CopyAssign(value);
		}
	}

	public TSet<TWeakObjectPtr<USharpherealTestSimpleClass>> WeakObjectSet
	{
		get
		{
			FastCheckIsValid();
			return _WeakObjectSet ?? (_WeakObjectSet = new TSet<TWeakObjectPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_WeakObjectSet, MemoryOwner ?? this));
		}
		set
		{
			WeakObjectSet.CopyAssign(value);
		}
	}

	public TSet<TSoftObjectPtr<USharpherealTestSimpleClass>> SoftObjectSet
	{
		get
		{
			FastCheckIsValid();
			return _SoftObjectSet ?? (_SoftObjectSet = new TSet<TSoftObjectPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SoftObjectSet, MemoryOwner ?? this));
		}
		set
		{
			SoftObjectSet.CopyAssign(value);
		}
	}

	public TSet<TLazyObjectPtr<USharpherealTestSimpleClass>> LazyObjectSet
	{
		get
		{
			FastCheckIsValid();
			return _LazyObjectSet ?? (_LazyObjectSet = new TSet<TLazyObjectPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_LazyObjectSet, MemoryOwner ?? this));
		}
		set
		{
			LazyObjectSet.CopyAssign(value);
		}
	}

	public TSet<FSoftObjectPath> ObjectPathSet
	{
		get
		{
			FastCheckIsValid();
			return _ObjectPathSet ?? (_ObjectPathSet = new TSet<FSoftObjectPath>(NativePtr + __PropertyOffset_ObjectPathSet, MemoryOwner ?? this));
		}
		set
		{
			ObjectPathSet.CopyAssign(value);
		}
	}

	public TMap<UObject, int> ObjectMap
	{
		get
		{
			FastCheckIsValid();
			return _ObjectMap ?? (_ObjectMap = new TMap<UObject, int>(NativePtr + __PropertyOffset_ObjectMap, MemoryOwner ?? this));
		}
		set
		{
			ObjectMap.CopyAssign(value);
		}
	}

	public TMap<USharpherealTestSimpleClass, int> SimpleObjectMap
	{
		get
		{
			FastCheckIsValid();
			return _SimpleObjectMap ?? (_SimpleObjectMap = new TMap<USharpherealTestSimpleClass, int>(NativePtr + __PropertyOffset_SimpleObjectMap, MemoryOwner ?? this));
		}
		set
		{
			SimpleObjectMap.CopyAssign(value);
		}
	}

	public TMap<TWeakObjectPtr<USharpherealTestSimpleClass>, int> WeakObjectMap
	{
		get
		{
			FastCheckIsValid();
			return _WeakObjectMap ?? (_WeakObjectMap = new TMap<TWeakObjectPtr<USharpherealTestSimpleClass>, int>(NativePtr + __PropertyOffset_WeakObjectMap, MemoryOwner ?? this));
		}
		set
		{
			WeakObjectMap.CopyAssign(value);
		}
	}

	public TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int> SoftObjectMap
	{
		get
		{
			FastCheckIsValid();
			return _SoftObjectMap ?? (_SoftObjectMap = new TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int>(NativePtr + __PropertyOffset_SoftObjectMap, MemoryOwner ?? this));
		}
		set
		{
			SoftObjectMap.CopyAssign(value);
		}
	}

	public TMap<TLazyObjectPtr<USharpherealTestSimpleClass>, int> LazyObjectMap
	{
		get
		{
			FastCheckIsValid();
			return _LazyObjectMap ?? (_LazyObjectMap = new TMap<TLazyObjectPtr<USharpherealTestSimpleClass>, int>(NativePtr + __PropertyOffset_LazyObjectMap, MemoryOwner ?? this));
		}
		set
		{
			LazyObjectMap.CopyAssign(value);
		}
	}

	public TMap<FSoftObjectPath, int> ObjectPathMap
	{
		get
		{
			FastCheckIsValid();
			return _ObjectPathMap ?? (_ObjectPathMap = new TMap<FSoftObjectPath, int>(NativePtr + __PropertyOffset_ObjectPathMap, MemoryOwner ?? this));
		}
		set
		{
			ObjectPathMap.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SharpherealTest.SharpherealTestStruct_UObject", ref _ScriptStructPtr);
	}

	public FSharpherealTestStruct_UObject()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealTestStruct_UObject(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealTestStruct_UObject(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealTestStruct_UObject(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealTestStruct_UObject(Pointer, MemoryOwner);
	}
}
