#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestStruct_String")]
[UnrealStructLayout(528, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 528)]
public class FSharpherealTestStruct_String : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestStruct_String";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_String;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_Text;

	private FText? _Text;

	internal static int __PropertyOffset_StringArray;

	private TArray<string>? _StringArray;

	internal static int __PropertyOffset_NameArray;

	private TArray<FName>? _NameArray;

	internal static int __PropertyOffset_TextArray;

	private TArray<FText>? _TextArray;

	internal static int __PropertyOffset_StringFixedArray;

	private TFixedArray<string>? _StringFixedArray;

	internal static int __PropertyOffset_NameFixedArray;

	private TFixedArray<FName>? _NameFixedArray;

	internal static int __PropertyOffset_TextFixedArray;

	private TFixedArray<FText>? _TextFixedArray;

	internal static int __PropertyOffset_StringSet;

	private TSet<string>? _StringSet;

	internal static int __PropertyOffset_NameSet;

	private TSet<FName>? _NameSet;

	internal static int __PropertyOffset_StringMap;

	private TMap<string, int>? _StringMap;

	internal static int __PropertyOffset_NameMap;

	private TMap<FName, int>? _NameMap;

	public unsafe string String
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_String));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_String), value);
		}
	}

	public unsafe FName Name
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_Name);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_Name) = value;
		}
	}

	public unsafe FText Text
	{
		get
		{
			FastCheckIsValid();
			return _Text ?? (_Text = new FText(NativePtr + __PropertyOffset_Text, MemoryOwner ?? this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_Text), (void*)value.NativePtr);
		}
	}

	public TArray<string> StringArray
	{
		get
		{
			FastCheckIsValid();
			return _StringArray ?? (_StringArray = new TArray<string>(NativePtr + __PropertyOffset_StringArray, MemoryOwner ?? this));
		}
		set
		{
			StringArray.CopyAssign(value);
		}
	}

	public TArray<FName> NameArray
	{
		get
		{
			FastCheckIsValid();
			return _NameArray ?? (_NameArray = new TArray<FName>(NativePtr + __PropertyOffset_NameArray, MemoryOwner ?? this));
		}
		set
		{
			NameArray.CopyAssign(value);
		}
	}

	public TArray<FText> TextArray
	{
		get
		{
			FastCheckIsValid();
			return _TextArray ?? (_TextArray = new TArray<FText>(NativePtr + __PropertyOffset_TextArray, MemoryOwner ?? this));
		}
		set
		{
			TextArray.CopyAssign(value);
		}
	}

	public TFixedArray<string> StringFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _StringFixedArray ?? (_StringFixedArray = new TFixedArray<string>(NativePtr + __PropertyOffset_StringFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			StringFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<FName> NameFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _NameFixedArray ?? (_NameFixedArray = new TFixedArray<FName>(NativePtr + __PropertyOffset_NameFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			NameFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<FText> TextFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _TextFixedArray ?? (_TextFixedArray = new TFixedArray<FText>(NativePtr + __PropertyOffset_TextFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			TextFixedArray.CopyAssign(value);
		}
	}

	public TSet<string> StringSet
	{
		get
		{
			FastCheckIsValid();
			return _StringSet ?? (_StringSet = new TSet<string>(NativePtr + __PropertyOffset_StringSet, MemoryOwner ?? this));
		}
		set
		{
			StringSet.CopyAssign(value);
		}
	}

	public TSet<FName> NameSet
	{
		get
		{
			FastCheckIsValid();
			return _NameSet ?? (_NameSet = new TSet<FName>(NativePtr + __PropertyOffset_NameSet, MemoryOwner ?? this));
		}
		set
		{
			NameSet.CopyAssign(value);
		}
	}

	public TMap<string, int> StringMap
	{
		get
		{
			FastCheckIsValid();
			return _StringMap ?? (_StringMap = new TMap<string, int>(NativePtr + __PropertyOffset_StringMap, MemoryOwner ?? this));
		}
		set
		{
			StringMap.CopyAssign(value);
		}
	}

	public TMap<FName, int> NameMap
	{
		get
		{
			FastCheckIsValid();
			return _NameMap ?? (_NameMap = new TMap<FName, int>(NativePtr + __PropertyOffset_NameMap, MemoryOwner ?? this));
		}
		set
		{
			NameMap.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SharpherealTest.SharpherealTestStruct_String", ref _ScriptStructPtr);
	}

	public FSharpherealTestStruct_String()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealTestStruct_String(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealTestStruct_String(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealTestStruct_String(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealTestStruct_String(Pointer, MemoryOwner);
	}
}
