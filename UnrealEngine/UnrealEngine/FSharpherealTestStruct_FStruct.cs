#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestStruct_FStruct")]
[UnrealStructLayout(720, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 720)]
public class FSharpherealTestStruct_FStruct : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestStruct_FStruct";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Vector;

	internal static int __PropertyOffset_Vector4;

	internal static int __PropertyOffset_SimpleStruct;

	private FSharpherealTestSimpleStruct? _SimpleStruct;

	internal static int __PropertyOffset_VectorArray;

	private TArray<FVector>? _VectorArray;

	internal static int __PropertyOffset_Vector4Array;

	private TArray<FVector4>? _Vector4Array;

	internal static int __PropertyOffset_SimpleStructArray;

	private TArray<FSharpherealTestSimpleStruct>? _SimpleStructArray;

	internal static int __PropertyOffset_VectorFixedArray;

	private TFixedArray<FVector>? _VectorFixedArray;

	internal static int __PropertyOffset_Vector4FixedArray;

	private TFixedArray<FVector4>? _Vector4FixedArray;

	internal static int __PropertyOffset_SimpleStructFixedArray;

	private TFixedArray<FSharpherealTestSimpleStruct>? _SimpleStructFixedArray;

	internal static int __PropertyOffset_VectorSet;

	private TSet<FVector>? _VectorSet;

	internal static int __PropertyOffset_Vector4Set;

	private TSet<FVector4>? _Vector4Set;

	internal static int __PropertyOffset_SimpleStructSet;

	private TSet<FSharpherealTestSimpleStruct>? _SimpleStructSet;

	internal static int __PropertyOffset_VectorMap;

	private TMap<FVector, int>? _VectorMap;

	internal static int __PropertyOffset_Vector4Map;

	private TMap<FVector4, int>? _Vector4Map;

	internal static int __PropertyOffset_SimpleStructMap;

	private TMap<FSharpherealTestSimpleStruct, int>? _SimpleStructMap;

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

	public unsafe FVector4 Vector4
	{
		get
		{
			return *(FVector4*)(NativePtr + __PropertyOffset_Vector4);
		}
		set
		{
			*(FVector4*)(NativePtr + __PropertyOffset_Vector4) = value;
		}
	}

	public FSharpherealTestSimpleStruct SimpleStruct
	{
		get
		{
			FastCheckIsValid();
			return _SimpleStruct ?? (_SimpleStruct = new FSharpherealTestSimpleStruct(NativePtr + __PropertyOffset_SimpleStruct, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSharpherealTestSimpleStruct.StaticStruct(), NativePtr + __PropertyOffset_SimpleStruct, value.NativePtr);
		}
	}

	public TArray<FVector> VectorArray
	{
		get
		{
			FastCheckIsValid();
			return _VectorArray ?? (_VectorArray = new TArray<FVector>(NativePtr + __PropertyOffset_VectorArray, MemoryOwner ?? this));
		}
		set
		{
			VectorArray.CopyAssign(value);
		}
	}

	public TArray<FVector4> Vector4Array
	{
		get
		{
			FastCheckIsValid();
			return _Vector4Array ?? (_Vector4Array = new TArray<FVector4>(NativePtr + __PropertyOffset_Vector4Array, MemoryOwner ?? this));
		}
		set
		{
			Vector4Array.CopyAssign(value);
		}
	}

	public TArray<FSharpherealTestSimpleStruct> SimpleStructArray
	{
		get
		{
			FastCheckIsValid();
			return _SimpleStructArray ?? (_SimpleStructArray = new TArray<FSharpherealTestSimpleStruct>(NativePtr + __PropertyOffset_SimpleStructArray, MemoryOwner ?? this));
		}
		set
		{
			SimpleStructArray.CopyAssign(value);
		}
	}

	public TFixedArray<FVector> VectorFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _VectorFixedArray ?? (_VectorFixedArray = new TFixedArray<FVector>(NativePtr + __PropertyOffset_VectorFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			VectorFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<FVector4> Vector4FixedArray
	{
		get
		{
			FastCheckIsValid();
			return _Vector4FixedArray ?? (_Vector4FixedArray = new TFixedArray<FVector4>(NativePtr + __PropertyOffset_Vector4FixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			Vector4FixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<FSharpherealTestSimpleStruct> SimpleStructFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _SimpleStructFixedArray ?? (_SimpleStructFixedArray = new TFixedArray<FSharpherealTestSimpleStruct>(NativePtr + __PropertyOffset_SimpleStructFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			SimpleStructFixedArray.CopyAssign(value);
		}
	}

	public TSet<FVector> VectorSet
	{
		get
		{
			FastCheckIsValid();
			return _VectorSet ?? (_VectorSet = new TSet<FVector>(NativePtr + __PropertyOffset_VectorSet, MemoryOwner ?? this));
		}
		set
		{
			VectorSet.CopyAssign(value);
		}
	}

	public TSet<FVector4> Vector4Set
	{
		get
		{
			FastCheckIsValid();
			return _Vector4Set ?? (_Vector4Set = new TSet<FVector4>(NativePtr + __PropertyOffset_Vector4Set, MemoryOwner ?? this));
		}
		set
		{
			Vector4Set.CopyAssign(value);
		}
	}

	public TSet<FSharpherealTestSimpleStruct> SimpleStructSet
	{
		get
		{
			FastCheckIsValid();
			return _SimpleStructSet ?? (_SimpleStructSet = new TSet<FSharpherealTestSimpleStruct>(NativePtr + __PropertyOffset_SimpleStructSet, MemoryOwner ?? this));
		}
		set
		{
			SimpleStructSet.CopyAssign(value);
		}
	}

	public TMap<FVector, int> VectorMap
	{
		get
		{
			FastCheckIsValid();
			return _VectorMap ?? (_VectorMap = new TMap<FVector, int>(NativePtr + __PropertyOffset_VectorMap, MemoryOwner ?? this));
		}
		set
		{
			VectorMap.CopyAssign(value);
		}
	}

	public TMap<FVector4, int> Vector4Map
	{
		get
		{
			FastCheckIsValid();
			return _Vector4Map ?? (_Vector4Map = new TMap<FVector4, int>(NativePtr + __PropertyOffset_Vector4Map, MemoryOwner ?? this));
		}
		set
		{
			Vector4Map.CopyAssign(value);
		}
	}

	public TMap<FSharpherealTestSimpleStruct, int> SimpleStructMap
	{
		get
		{
			FastCheckIsValid();
			return _SimpleStructMap ?? (_SimpleStructMap = new TMap<FSharpherealTestSimpleStruct, int>(NativePtr + __PropertyOffset_SimpleStructMap, MemoryOwner ?? this));
		}
		set
		{
			SimpleStructMap.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SharpherealTest.SharpherealTestStruct_FStruct", ref _ScriptStructPtr);
	}

	public FSharpherealTestStruct_FStruct()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealTestStruct_FStruct(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealTestStruct_FStruct(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealTestStruct_FStruct(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealTestStruct_FStruct(Pointer, MemoryOwner);
	}
}
