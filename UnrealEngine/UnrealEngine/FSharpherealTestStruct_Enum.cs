#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestStruct_Enum")]
[UnrealStructLayout(368, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 368)]
public class FSharpherealTestStruct_Enum : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestStruct_Enum";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_EnumAsByte;

	internal static int __PropertyOffset_Enum;

	internal static int __PropertyOffset_EnumAsByteArray;

	private TArray<TEnumAsByte<FSharpherealTestCEnum>>? _EnumAsByteArray;

	internal static int __PropertyOffset_EnumArray;

	private TArray<FSharpherealTestEnum>? _EnumArray;

	internal static int __PropertyOffset_EnumAsByteFixedArray;

	private TFixedArray<TEnumAsByte<FSharpherealTestCEnum>>? _EnumAsByteFixedArray;

	internal static int __PropertyOffset_EnumFixedArray;

	private TFixedArray<FSharpherealTestEnum>? _EnumFixedArray;

	internal static int __PropertyOffset_EnumAsByteSet;

	private TSet<TEnumAsByte<FSharpherealTestCEnum>>? _EnumAsByteSet;

	internal static int __PropertyOffset_EnumSet;

	private TSet<FSharpherealTestEnum>? _EnumSet;

	internal static int __PropertyOffset_EnumAsByteMap;

	private TMap<TEnumAsByte<FSharpherealTestCEnum>, int>? _EnumAsByteMap;

	internal static int __PropertyOffset_EnumMap;

	private TMap<FSharpherealTestEnum, int>? _EnumMap;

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

	public TArray<TEnumAsByte<FSharpherealTestCEnum>> EnumAsByteArray
	{
		get
		{
			FastCheckIsValid();
			return _EnumAsByteArray ?? (_EnumAsByteArray = new TArray<TEnumAsByte<FSharpherealTestCEnum>>(NativePtr + __PropertyOffset_EnumAsByteArray, MemoryOwner ?? this));
		}
		set
		{
			EnumAsByteArray.CopyAssign(value);
		}
	}

	public TArray<FSharpherealTestEnum> EnumArray
	{
		get
		{
			FastCheckIsValid();
			return _EnumArray ?? (_EnumArray = new TArray<FSharpherealTestEnum>(NativePtr + __PropertyOffset_EnumArray, MemoryOwner ?? this));
		}
		set
		{
			EnumArray.CopyAssign(value);
		}
	}

	public TFixedArray<TEnumAsByte<FSharpherealTestCEnum>> EnumAsByteFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _EnumAsByteFixedArray ?? (_EnumAsByteFixedArray = new TFixedArray<TEnumAsByte<FSharpherealTestCEnum>>(NativePtr + __PropertyOffset_EnumAsByteFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			EnumAsByteFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<FSharpherealTestEnum> EnumFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _EnumFixedArray ?? (_EnumFixedArray = new TFixedArray<FSharpherealTestEnum>(NativePtr + __PropertyOffset_EnumFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			EnumFixedArray.CopyAssign(value);
		}
	}

	public TSet<TEnumAsByte<FSharpherealTestCEnum>> EnumAsByteSet
	{
		get
		{
			FastCheckIsValid();
			return _EnumAsByteSet ?? (_EnumAsByteSet = new TSet<TEnumAsByte<FSharpherealTestCEnum>>(NativePtr + __PropertyOffset_EnumAsByteSet, MemoryOwner ?? this));
		}
		set
		{
			EnumAsByteSet.CopyAssign(value);
		}
	}

	public TSet<FSharpherealTestEnum> EnumSet
	{
		get
		{
			FastCheckIsValid();
			return _EnumSet ?? (_EnumSet = new TSet<FSharpherealTestEnum>(NativePtr + __PropertyOffset_EnumSet, MemoryOwner ?? this));
		}
		set
		{
			EnumSet.CopyAssign(value);
		}
	}

	public TMap<TEnumAsByte<FSharpherealTestCEnum>, int> EnumAsByteMap
	{
		get
		{
			FastCheckIsValid();
			return _EnumAsByteMap ?? (_EnumAsByteMap = new TMap<TEnumAsByte<FSharpherealTestCEnum>, int>(NativePtr + __PropertyOffset_EnumAsByteMap, MemoryOwner ?? this));
		}
		set
		{
			EnumAsByteMap.CopyAssign(value);
		}
	}

	public TMap<FSharpherealTestEnum, int> EnumMap
	{
		get
		{
			FastCheckIsValid();
			return _EnumMap ?? (_EnumMap = new TMap<FSharpherealTestEnum, int>(NativePtr + __PropertyOffset_EnumMap, MemoryOwner ?? this));
		}
		set
		{
			EnumMap.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SharpherealTest.SharpherealTestStruct_Enum", ref _ScriptStructPtr);
	}

	public FSharpherealTestStruct_Enum()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealTestStruct_Enum(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealTestStruct_Enum(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealTestStruct_Enum(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealTestStruct_Enum(Pointer, MemoryOwner);
	}
}
