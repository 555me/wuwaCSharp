#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SharpherealTest.TestClass_UFunction_UObject")]
[UnrealStructLayout(1000, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1000)]
public class UTestClass_UFunction_UObject : UObject, IUnrealUObject, IUnrealObject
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
	protected ref struct __SetSoftObjectSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftObjectSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetSoftObjectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftObjectMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetSoftObjectArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftObjectArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SetSoftObject_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftObject;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetSimpleObjectSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleObjectSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetSimpleObjectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleObjectMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetSimpleObjectArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleObjectArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetSimpleObject_FunctionParams
	{
		[FieldOffset(0)]
		public nint InSimpleObject;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetObjectSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetObjectPathSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectPathSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetObjectPathMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectPathMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetObjectPathArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectPathArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetObjectPath_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectPath;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetObjectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetObjectArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetObject_FunctionParams
	{
		[FieldOffset(0)]
		public nint InObject;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutSoftObjectSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSoftObjectSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutSoftObjectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSoftObjectMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutSoftObjectArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSoftObjectArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __OutSoftObject_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSoftObject;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutSimpleObjectSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSimpleObjectSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutSimpleObjectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSimpleObjectMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutSimpleObjectArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSimpleObjectArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OutSimpleObject_FunctionParams
	{
		[FieldOffset(0)]
		public nint OutSimpleObject;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutObjectSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutObjectSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutObjectPathSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutObjectPathSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutObjectPathMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutObjectPathMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutObjectPathArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutObjectPathArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OutObjectPath_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutObjectPath;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutObjectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutObjectMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutObjectArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutObjectArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OutObject_FunctionParams
	{
		[FieldOffset(0)]
		public nint OutObject;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InSoftObjectSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftObjectSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InSoftObjectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftObjectMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InSoftObjectArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftObjectArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __InSoftObject_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSoftObject;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InSimpleObjectSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleObjectSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InSimpleObjectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleObjectMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InSimpleObjectArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InSimpleObjectArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __InSimpleObject_FunctionParams
	{
		[FieldOffset(0)]
		public nint InSimpleObject;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InObjectSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InObjectPathSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectPathSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InObjectPathMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectPathMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InObjectPathArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectPathArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InObjectPath_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectPath;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InObjectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InObjectArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InObjectArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __InObject_FunctionParams
	{
		[FieldOffset(0)]
		public nint InObject;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetWeakObject_FunctionParams
	{
		[FieldOffset(0)]
		public TWeakObjectPtr<USharpherealTestSimpleClass> __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetSoftObjectSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetSoftObjectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSoftObjectArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetSoftObject_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetSimpleObjectSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetSimpleObjectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSimpleObjectArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetSimpleObject_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetObjectSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetObjectPathSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetObjectPathMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetObjectPathArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetObjectPath_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetObjectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetObjectArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetObject_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	public new const string __ObjectPath = "/Script/SharpherealTest.TestClass_UFunction_UObject";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ObjectBase;

	internal static int __PropertyOffset_ObjectCmp;

	internal static int __PropertyOffset_SimpleObjectBase;

	internal static int __PropertyOffset_SimpleObjectCmp;

	internal static int __PropertyOffset_WeakObjectBase;

	internal static int __PropertyOffset_WeakObjectSame;

	internal static int __PropertyOffset_WeakObjectCmp;

	internal static int __PropertyOffset_LazyObjectBase;

	internal static int __PropertyOffset_LazyObjectSame;

	internal static int __PropertyOffset_LazyObjectCmp;

	internal static int __PropertyOffset_Object;

	internal static int __PropertyOffset_ObjectArray;

	private TArray<UObject>? _ObjectArray;

	internal static int __PropertyOffset_ObjectSet;

	private TSet<UObject>? _ObjectSet;

	internal static int __PropertyOffset_ObjectMap;

	private TMap<UObject, int>? _ObjectMap;

	internal static int __PropertyOffset_SimpleObject;

	internal static int __PropertyOffset_SimpleObjectArray;

	private TArray<USharpherealTestSimpleClass>? _SimpleObjectArray;

	internal static int __PropertyOffset_SimpleObjectSet;

	private TSet<USharpherealTestSimpleClass>? _SimpleObjectSet;

	internal static int __PropertyOffset_SimpleObjectMap;

	private TMap<USharpherealTestSimpleClass, int>? _SimpleObjectMap;

	internal static int __PropertyOffset_WeakObject;

	internal static int __PropertyOffset_SoftObject;

	internal static int __PropertyOffset_SoftObjectArray;

	private TArray<TSoftObjectPtr<USharpherealTestSimpleClass>>? _SoftObjectArray;

	internal static int __PropertyOffset_SoftObjectSet;

	private TSet<TSoftObjectPtr<USharpherealTestSimpleClass>>? _SoftObjectSet;

	internal static int __PropertyOffset_SoftObjectMap;

	private TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int>? _SoftObjectMap;

	internal static int __PropertyOffset_ObjectPath;

	private FSoftObjectPath? _ObjectPath;

	internal static int __PropertyOffset_ObjectPathArray;

	private TArray<FSoftObjectPath>? _ObjectPathArray;

	internal static int __PropertyOffset_ObjectPathSet;

	private TSet<FSoftObjectPath>? _ObjectPathSet;

	internal static int __PropertyOffset_ObjectPathMap;

	private TMap<FSoftObjectPath, int>? _ObjectPathMap;

	private static nint __SetSubPathString_NativeFunctionPtr;

	private static nint __SetSoftObjectSet_NativeFunctionPtr;

	private static nint __SetSoftObjectMap_NativeFunctionPtr;

	private static nint __SetSoftObjectArray_NativeFunctionPtr;

	private static nint __SetSoftObject_NativeFunctionPtr;

	private static nint __SetSimpleObjectSet_NativeFunctionPtr;

	private static nint __SetSimpleObjectMap_NativeFunctionPtr;

	private static nint __SetSimpleObjectArray_NativeFunctionPtr;

	private static nint __SetSimpleObject_NativeFunctionPtr;

	private static nint __SetObjectSet_NativeFunctionPtr;

	private static nint __SetObjectPathSet_NativeFunctionPtr;

	private static nint __SetObjectPathMap_NativeFunctionPtr;

	private static nint __SetObjectPathArray_NativeFunctionPtr;

	private static nint __SetObjectPath_NativeFunctionPtr;

	private static nint __SetObjectMap_NativeFunctionPtr;

	private static nint __SetObjectArray_NativeFunctionPtr;

	private static nint __SetObject_NativeFunctionPtr;

	private static nint __OutSoftObjectSet_NativeFunctionPtr;

	private static nint __OutSoftObjectMap_NativeFunctionPtr;

	private static nint __OutSoftObjectArray_NativeFunctionPtr;

	private static nint __OutSoftObject_NativeFunctionPtr;

	private static nint __OutSimpleObjectSet_NativeFunctionPtr;

	private static nint __OutSimpleObjectMap_NativeFunctionPtr;

	private static nint __OutSimpleObjectArray_NativeFunctionPtr;

	private static nint __OutSimpleObject_NativeFunctionPtr;

	private static nint __OutObjectSet_NativeFunctionPtr;

	private static nint __OutObjectPathSet_NativeFunctionPtr;

	private static nint __OutObjectPathMap_NativeFunctionPtr;

	private static nint __OutObjectPathArray_NativeFunctionPtr;

	private static nint __OutObjectPath_NativeFunctionPtr;

	private static nint __OutObjectMap_NativeFunctionPtr;

	private static nint __OutObjectArray_NativeFunctionPtr;

	private static nint __OutObject_NativeFunctionPtr;

	private static nint __InSoftObjectSet_NativeFunctionPtr;

	private static nint __InSoftObjectMap_NativeFunctionPtr;

	private static nint __InSoftObjectArray_NativeFunctionPtr;

	private static nint __InSoftObject_NativeFunctionPtr;

	private static nint __InSimpleObjectSet_NativeFunctionPtr;

	private static nint __InSimpleObjectMap_NativeFunctionPtr;

	private static nint __InSimpleObjectArray_NativeFunctionPtr;

	private static nint __InSimpleObject_NativeFunctionPtr;

	private static nint __InObjectSet_NativeFunctionPtr;

	private static nint __InObjectPathSet_NativeFunctionPtr;

	private static nint __InObjectPathMap_NativeFunctionPtr;

	private static nint __InObjectPathArray_NativeFunctionPtr;

	private static nint __InObjectPath_NativeFunctionPtr;

	private static nint __InObjectMap_NativeFunctionPtr;

	private static nint __InObjectArray_NativeFunctionPtr;

	private static nint __InObject_NativeFunctionPtr;

	private static nint __GetWeakObject_NativeFunctionPtr;

	private static nint __GetSoftObjectSet_NativeFunctionPtr;

	private static nint __GetSoftObjectMap_NativeFunctionPtr;

	private static nint __GetSoftObjectArray_NativeFunctionPtr;

	private static nint __GetSoftObject_NativeFunctionPtr;

	private static nint __GetSimpleObjectSet_NativeFunctionPtr;

	private static nint __GetSimpleObjectMap_NativeFunctionPtr;

	private static nint __GetSimpleObjectArray_NativeFunctionPtr;

	private static nint __GetSimpleObject_NativeFunctionPtr;

	private static nint __GetObjectSet_NativeFunctionPtr;

	private static nint __GetObjectPathSet_NativeFunctionPtr;

	private static nint __GetObjectPathMap_NativeFunctionPtr;

	private static nint __GetObjectPathArray_NativeFunctionPtr;

	private static nint __GetObjectPath_NativeFunctionPtr;

	private static nint __GetObjectMap_NativeFunctionPtr;

	private static nint __GetObjectArray_NativeFunctionPtr;

	private static nint __GetObject_NativeFunctionPtr;

	public unsafe USharpherealTestSimpleClass? ObjectBase
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USharpherealTestSimpleClass>((void**)(NativePtr + __PropertyOffset_ObjectBase));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ObjectBase), value);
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

	public unsafe USharpherealTestSimpleClass? SimpleObjectBase
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USharpherealTestSimpleClass>((void**)(NativePtr + __PropertyOffset_SimpleObjectBase));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SimpleObjectBase), value);
		}
	}

	public unsafe USharpherealTestSimpleClass? SimpleObjectCmp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USharpherealTestSimpleClass>((void**)(NativePtr + __PropertyOffset_SimpleObjectCmp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SimpleObjectCmp), value);
		}
	}

	public unsafe TWeakObjectPtr<USharpherealTestSimpleClass> WeakObjectBase
	{
		get
		{
			return *(TWeakObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_WeakObjectBase);
		}
		set
		{
			*(TWeakObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_WeakObjectBase) = value;
		}
	}

	public unsafe TWeakObjectPtr<USharpherealTestSimpleClass> WeakObjectSame
	{
		get
		{
			return *(TWeakObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_WeakObjectSame);
		}
		set
		{
			*(TWeakObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_WeakObjectSame) = value;
		}
	}

	public unsafe TWeakObjectPtr<USharpherealTestSimpleClass> WeakObjectCmp
	{
		get
		{
			return *(TWeakObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_WeakObjectCmp);
		}
		set
		{
			*(TWeakObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_WeakObjectCmp) = value;
		}
	}

	public unsafe TLazyObjectPtr<USharpherealTestSimpleClass> LazyObjectBase
	{
		get
		{
			return *(TLazyObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_LazyObjectBase);
		}
		set
		{
			*(TLazyObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_LazyObjectBase) = value;
		}
	}

	public unsafe TLazyObjectPtr<USharpherealTestSimpleClass> LazyObjectSame
	{
		get
		{
			return *(TLazyObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_LazyObjectSame);
		}
		set
		{
			*(TLazyObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_LazyObjectSame) = value;
		}
	}

	public unsafe TLazyObjectPtr<USharpherealTestSimpleClass> LazyObjectCmp
	{
		get
		{
			return *(TLazyObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_LazyObjectCmp);
		}
		set
		{
			*(TLazyObjectPtr<USharpherealTestSimpleClass>*)(NativePtr + __PropertyOffset_LazyObjectCmp) = value;
		}
	}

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

	public TArray<UObject> ObjectArray
	{
		get
		{
			FastCheckIsValid();
			return _ObjectArray ?? (_ObjectArray = new TArray<UObject>(NativePtr + __PropertyOffset_ObjectArray, this));
		}
		set
		{
			ObjectArray.CopyAssign(value);
		}
	}

	public TSet<UObject> ObjectSet
	{
		get
		{
			FastCheckIsValid();
			return _ObjectSet ?? (_ObjectSet = new TSet<UObject>(NativePtr + __PropertyOffset_ObjectSet, this));
		}
		set
		{
			ObjectSet.CopyAssign(value);
		}
	}

	public TMap<UObject, int> ObjectMap
	{
		get
		{
			FastCheckIsValid();
			return _ObjectMap ?? (_ObjectMap = new TMap<UObject, int>(NativePtr + __PropertyOffset_ObjectMap, this));
		}
		set
		{
			ObjectMap.CopyAssign(value);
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

	public TArray<USharpherealTestSimpleClass> SimpleObjectArray
	{
		get
		{
			FastCheckIsValid();
			return _SimpleObjectArray ?? (_SimpleObjectArray = new TArray<USharpherealTestSimpleClass>(NativePtr + __PropertyOffset_SimpleObjectArray, this));
		}
		set
		{
			SimpleObjectArray.CopyAssign(value);
		}
	}

	public TSet<USharpherealTestSimpleClass> SimpleObjectSet
	{
		get
		{
			FastCheckIsValid();
			return _SimpleObjectSet ?? (_SimpleObjectSet = new TSet<USharpherealTestSimpleClass>(NativePtr + __PropertyOffset_SimpleObjectSet, this));
		}
		set
		{
			SimpleObjectSet.CopyAssign(value);
		}
	}

	public TMap<USharpherealTestSimpleClass, int> SimpleObjectMap
	{
		get
		{
			FastCheckIsValid();
			return _SimpleObjectMap ?? (_SimpleObjectMap = new TMap<USharpherealTestSimpleClass, int>(NativePtr + __PropertyOffset_SimpleObjectMap, this));
		}
		set
		{
			SimpleObjectMap.CopyAssign(value);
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
			return new TSoftObjectPtr<USharpherealTestSimpleClass>(NativePtr + __PropertyOffset_SoftObject, this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_SoftObject, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public TArray<TSoftObjectPtr<USharpherealTestSimpleClass>> SoftObjectArray
	{
		get
		{
			FastCheckIsValid();
			return _SoftObjectArray ?? (_SoftObjectArray = new TArray<TSoftObjectPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SoftObjectArray, this));
		}
		set
		{
			SoftObjectArray.CopyAssign(value);
		}
	}

	public TSet<TSoftObjectPtr<USharpherealTestSimpleClass>> SoftObjectSet
	{
		get
		{
			FastCheckIsValid();
			return _SoftObjectSet ?? (_SoftObjectSet = new TSet<TSoftObjectPtr<USharpherealTestSimpleClass>>(NativePtr + __PropertyOffset_SoftObjectSet, this));
		}
		set
		{
			SoftObjectSet.CopyAssign(value);
		}
	}

	public TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int> SoftObjectMap
	{
		get
		{
			FastCheckIsValid();
			return _SoftObjectMap ?? (_SoftObjectMap = new TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int>(NativePtr + __PropertyOffset_SoftObjectMap, this));
		}
		set
		{
			SoftObjectMap.CopyAssign(value);
		}
	}

	public FSoftObjectPath ObjectPath
	{
		get
		{
			FastCheckIsValid();
			return _ObjectPath ?? (_ObjectPath = new FSoftObjectPath(NativePtr + __PropertyOffset_ObjectPath, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), NativePtr + __PropertyOffset_ObjectPath, value.NativePtr);
		}
	}

	public TArray<FSoftObjectPath> ObjectPathArray
	{
		get
		{
			FastCheckIsValid();
			return _ObjectPathArray ?? (_ObjectPathArray = new TArray<FSoftObjectPath>(NativePtr + __PropertyOffset_ObjectPathArray, this));
		}
		set
		{
			ObjectPathArray.CopyAssign(value);
		}
	}

	public TSet<FSoftObjectPath> ObjectPathSet
	{
		get
		{
			FastCheckIsValid();
			return _ObjectPathSet ?? (_ObjectPathSet = new TSet<FSoftObjectPath>(NativePtr + __PropertyOffset_ObjectPathSet, this));
		}
		set
		{
			ObjectPathSet.CopyAssign(value);
		}
	}

	public TMap<FSoftObjectPath, int> ObjectPathMap
	{
		get
		{
			FastCheckIsValid();
			return _ObjectPathMap ?? (_ObjectPathMap = new TMap<FSoftObjectPath, int>(NativePtr + __PropertyOffset_ObjectPathMap, this));
		}
		set
		{
			ObjectPathMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTestClass_UFunction_UObject()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTestClass_UFunction_UObject(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void SetSubPathString(ref TSoftObjectPtr<USharpherealTestSimpleClass> ObjectPtr, string SubPathString)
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
	public unsafe void SetSoftObjectSet(TSet<TSoftObjectPtr<USharpherealTestSimpleClass>>? InSoftObjectSet)
	{
		__SetSoftObjectSet_FunctionParams* ptr = (__SetSoftObjectSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSoftObjectSet_NativeFunctionPtr, ptr);
		InSoftObjectSet?.CopyTo((nint)(&ptr->InSoftObjectSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSoftObjectSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSoftObjectSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSoftObjectMap(TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int>? InSoftObjectMap)
	{
		__SetSoftObjectMap_FunctionParams* ptr = (__SetSoftObjectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSoftObjectMap_NativeFunctionPtr, ptr);
		InSoftObjectMap?.CopyTo((nint)(&ptr->InSoftObjectMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSoftObjectMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSoftObjectMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSoftObjectArray(TArray<TSoftObjectPtr<USharpherealTestSimpleClass>>? InSoftObjectArray)
	{
		__SetSoftObjectArray_FunctionParams* ptr = (__SetSoftObjectArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSoftObjectArray_NativeFunctionPtr, ptr);
		InSoftObjectArray?.CopyTo((nint)(&ptr->InSoftObjectArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSoftObjectArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSoftObjectArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSoftObject(TSoftObjectPtr<USharpherealTestSimpleClass> InSoftObject)
	{
		__SetSoftObject_FunctionParams* ptr = (__SetSoftObject_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSoftObject_NativeFunctionPtr, ptr);
		if (InSoftObject != null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->InSoftObject), InSoftObject.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSoftObject_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSoftObject_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSimpleObjectSet(TSet<USharpherealTestSimpleClass>? InSimpleObjectSet)
	{
		__SetSimpleObjectSet_FunctionParams* ptr = (__SetSimpleObjectSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSimpleObjectSet_NativeFunctionPtr, ptr);
		InSimpleObjectSet?.CopyTo((nint)(&ptr->InSimpleObjectSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSimpleObjectSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSimpleObjectSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSimpleObjectMap(TMap<USharpherealTestSimpleClass, int>? InSimpleObjectMap)
	{
		__SetSimpleObjectMap_FunctionParams* ptr = (__SetSimpleObjectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSimpleObjectMap_NativeFunctionPtr, ptr);
		InSimpleObjectMap?.CopyTo((nint)(&ptr->InSimpleObjectMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSimpleObjectMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSimpleObjectMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSimpleObjectArray(TArray<USharpherealTestSimpleClass>? InSimpleObjectArray)
	{
		__SetSimpleObjectArray_FunctionParams* ptr = (__SetSimpleObjectArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSimpleObjectArray_NativeFunctionPtr, ptr);
		InSimpleObjectArray?.CopyTo((nint)(&ptr->InSimpleObjectArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSimpleObjectArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSimpleObjectArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetSimpleObject(USharpherealTestSimpleClass? InSimpleObject)
	{
		__SetSimpleObject_FunctionParams* ptr = (__SetSimpleObject_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSimpleObject_NativeFunctionPtr, ptr);
		ptr->InSimpleObject = InSimpleObject?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSimpleObject_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetObjectSet(TSet<UObject>? InObjectSet)
	{
		__SetObjectSet_FunctionParams* ptr = (__SetObjectSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetObjectSet_NativeFunctionPtr, ptr);
		InObjectSet?.CopyTo((nint)(&ptr->InObjectSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetObjectSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetObjectSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetObjectPathSet(TSet<FSoftObjectPath>? InObjectPathSet)
	{
		__SetObjectPathSet_FunctionParams* ptr = (__SetObjectPathSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetObjectPathSet_NativeFunctionPtr, ptr);
		InObjectPathSet?.CopyTo((nint)(&ptr->InObjectPathSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetObjectPathSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetObjectPathSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetObjectPathMap(TMap<FSoftObjectPath, int>? InObjectPathMap)
	{
		__SetObjectPathMap_FunctionParams* ptr = (__SetObjectPathMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetObjectPathMap_NativeFunctionPtr, ptr);
		InObjectPathMap?.CopyTo((nint)(&ptr->InObjectPathMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetObjectPathMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetObjectPathMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetObjectPathArray(TArray<FSoftObjectPath>? InObjectPathArray)
	{
		__SetObjectPathArray_FunctionParams* ptr = (__SetObjectPathArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetObjectPathArray_NativeFunctionPtr, ptr);
		InObjectPathArray?.CopyTo((nint)(&ptr->InObjectPathArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetObjectPathArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetObjectPathArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetObjectPath(FSoftObjectPath? InObjectPath)
	{
		__SetObjectPath_FunctionParams* ptr = (__SetObjectPath_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetObjectPath_NativeFunctionPtr, ptr);
		if (InObjectPath != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), (nint)(&ptr->InObjectPath), InObjectPath.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetObjectPath_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetObjectPath_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetObjectMap(TMap<UObject, int>? InObjectMap)
	{
		__SetObjectMap_FunctionParams* ptr = (__SetObjectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetObjectMap_NativeFunctionPtr, ptr);
		InObjectMap?.CopyTo((nint)(&ptr->InObjectMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetObjectMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetObjectMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetObjectArray(TArray<UObject>? InObjectArray)
	{
		__SetObjectArray_FunctionParams* ptr = (__SetObjectArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetObjectArray_NativeFunctionPtr, ptr);
		InObjectArray?.CopyTo((nint)(&ptr->InObjectArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetObjectArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetObjectArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetObject(UObject? InObject)
	{
		__SetObject_FunctionParams* ptr = (__SetObject_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetObject_NativeFunctionPtr, ptr);
		ptr->InObject = InObject?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetObject_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSoftObjectSet(ref TSet<TSoftObjectPtr<USharpherealTestSimpleClass>>? OutSoftObjectSet)
	{
		__OutSoftObjectSet_FunctionParams* ptr = (__OutSoftObjectSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSoftObjectSet_NativeFunctionPtr, ptr);
		TSet<TSoftObjectPtr<USharpherealTestSimpleClass>>? obj = OutSoftObjectSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSoftObjectSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSoftObjectSet_NativeFunctionPtr, ptr);
		OutSoftObjectSet?.MoveAssign((nint)(&ptr->OutSoftObjectSet));
		UnrealReflectionUtils.DestroyStruct(__OutSoftObjectSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSoftObjectMap(ref TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int>? OutSoftObjectMap)
	{
		__OutSoftObjectMap_FunctionParams* ptr = (__OutSoftObjectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSoftObjectMap_NativeFunctionPtr, ptr);
		TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int>? obj = OutSoftObjectMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSoftObjectMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSoftObjectMap_NativeFunctionPtr, ptr);
		OutSoftObjectMap?.MoveAssign((nint)(&ptr->OutSoftObjectMap));
		UnrealReflectionUtils.DestroyStruct(__OutSoftObjectMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSoftObjectArray(ref TArray<TSoftObjectPtr<USharpherealTestSimpleClass>>? OutSoftObjectArray)
	{
		__OutSoftObjectArray_FunctionParams* ptr = (__OutSoftObjectArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSoftObjectArray_NativeFunctionPtr, ptr);
		TArray<TSoftObjectPtr<USharpherealTestSimpleClass>>? obj = OutSoftObjectArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSoftObjectArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSoftObjectArray_NativeFunctionPtr, ptr);
		OutSoftObjectArray?.MoveAssign((nint)(&ptr->OutSoftObjectArray));
		UnrealReflectionUtils.DestroyStruct(__OutSoftObjectArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSoftObject(ref TSoftObjectPtr<USharpherealTestSimpleClass> OutSoftObject)
	{
		__OutSoftObject_FunctionParams* ptr = (__OutSoftObject_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSoftObject_NativeFunctionPtr, ptr);
		if (OutSoftObject != null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->OutSoftObject), OutSoftObject.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSoftObject_NativeFunctionPtr, ptr);
		if (OutSoftObject != null)
		{
			FSoftObjectPtr.NativeCopy(OutSoftObject.NativePtr, (nint)(&ptr->OutSoftObject));
		}
		UnrealReflectionUtils.DestroyStruct(__OutSoftObject_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSimpleObjectSet(ref TSet<USharpherealTestSimpleClass>? OutSimpleObjectSet)
	{
		__OutSimpleObjectSet_FunctionParams* ptr = (__OutSimpleObjectSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSimpleObjectSet_NativeFunctionPtr, ptr);
		TSet<USharpherealTestSimpleClass>? obj = OutSimpleObjectSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSimpleObjectSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSimpleObjectSet_NativeFunctionPtr, ptr);
		OutSimpleObjectSet?.MoveAssign((nint)(&ptr->OutSimpleObjectSet));
		UnrealReflectionUtils.DestroyStruct(__OutSimpleObjectSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSimpleObjectMap(ref TMap<USharpherealTestSimpleClass, int>? OutSimpleObjectMap)
	{
		__OutSimpleObjectMap_FunctionParams* ptr = (__OutSimpleObjectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSimpleObjectMap_NativeFunctionPtr, ptr);
		TMap<USharpherealTestSimpleClass, int>? obj = OutSimpleObjectMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSimpleObjectMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSimpleObjectMap_NativeFunctionPtr, ptr);
		OutSimpleObjectMap?.MoveAssign((nint)(&ptr->OutSimpleObjectMap));
		UnrealReflectionUtils.DestroyStruct(__OutSimpleObjectMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSimpleObjectArray(ref TArray<USharpherealTestSimpleClass>? OutSimpleObjectArray)
	{
		__OutSimpleObjectArray_FunctionParams* ptr = (__OutSimpleObjectArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSimpleObjectArray_NativeFunctionPtr, ptr);
		TArray<USharpherealTestSimpleClass>? obj = OutSimpleObjectArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSimpleObjectArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSimpleObjectArray_NativeFunctionPtr, ptr);
		OutSimpleObjectArray?.MoveAssign((nint)(&ptr->OutSimpleObjectArray));
		UnrealReflectionUtils.DestroyStruct(__OutSimpleObjectArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutSimpleObject(ref USharpherealTestSimpleClass? OutSimpleObject)
	{
		__OutSimpleObject_FunctionParams* ptr = (__OutSimpleObject_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutSimpleObject_NativeFunctionPtr, ptr);
		ptr->OutSimpleObject = OutSimpleObject?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutSimpleObject_NativeFunctionPtr, ptr);
		OutSimpleObject = BuiltinUtils.GetOrCreateUObjectByNativePointer<USharpherealTestSimpleClass>(ptr->OutSimpleObject);
	}

	[SkipLocalsInit]
	public unsafe void OutObjectSet(ref TSet<UObject>? OutObjectSet)
	{
		__OutObjectSet_FunctionParams* ptr = (__OutObjectSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutObjectSet_NativeFunctionPtr, ptr);
		TSet<UObject>? obj = OutObjectSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutObjectSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutObjectSet_NativeFunctionPtr, ptr);
		OutObjectSet?.MoveAssign((nint)(&ptr->OutObjectSet));
		UnrealReflectionUtils.DestroyStruct(__OutObjectSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutObjectPathSet(ref TSet<FSoftObjectPath>? OutObjectPathSet)
	{
		__OutObjectPathSet_FunctionParams* ptr = (__OutObjectPathSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutObjectPathSet_NativeFunctionPtr, ptr);
		TSet<FSoftObjectPath>? obj = OutObjectPathSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutObjectPathSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutObjectPathSet_NativeFunctionPtr, ptr);
		OutObjectPathSet?.MoveAssign((nint)(&ptr->OutObjectPathSet));
		UnrealReflectionUtils.DestroyStruct(__OutObjectPathSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutObjectPathMap(ref TMap<FSoftObjectPath, int>? OutObjectPathMap)
	{
		__OutObjectPathMap_FunctionParams* ptr = (__OutObjectPathMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutObjectPathMap_NativeFunctionPtr, ptr);
		TMap<FSoftObjectPath, int>? obj = OutObjectPathMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutObjectPathMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutObjectPathMap_NativeFunctionPtr, ptr);
		OutObjectPathMap?.MoveAssign((nint)(&ptr->OutObjectPathMap));
		UnrealReflectionUtils.DestroyStruct(__OutObjectPathMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutObjectPathArray(ref TArray<FSoftObjectPath>? OutObjectPathArray)
	{
		__OutObjectPathArray_FunctionParams* ptr = (__OutObjectPathArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutObjectPathArray_NativeFunctionPtr, ptr);
		TArray<FSoftObjectPath>? obj = OutObjectPathArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutObjectPathArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutObjectPathArray_NativeFunctionPtr, ptr);
		OutObjectPathArray?.MoveAssign((nint)(&ptr->OutObjectPathArray));
		UnrealReflectionUtils.DestroyStruct(__OutObjectPathArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutObjectPath(ref FSoftObjectPath? OutObjectPath)
	{
		__OutObjectPath_FunctionParams* ptr = (__OutObjectPath_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutObjectPath_NativeFunctionPtr, ptr);
		if (OutObjectPath != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), (nint)(&ptr->OutObjectPath), OutObjectPath.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutObjectPath_NativeFunctionPtr, ptr);
		if (OutObjectPath != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), OutObjectPath.NativePtr, (nint)(&ptr->OutObjectPath));
		}
		UnrealReflectionUtils.DestroyStruct(__OutObjectPath_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutObjectMap(ref TMap<UObject, int>? OutObjectMap)
	{
		__OutObjectMap_FunctionParams* ptr = (__OutObjectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutObjectMap_NativeFunctionPtr, ptr);
		TMap<UObject, int>? obj = OutObjectMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutObjectMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutObjectMap_NativeFunctionPtr, ptr);
		OutObjectMap?.MoveAssign((nint)(&ptr->OutObjectMap));
		UnrealReflectionUtils.DestroyStruct(__OutObjectMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutObjectArray(ref TArray<UObject>? OutObjectArray)
	{
		__OutObjectArray_FunctionParams* ptr = (__OutObjectArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutObjectArray_NativeFunctionPtr, ptr);
		TArray<UObject>? obj = OutObjectArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutObjectArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutObjectArray_NativeFunctionPtr, ptr);
		OutObjectArray?.MoveAssign((nint)(&ptr->OutObjectArray));
		UnrealReflectionUtils.DestroyStruct(__OutObjectArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutObject(ref UObject? OutObject)
	{
		__OutObject_FunctionParams* ptr = (__OutObject_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutObject_NativeFunctionPtr, ptr);
		ptr->OutObject = OutObject?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutObject_NativeFunctionPtr, ptr);
		OutObject = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(ptr->OutObject);
	}

	[SkipLocalsInit]
	public unsafe void InSoftObjectSet(in TSet<TSoftObjectPtr<USharpherealTestSimpleClass>>? InSoftObjectSet)
	{
		__InSoftObjectSet_FunctionParams* ptr = (__InSoftObjectSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSoftObjectSet_NativeFunctionPtr, ptr);
		TSet<TSoftObjectPtr<USharpherealTestSimpleClass>>? obj = InSoftObjectSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSoftObjectSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSoftObjectSet_NativeFunctionPtr, ptr);
		InSoftObjectSet?.MoveAssign((nint)(&ptr->InSoftObjectSet));
		UnrealReflectionUtils.DestroyStruct(__InSoftObjectSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSoftObjectMap(in TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int>? InSoftObjectMap)
	{
		__InSoftObjectMap_FunctionParams* ptr = (__InSoftObjectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSoftObjectMap_NativeFunctionPtr, ptr);
		TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int>? obj = InSoftObjectMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSoftObjectMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSoftObjectMap_NativeFunctionPtr, ptr);
		InSoftObjectMap?.MoveAssign((nint)(&ptr->InSoftObjectMap));
		UnrealReflectionUtils.DestroyStruct(__InSoftObjectMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSoftObjectArray(in TArray<TSoftObjectPtr<USharpherealTestSimpleClass>>? InSoftObjectArray)
	{
		__InSoftObjectArray_FunctionParams* ptr = (__InSoftObjectArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSoftObjectArray_NativeFunctionPtr, ptr);
		TArray<TSoftObjectPtr<USharpherealTestSimpleClass>>? obj = InSoftObjectArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSoftObjectArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSoftObjectArray_NativeFunctionPtr, ptr);
		InSoftObjectArray?.MoveAssign((nint)(&ptr->InSoftObjectArray));
		UnrealReflectionUtils.DestroyStruct(__InSoftObjectArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSoftObject(in TSoftObjectPtr<USharpherealTestSimpleClass> InSoftObject)
	{
		__InSoftObject_FunctionParams* ptr = (__InSoftObject_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSoftObject_NativeFunctionPtr, ptr);
		if (InSoftObject != null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->InSoftObject), InSoftObject.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSoftObject_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__InSoftObject_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSimpleObjectSet(in TSet<USharpherealTestSimpleClass>? InSimpleObjectSet)
	{
		__InSimpleObjectSet_FunctionParams* ptr = (__InSimpleObjectSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSimpleObjectSet_NativeFunctionPtr, ptr);
		TSet<USharpherealTestSimpleClass>? obj = InSimpleObjectSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSimpleObjectSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSimpleObjectSet_NativeFunctionPtr, ptr);
		InSimpleObjectSet?.MoveAssign((nint)(&ptr->InSimpleObjectSet));
		UnrealReflectionUtils.DestroyStruct(__InSimpleObjectSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSimpleObjectMap(in TMap<USharpherealTestSimpleClass, int>? InSimpleObjectMap)
	{
		__InSimpleObjectMap_FunctionParams* ptr = (__InSimpleObjectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSimpleObjectMap_NativeFunctionPtr, ptr);
		TMap<USharpherealTestSimpleClass, int>? obj = InSimpleObjectMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSimpleObjectMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSimpleObjectMap_NativeFunctionPtr, ptr);
		InSimpleObjectMap?.MoveAssign((nint)(&ptr->InSimpleObjectMap));
		UnrealReflectionUtils.DestroyStruct(__InSimpleObjectMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSimpleObjectArray(in TArray<USharpherealTestSimpleClass>? InSimpleObjectArray)
	{
		__InSimpleObjectArray_FunctionParams* ptr = (__InSimpleObjectArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSimpleObjectArray_NativeFunctionPtr, ptr);
		TArray<USharpherealTestSimpleClass>? obj = InSimpleObjectArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSimpleObjectArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSimpleObjectArray_NativeFunctionPtr, ptr);
		InSimpleObjectArray?.MoveAssign((nint)(&ptr->InSimpleObjectArray));
		UnrealReflectionUtils.DestroyStruct(__InSimpleObjectArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InSimpleObject(in USharpherealTestSimpleClass? InSimpleObject)
	{
		__InSimpleObject_FunctionParams* ptr = (__InSimpleObject_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InSimpleObject_NativeFunctionPtr, ptr);
		ptr->InSimpleObject = InSimpleObject?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InSimpleObject_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InObjectSet(in TSet<UObject>? InObjectSet)
	{
		__InObjectSet_FunctionParams* ptr = (__InObjectSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InObjectSet_NativeFunctionPtr, ptr);
		TSet<UObject>? obj = InObjectSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InObjectSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InObjectSet_NativeFunctionPtr, ptr);
		InObjectSet?.MoveAssign((nint)(&ptr->InObjectSet));
		UnrealReflectionUtils.DestroyStruct(__InObjectSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InObjectPathSet(in TSet<FSoftObjectPath>? InObjectPathSet)
	{
		__InObjectPathSet_FunctionParams* ptr = (__InObjectPathSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InObjectPathSet_NativeFunctionPtr, ptr);
		TSet<FSoftObjectPath>? obj = InObjectPathSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InObjectPathSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InObjectPathSet_NativeFunctionPtr, ptr);
		InObjectPathSet?.MoveAssign((nint)(&ptr->InObjectPathSet));
		UnrealReflectionUtils.DestroyStruct(__InObjectPathSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InObjectPathMap(in TMap<FSoftObjectPath, int>? InObjectPathMap)
	{
		__InObjectPathMap_FunctionParams* ptr = (__InObjectPathMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InObjectPathMap_NativeFunctionPtr, ptr);
		TMap<FSoftObjectPath, int>? obj = InObjectPathMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InObjectPathMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InObjectPathMap_NativeFunctionPtr, ptr);
		InObjectPathMap?.MoveAssign((nint)(&ptr->InObjectPathMap));
		UnrealReflectionUtils.DestroyStruct(__InObjectPathMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InObjectPathArray(in TArray<FSoftObjectPath>? InObjectPathArray)
	{
		__InObjectPathArray_FunctionParams* ptr = (__InObjectPathArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InObjectPathArray_NativeFunctionPtr, ptr);
		TArray<FSoftObjectPath>? obj = InObjectPathArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InObjectPathArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InObjectPathArray_NativeFunctionPtr, ptr);
		InObjectPathArray?.MoveAssign((nint)(&ptr->InObjectPathArray));
		UnrealReflectionUtils.DestroyStruct(__InObjectPathArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InObjectPath(in FSoftObjectPath? InObjectPath)
	{
		__InObjectPath_FunctionParams* ptr = (__InObjectPath_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InObjectPath_NativeFunctionPtr, ptr);
		if (InObjectPath != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), (nint)(&ptr->InObjectPath), InObjectPath.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InObjectPath_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__InObjectPath_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InObjectMap(in TMap<UObject, int>? InObjectMap)
	{
		__InObjectMap_FunctionParams* ptr = (__InObjectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InObjectMap_NativeFunctionPtr, ptr);
		TMap<UObject, int>? obj = InObjectMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InObjectMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InObjectMap_NativeFunctionPtr, ptr);
		InObjectMap?.MoveAssign((nint)(&ptr->InObjectMap));
		UnrealReflectionUtils.DestroyStruct(__InObjectMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InObjectArray(in TArray<UObject>? InObjectArray)
	{
		__InObjectArray_FunctionParams* ptr = (__InObjectArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InObjectArray_NativeFunctionPtr, ptr);
		TArray<UObject>? obj = InObjectArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InObjectArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InObjectArray_NativeFunctionPtr, ptr);
		InObjectArray?.MoveAssign((nint)(&ptr->InObjectArray));
		UnrealReflectionUtils.DestroyStruct(__InObjectArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InObject(in UObject? InObject)
	{
		__InObject_FunctionParams* ptr = (__InObject_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InObject_NativeFunctionPtr, ptr);
		ptr->InObject = InObject?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InObject_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe TWeakObjectPtr<USharpherealTestSimpleClass> GetWeakObject()
	{
		__GetWeakObject_FunctionParams* ptr = (__GetWeakObject_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetWeakObject_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetWeakObject_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe TSet<TSoftObjectPtr<USharpherealTestSimpleClass>> GetSoftObjectSet()
	{
		__GetSoftObjectSet_FunctionParams* ptr = (__GetSoftObjectSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSoftObjectSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSoftObjectSet_NativeFunctionPtr, ptr);
		TSet<TSoftObjectPtr<USharpherealTestSimpleClass>> result = new TSet<TSoftObjectPtr<USharpherealTestSimpleClass>>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSoftObjectSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int> GetSoftObjectMap()
	{
		__GetSoftObjectMap_FunctionParams* ptr = (__GetSoftObjectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSoftObjectMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSoftObjectMap_NativeFunctionPtr, ptr);
		TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int> result = new TMap<TSoftObjectPtr<USharpherealTestSimpleClass>, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSoftObjectMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<TSoftObjectPtr<USharpherealTestSimpleClass>> GetSoftObjectArray()
	{
		__GetSoftObjectArray_FunctionParams* ptr = (__GetSoftObjectArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSoftObjectArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSoftObjectArray_NativeFunctionPtr, ptr);
		TArray<TSoftObjectPtr<USharpherealTestSimpleClass>> result = new TArray<TSoftObjectPtr<USharpherealTestSimpleClass>>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSoftObjectArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TSoftObjectPtr<USharpherealTestSimpleClass> GetSoftObject()
	{
		__GetSoftObject_FunctionParams* ptr = (__GetSoftObject_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSoftObject_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSoftObject_NativeFunctionPtr, ptr);
		TSoftObjectPtr<USharpherealTestSimpleClass> result = new TSoftObjectPtr<USharpherealTestSimpleClass>((nint)(&ptr->__Result));
		UnrealReflectionUtils.DestroyStruct(__GetSoftObject_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TSet<USharpherealTestSimpleClass> GetSimpleObjectSet()
	{
		__GetSimpleObjectSet_FunctionParams* ptr = (__GetSimpleObjectSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSimpleObjectSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSimpleObjectSet_NativeFunctionPtr, ptr);
		TSet<USharpherealTestSimpleClass> result = new TSet<USharpherealTestSimpleClass>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSimpleObjectSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<USharpherealTestSimpleClass, int> GetSimpleObjectMap()
	{
		__GetSimpleObjectMap_FunctionParams* ptr = (__GetSimpleObjectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSimpleObjectMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSimpleObjectMap_NativeFunctionPtr, ptr);
		TMap<USharpherealTestSimpleClass, int> result = new TMap<USharpherealTestSimpleClass, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSimpleObjectMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<USharpherealTestSimpleClass> GetSimpleObjectArray()
	{
		__GetSimpleObjectArray_FunctionParams* ptr = (__GetSimpleObjectArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSimpleObjectArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSimpleObjectArray_NativeFunctionPtr, ptr);
		TArray<USharpherealTestSimpleClass> result = new TArray<USharpherealTestSimpleClass>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetSimpleObjectArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe USharpherealTestSimpleClass? GetSimpleObject()
	{
		__GetSimpleObject_FunctionParams* ptr = (__GetSimpleObject_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSimpleObject_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSimpleObject_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USharpherealTestSimpleClass>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe TSet<UObject> GetObjectSet()
	{
		__GetObjectSet_FunctionParams* ptr = (__GetObjectSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetObjectSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetObjectSet_NativeFunctionPtr, ptr);
		TSet<UObject> result = new TSet<UObject>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetObjectSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TSet<FSoftObjectPath> GetObjectPathSet()
	{
		__GetObjectPathSet_FunctionParams* ptr = (__GetObjectPathSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetObjectPathSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetObjectPathSet_NativeFunctionPtr, ptr);
		TSet<FSoftObjectPath> result = new TSet<FSoftObjectPath>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetObjectPathSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<FSoftObjectPath, int> GetObjectPathMap()
	{
		__GetObjectPathMap_FunctionParams* ptr = (__GetObjectPathMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetObjectPathMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetObjectPathMap_NativeFunctionPtr, ptr);
		TMap<FSoftObjectPath, int> result = new TMap<FSoftObjectPath, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetObjectPathMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<FSoftObjectPath> GetObjectPathArray()
	{
		__GetObjectPathArray_FunctionParams* ptr = (__GetObjectPathArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetObjectPathArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetObjectPathArray_NativeFunctionPtr, ptr);
		TArray<FSoftObjectPath> result = new TArray<FSoftObjectPath>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetObjectPathArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe FSoftObjectPath GetObjectPath()
	{
		__GetObjectPath_FunctionParams* ptr = (__GetObjectPath_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetObjectPath_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetObjectPath_NativeFunctionPtr, ptr);
		FSoftObjectPath result = new FSoftObjectPath((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetObjectPath_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<UObject, int> GetObjectMap()
	{
		__GetObjectMap_FunctionParams* ptr = (__GetObjectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetObjectMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetObjectMap_NativeFunctionPtr, ptr);
		TMap<UObject, int> result = new TMap<UObject, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetObjectMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<UObject> GetObjectArray()
	{
		__GetObjectArray_FunctionParams* ptr = (__GetObjectArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetObjectArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetObjectArray_NativeFunctionPtr, ptr);
		TArray<UObject> result = new TArray<UObject>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetObjectArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe UObject? GetObject()
	{
		__GetObject_FunctionParams* ptr = (__GetObject_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetObject_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetObject_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(ptr->__Result);
	}

	static UTestClass_UFunction_UObject()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SharpherealTest.TestClass_UFunction_UObject");
	}

	protected UTestClass_UFunction_UObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
