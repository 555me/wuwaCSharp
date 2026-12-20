#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestStruct_Interface")]
[UnrealStructLayout(192, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 192)]
public class FSharpherealTestStruct_Interface : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestStruct_Interface";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ScriptInterface;

	internal static int __PropertyOffset_Interface;

	internal static int __PropertyOffset_Interface2;

	internal static int __PropertyOffset_ScriptInterfaceArray;

	private TArray<FScriptInterface>? _ScriptInterfaceArray;

	internal static int __PropertyOffset_InterfaceArray;

	private TArray<ISharpherealTestInterface>? _InterfaceArray;

	internal static int __PropertyOffset_Interface2Array;

	private TArray<ISharpherealTestInterface2>? _Interface2Array;

	internal static int __PropertyOffset_ScriptInterfaceFixedArray;

	private TFixedArray<FScriptInterface>? _ScriptInterfaceFixedArray;

	internal static int __PropertyOffset_InterfaceFixedArray;

	private TFixedArray<ISharpherealTestInterface>? _InterfaceFixedArray;

	internal static int __PropertyOffset_Interface2FixedArray;

	private TFixedArray<ISharpherealTestInterface2>? _Interface2FixedArray;

	public unsafe FScriptInterface ScriptInterface
	{
		get
		{
			return *(FScriptInterface*)(NativePtr + __PropertyOffset_ScriptInterface);
		}
		set
		{
			*(FScriptInterface*)(NativePtr + __PropertyOffset_ScriptInterface) = value;
		}
	}

	public unsafe ISharpherealTestInterface? Interface
	{
		get
		{
			return (ISharpherealTestInterface)BuiltinUtils.GetOrCreateUObjectByNativePointer(*(nint*)(NativePtr + __PropertyOffset_Interface));
		}
		set
		{
			*(FScriptInterface*)(NativePtr + __PropertyOffset_Interface) = new FScriptInterface(value, value?.InterfaceOffset() ?? 0);
		}
	}

	public unsafe ISharpherealTestInterface2? Interface2
	{
		get
		{
			return (ISharpherealTestInterface2)BuiltinUtils.GetOrCreateUObjectByNativePointer(*(nint*)(NativePtr + __PropertyOffset_Interface2));
		}
		set
		{
			*(FScriptInterface*)(NativePtr + __PropertyOffset_Interface2) = new FScriptInterface(value, value?.InterfaceOffset() ?? 0);
		}
	}

	public TArray<FScriptInterface> ScriptInterfaceArray
	{
		get
		{
			FastCheckIsValid();
			return _ScriptInterfaceArray ?? (_ScriptInterfaceArray = new TArray<FScriptInterface>(NativePtr + __PropertyOffset_ScriptInterfaceArray, MemoryOwner ?? this));
		}
		set
		{
			ScriptInterfaceArray.CopyAssign(value);
		}
	}

	public TArray<ISharpherealTestInterface> InterfaceArray
	{
		get
		{
			FastCheckIsValid();
			return _InterfaceArray ?? (_InterfaceArray = new TArray<ISharpherealTestInterface>(NativePtr + __PropertyOffset_InterfaceArray, MemoryOwner ?? this));
		}
		set
		{
			InterfaceArray.CopyAssign(value);
		}
	}

	public TArray<ISharpherealTestInterface2> Interface2Array
	{
		get
		{
			FastCheckIsValid();
			return _Interface2Array ?? (_Interface2Array = new TArray<ISharpherealTestInterface2>(NativePtr + __PropertyOffset_Interface2Array, MemoryOwner ?? this));
		}
		set
		{
			Interface2Array.CopyAssign(value);
		}
	}

	public TFixedArray<FScriptInterface> ScriptInterfaceFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _ScriptInterfaceFixedArray ?? (_ScriptInterfaceFixedArray = new TFixedArray<FScriptInterface>(NativePtr + __PropertyOffset_ScriptInterfaceFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			ScriptInterfaceFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<ISharpherealTestInterface> InterfaceFixedArray
	{
		get
		{
			FastCheckIsValid();
			return _InterfaceFixedArray ?? (_InterfaceFixedArray = new TFixedArray<ISharpherealTestInterface>(NativePtr + __PropertyOffset_InterfaceFixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			InterfaceFixedArray.CopyAssign(value);
		}
	}

	public TFixedArray<ISharpherealTestInterface2> Interface2FixedArray
	{
		get
		{
			FastCheckIsValid();
			return _Interface2FixedArray ?? (_Interface2FixedArray = new TFixedArray<ISharpherealTestInterface2>(NativePtr + __PropertyOffset_Interface2FixedArray, 2, MemoryOwner ?? this));
		}
		set
		{
			Interface2FixedArray.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SharpherealTest.SharpherealTestStruct_Interface", ref _ScriptStructPtr);
	}

	public FSharpherealTestStruct_Interface()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealTestStruct_Interface(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealTestStruct_Interface(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealTestStruct_Interface(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealTestStruct_Interface(Pointer, MemoryOwner);
	}
}
