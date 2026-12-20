#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestStruct_Base")]
[UnrealStructLayout(2072, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 2072)]
public class FSharpherealTestStruct_Base : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestStruct_Base";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Bool;

	internal static int __PropertyOffset_Bool1;

	internal static byte __PropertyMask_Bool1;

	internal static int __PropertyOffset_Bool2;

	internal static byte __PropertyMask_Bool2;

	internal static int __PropertyOffset_I8;

	internal static int __PropertyOffset_U8;

	internal static int __PropertyOffset_I16;

	internal static int __PropertyOffset_U16;

	internal static int __PropertyOffset_I32;

	internal static int __PropertyOffset_U32;

	internal static int __PropertyOffset_I64;

	internal static int __PropertyOffset_U64;

	internal static int __PropertyOffset_F32;

	internal static int __PropertyOffset_F64;

	internal static int __PropertyOffset_BoolArray;

	private TArray<bool>? _BoolArray;

	internal static int __PropertyOffset_Int8Array;

	private TArray<sbyte>? _Int8Array;

	internal static int __PropertyOffset_Uint8Array;

	private TArray<byte>? _Uint8Array;

	internal static int __PropertyOffset_Int16Array;

	private TArray<short>? _Int16Array;

	internal static int __PropertyOffset_Uint16Array;

	private TArray<ushort>? _Uint16Array;

	internal static int __PropertyOffset_Int32Array;

	private TArray<int>? _Int32Array;

	internal static int __PropertyOffset_Uint32Array;

	private TArray<uint>? _Uint32Array;

	internal static int __PropertyOffset_Int64Array;

	private TArray<long>? _Int64Array;

	internal static int __PropertyOffset_Uint64Array;

	private TArray<ulong>? _Uint64Array;

	internal static int __PropertyOffset_FloatArray;

	private TArray<float>? _FloatArray;

	internal static int __PropertyOffset_DoubleArray;

	private TArray<double>? _DoubleArray;

	internal static int __PropertyOffset_Int8FixedArray;

	private TFixedArray<sbyte>? _Int8FixedArray;

	internal static int __PropertyOffset_Uint8FixedArray;

	private TFixedArray<byte>? _Uint8FixedArray;

	internal static int __PropertyOffset_Int16FixedArray;

	private TFixedArray<short>? _Int16FixedArray;

	internal static int __PropertyOffset_Uint16FixedArray;

	private TFixedArray<ushort>? _Uint16FixedArray;

	internal static int __PropertyOffset_Int32FixedArray;

	private TFixedArray<int>? _Int32FixedArray;

	internal static int __PropertyOffset_Uint32FixedArray;

	private TFixedArray<uint>? _Uint32FixedArray;

	internal static int __PropertyOffset_Int64FixedArray;

	private TFixedArray<long>? _Int64FixedArray;

	internal static int __PropertyOffset_Uint64FixedArray;

	private TFixedArray<ulong>? _Uint64FixedArray;

	internal static int __PropertyOffset_FloatFixedArray;

	private TFixedArray<float>? _FloatFixedArray;

	internal static int __PropertyOffset_DoubleFixedArray;

	private TFixedArray<double>? _DoubleFixedArray;

	internal static int __PropertyOffset_BoolSet;

	private TSet<bool>? _BoolSet;

	internal static int __PropertyOffset_Int8Set;

	private TSet<sbyte>? _Int8Set;

	internal static int __PropertyOffset_Uint8Set;

	private TSet<byte>? _Uint8Set;

	internal static int __PropertyOffset_Int16Set;

	private TSet<short>? _Int16Set;

	internal static int __PropertyOffset_Uint16Set;

	private TSet<ushort>? _Uint16Set;

	internal static int __PropertyOffset_Int32Set;

	private TSet<int>? _Int32Set;

	internal static int __PropertyOffset_Uint32Set;

	private TSet<uint>? _Uint32Set;

	internal static int __PropertyOffset_Int64Set;

	private TSet<long>? _Int64Set;

	internal static int __PropertyOffset_Uint64Set;

	private TSet<ulong>? _Uint64Set;

	internal static int __PropertyOffset_FloatSet;

	private TSet<float>? _FloatSet;

	internal static int __PropertyOffset_DoubleSet;

	private TSet<double>? _DoubleSet;

	internal static int __PropertyOffset_BoolMap;

	private TMap<bool, int>? _BoolMap;

	internal static int __PropertyOffset_Int8Map;

	private TMap<sbyte, int>? _Int8Map;

	internal static int __PropertyOffset_Uint8Map;

	private TMap<byte, int>? _Uint8Map;

	internal static int __PropertyOffset_Int16Map;

	private TMap<short, int>? _Int16Map;

	internal static int __PropertyOffset_Uint16Map;

	private TMap<ushort, int>? _Uint16Map;

	internal static int __PropertyOffset_Int32Map;

	private TMap<int, int>? _Int32Map;

	internal static int __PropertyOffset_Uint32Map;

	private TMap<uint, int>? _Uint32Map;

	internal static int __PropertyOffset_Int64Map;

	private TMap<long, int>? _Int64Map;

	internal static int __PropertyOffset_Uint64Map;

	private TMap<ulong, int>? _Uint64Map;

	internal static int __PropertyOffset_FloatMap;

	private TMap<float, int>? _FloatMap;

	internal static int __PropertyOffset_DoubleMap;

	private TMap<double, int>? _DoubleMap;

	public unsafe bool Bool
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Bool);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Bool) = value;
		}
	}

	public unsafe bool Bool1
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_Bool1) & __PropertyMask_Bool1) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_Bool1) = (byte)((*(byte*)(NativePtr + __PropertyOffset_Bool1) & ~__PropertyMask_Bool1) | (value ? __PropertyMask_Bool1 : 0));
		}
	}

	public unsafe bool Bool2
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_Bool2) & __PropertyMask_Bool2) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_Bool2) = (byte)((*(byte*)(NativePtr + __PropertyOffset_Bool2) & ~__PropertyMask_Bool2) | (value ? __PropertyMask_Bool2 : 0));
		}
	}

	public unsafe sbyte I8
	{
		get
		{
			return *(sbyte*)(NativePtr + __PropertyOffset_I8);
		}
		set
		{
			*(sbyte*)(NativePtr + __PropertyOffset_I8) = value;
		}
	}

	public unsafe byte U8
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_U8);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_U8) = value;
		}
	}

	public unsafe short I16
	{
		get
		{
			return *(short*)(NativePtr + __PropertyOffset_I16);
		}
		set
		{
			*(short*)(NativePtr + __PropertyOffset_I16) = value;
		}
	}

	public unsafe ushort U16
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_U16);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_U16) = value;
		}
	}

	public unsafe int I32
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_I32);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_I32) = value;
		}
	}

	public unsafe uint U32
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_U32);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_U32) = value;
		}
	}

	public unsafe long I64
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_I64);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_I64) = value;
		}
	}

	public unsafe ulong U64
	{
		get
		{
			return *(ulong*)(NativePtr + __PropertyOffset_U64);
		}
		set
		{
			*(ulong*)(NativePtr + __PropertyOffset_U64) = value;
		}
	}

	public unsafe float F32
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_F32);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_F32) = value;
		}
	}

	public unsafe double F64
	{
		get
		{
			return *(double*)(NativePtr + __PropertyOffset_F64);
		}
		set
		{
			*(double*)(NativePtr + __PropertyOffset_F64) = value;
		}
	}

	public TArray<bool> BoolArray
	{
		get
		{
			FastCheckIsValid();
			return _BoolArray ?? (_BoolArray = new TArray<bool>(NativePtr + __PropertyOffset_BoolArray, MemoryOwner ?? this));
		}
		set
		{
			BoolArray.CopyAssign(value);
		}
	}

	public TArray<sbyte> Int8Array
	{
		get
		{
			FastCheckIsValid();
			return _Int8Array ?? (_Int8Array = new TArray<sbyte>(NativePtr + __PropertyOffset_Int8Array, MemoryOwner ?? this));
		}
		set
		{
			Int8Array.CopyAssign(value);
		}
	}

	public TArray<byte> Uint8Array
	{
		get
		{
			FastCheckIsValid();
			return _Uint8Array ?? (_Uint8Array = new TArray<byte>(NativePtr + __PropertyOffset_Uint8Array, MemoryOwner ?? this));
		}
		set
		{
			Uint8Array.CopyAssign(value);
		}
	}

	public TArray<short> Int16Array
	{
		get
		{
			FastCheckIsValid();
			return _Int16Array ?? (_Int16Array = new TArray<short>(NativePtr + __PropertyOffset_Int16Array, MemoryOwner ?? this));
		}
		set
		{
			Int16Array.CopyAssign(value);
		}
	}

	public TArray<ushort> Uint16Array
	{
		get
		{
			FastCheckIsValid();
			return _Uint16Array ?? (_Uint16Array = new TArray<ushort>(NativePtr + __PropertyOffset_Uint16Array, MemoryOwner ?? this));
		}
		set
		{
			Uint16Array.CopyAssign(value);
		}
	}

	public TArray<int> Int32Array
	{
		get
		{
			FastCheckIsValid();
			return _Int32Array ?? (_Int32Array = new TArray<int>(NativePtr + __PropertyOffset_Int32Array, MemoryOwner ?? this));
		}
		set
		{
			Int32Array.CopyAssign(value);
		}
	}

	public TArray<uint> Uint32Array
	{
		get
		{
			FastCheckIsValid();
			return _Uint32Array ?? (_Uint32Array = new TArray<uint>(NativePtr + __PropertyOffset_Uint32Array, MemoryOwner ?? this));
		}
		set
		{
			Uint32Array.CopyAssign(value);
		}
	}

	public TArray<long> Int64Array
	{
		get
		{
			FastCheckIsValid();
			return _Int64Array ?? (_Int64Array = new TArray<long>(NativePtr + __PropertyOffset_Int64Array, MemoryOwner ?? this));
		}
		set
		{
			Int64Array.CopyAssign(value);
		}
	}

	public TArray<ulong> Uint64Array
	{
		get
		{
			FastCheckIsValid();
			return _Uint64Array ?? (_Uint64Array = new TArray<ulong>(NativePtr + __PropertyOffset_Uint64Array, MemoryOwner ?? this));
		}
		set
		{
			Uint64Array.CopyAssign(value);
		}
	}

	public TArray<float> FloatArray
	{
		get
		{
			FastCheckIsValid();
			return _FloatArray ?? (_FloatArray = new TArray<float>(NativePtr + __PropertyOffset_FloatArray, MemoryOwner ?? this));
		}
		set
		{
			FloatArray.CopyAssign(value);
		}
	}

	public TArray<double> DoubleArray
	{
		get
		{
			FastCheckIsValid();
			return _DoubleArray ?? (_DoubleArray = new TArray<double>(NativePtr + __PropertyOffset_DoubleArray, MemoryOwner ?? this));
		}
		set
		{
			DoubleArray.CopyAssign(value);
		}
	}

	public TFixedArray<sbyte> Int8FixedArray
	{
		get
		{
			FastCheckIsValid();
			return _Int8FixedArray ?? (_Int8FixedArray = new TFixedArray<sbyte>(NativePtr + __PropertyOffset_Int8FixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			Int8FixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<byte> Uint8FixedArray
	{
		get
		{
			FastCheckIsValid();
			return _Uint8FixedArray ?? (_Uint8FixedArray = new TFixedArray<byte>(NativePtr + __PropertyOffset_Uint8FixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			Uint8FixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<short> Int16FixedArray
	{
		get
		{
			FastCheckIsValid();
			return _Int16FixedArray ?? (_Int16FixedArray = new TFixedArray<short>(NativePtr + __PropertyOffset_Int16FixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			Int16FixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<ushort> Uint16FixedArray
	{
		get
		{
			FastCheckIsValid();
			return _Uint16FixedArray ?? (_Uint16FixedArray = new TFixedArray<ushort>(NativePtr + __PropertyOffset_Uint16FixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			Uint16FixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<int> Int32FixedArray
	{
		get
		{
			FastCheckIsValid();
			return _Int32FixedArray ?? (_Int32FixedArray = new TFixedArray<int>(NativePtr + __PropertyOffset_Int32FixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			Int32FixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<uint> Uint32FixedArray
	{
		get
		{
			FastCheckIsValid();
			return _Uint32FixedArray ?? (_Uint32FixedArray = new TFixedArray<uint>(NativePtr + __PropertyOffset_Uint32FixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			Uint32FixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<long> Int64FixedArray
	{
		get
		{
			FastCheckIsValid();
			return _Int64FixedArray ?? (_Int64FixedArray = new TFixedArray<long>(NativePtr + __PropertyOffset_Int64FixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			Int64FixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<ulong> Uint64FixedArray
	{
		get
		{
			FastCheckIsValid();
			return _Uint64FixedArray ?? (_Uint64FixedArray = new TFixedArray<ulong>(NativePtr + __PropertyOffset_Uint64FixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			Uint64FixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<float> FloatFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _FloatFixedArray ?? (_FloatFixedArray = new TFixedArray<float>(NativePtr + __PropertyOffset_FloatFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			FloatFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<double> DoubleFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _DoubleFixedArray ?? (_DoubleFixedArray = new TFixedArray<double>(NativePtr + __PropertyOffset_DoubleFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			DoubleFixedArray.CopyAssign(value);
		}
	}

	public TSet<bool> BoolSet
	{
		get
		{
			FastCheckIsValid();
			return _BoolSet ?? (_BoolSet = new TSet<bool>(NativePtr + __PropertyOffset_BoolSet, MemoryOwner ?? this));
		}
		set
		{
			BoolSet.CopyAssign(value);
		}
	}

	public TSet<sbyte> Int8Set
	{
		get
		{
			FastCheckIsValid();
			return _Int8Set ?? (_Int8Set = new TSet<sbyte>(NativePtr + __PropertyOffset_Int8Set, MemoryOwner ?? this));
		}
		set
		{
			Int8Set.CopyAssign(value);
		}
	}

	public TSet<byte> Uint8Set
	{
		get
		{
			FastCheckIsValid();
			return _Uint8Set ?? (_Uint8Set = new TSet<byte>(NativePtr + __PropertyOffset_Uint8Set, MemoryOwner ?? this));
		}
		set
		{
			Uint8Set.CopyAssign(value);
		}
	}

	public TSet<short> Int16Set
	{
		get
		{
			FastCheckIsValid();
			return _Int16Set ?? (_Int16Set = new TSet<short>(NativePtr + __PropertyOffset_Int16Set, MemoryOwner ?? this));
		}
		set
		{
			Int16Set.CopyAssign(value);
		}
	}

	public TSet<ushort> Uint16Set
	{
		get
		{
			FastCheckIsValid();
			return _Uint16Set ?? (_Uint16Set = new TSet<ushort>(NativePtr + __PropertyOffset_Uint16Set, MemoryOwner ?? this));
		}
		set
		{
			Uint16Set.CopyAssign(value);
		}
	}

	public TSet<int> Int32Set
	{
		get
		{
			FastCheckIsValid();
			return _Int32Set ?? (_Int32Set = new TSet<int>(NativePtr + __PropertyOffset_Int32Set, MemoryOwner ?? this));
		}
		set
		{
			Int32Set.CopyAssign(value);
		}
	}

	public TSet<uint> Uint32Set
	{
		get
		{
			FastCheckIsValid();
			return _Uint32Set ?? (_Uint32Set = new TSet<uint>(NativePtr + __PropertyOffset_Uint32Set, MemoryOwner ?? this));
		}
		set
		{
			Uint32Set.CopyAssign(value);
		}
	}

	public TSet<long> Int64Set
	{
		get
		{
			FastCheckIsValid();
			return _Int64Set ?? (_Int64Set = new TSet<long>(NativePtr + __PropertyOffset_Int64Set, MemoryOwner ?? this));
		}
		set
		{
			Int64Set.CopyAssign(value);
		}
	}

	public TSet<ulong> Uint64Set
	{
		get
		{
			FastCheckIsValid();
			return _Uint64Set ?? (_Uint64Set = new TSet<ulong>(NativePtr + __PropertyOffset_Uint64Set, MemoryOwner ?? this));
		}
		set
		{
			Uint64Set.CopyAssign(value);
		}
	}

	public TSet<float> FloatSet
	{
		get
		{
			FastCheckIsValid();
			return _FloatSet ?? (_FloatSet = new TSet<float>(NativePtr + __PropertyOffset_FloatSet, MemoryOwner ?? this));
		}
		set
		{
			FloatSet.CopyAssign(value);
		}
	}

	public TSet<double> DoubleSet
	{
		get
		{
			FastCheckIsValid();
			return _DoubleSet ?? (_DoubleSet = new TSet<double>(NativePtr + __PropertyOffset_DoubleSet, MemoryOwner ?? this));
		}
		set
		{
			DoubleSet.CopyAssign(value);
		}
	}

	public TMap<bool, int> BoolMap
	{
		get
		{
			FastCheckIsValid();
			return _BoolMap ?? (_BoolMap = new TMap<bool, int>(NativePtr + __PropertyOffset_BoolMap, MemoryOwner ?? this));
		}
		set
		{
			BoolMap.CopyAssign(value);
		}
	}

	public TMap<sbyte, int> Int8Map
	{
		get
		{
			FastCheckIsValid();
			return _Int8Map ?? (_Int8Map = new TMap<sbyte, int>(NativePtr + __PropertyOffset_Int8Map, MemoryOwner ?? this));
		}
		set
		{
			Int8Map.CopyAssign(value);
		}
	}

	public TMap<byte, int> Uint8Map
	{
		get
		{
			FastCheckIsValid();
			return _Uint8Map ?? (_Uint8Map = new TMap<byte, int>(NativePtr + __PropertyOffset_Uint8Map, MemoryOwner ?? this));
		}
		set
		{
			Uint8Map.CopyAssign(value);
		}
	}

	public TMap<short, int> Int16Map
	{
		get
		{
			FastCheckIsValid();
			return _Int16Map ?? (_Int16Map = new TMap<short, int>(NativePtr + __PropertyOffset_Int16Map, MemoryOwner ?? this));
		}
		set
		{
			Int16Map.CopyAssign(value);
		}
	}

	public TMap<ushort, int> Uint16Map
	{
		get
		{
			FastCheckIsValid();
			return _Uint16Map ?? (_Uint16Map = new TMap<ushort, int>(NativePtr + __PropertyOffset_Uint16Map, MemoryOwner ?? this));
		}
		set
		{
			Uint16Map.CopyAssign(value);
		}
	}

	public TMap<int, int> Int32Map
	{
		get
		{
			FastCheckIsValid();
			return _Int32Map ?? (_Int32Map = new TMap<int, int>(NativePtr + __PropertyOffset_Int32Map, MemoryOwner ?? this));
		}
		set
		{
			Int32Map.CopyAssign(value);
		}
	}

	public TMap<uint, int> Uint32Map
	{
		get
		{
			FastCheckIsValid();
			return _Uint32Map ?? (_Uint32Map = new TMap<uint, int>(NativePtr + __PropertyOffset_Uint32Map, MemoryOwner ?? this));
		}
		set
		{
			Uint32Map.CopyAssign(value);
		}
	}

	public TMap<long, int> Int64Map
	{
		get
		{
			FastCheckIsValid();
			return _Int64Map ?? (_Int64Map = new TMap<long, int>(NativePtr + __PropertyOffset_Int64Map, MemoryOwner ?? this));
		}
		set
		{
			Int64Map.CopyAssign(value);
		}
	}

	public TMap<ulong, int> Uint64Map
	{
		get
		{
			FastCheckIsValid();
			return _Uint64Map ?? (_Uint64Map = new TMap<ulong, int>(NativePtr + __PropertyOffset_Uint64Map, MemoryOwner ?? this));
		}
		set
		{
			Uint64Map.CopyAssign(value);
		}
	}

	public TMap<float, int> FloatMap
	{
		get
		{
			FastCheckIsValid();
			return _FloatMap ?? (_FloatMap = new TMap<float, int>(NativePtr + __PropertyOffset_FloatMap, MemoryOwner ?? this));
		}
		set
		{
			FloatMap.CopyAssign(value);
		}
	}

	public TMap<double, int> DoubleMap
	{
		get
		{
			FastCheckIsValid();
			return _DoubleMap ?? (_DoubleMap = new TMap<double, int>(NativePtr + __PropertyOffset_DoubleMap, MemoryOwner ?? this));
		}
		set
		{
			DoubleMap.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SharpherealTest.SharpherealTestStruct_Base", ref _ScriptStructPtr);
	}

	public FSharpherealTestStruct_Base()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealTestStruct_Base(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealTestStruct_Base(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealTestStruct_Base(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealTestStruct_Base(Pointer, MemoryOwner);
	}
}
