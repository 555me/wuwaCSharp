#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Sharphereal.SharpherealReflectionClassGenerateDefine")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 64)]
public class FSharpherealReflectionClassGenerateDefine : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Sharphereal.SharpherealReflectionClassGenerateDefine";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_Super;

	internal static int __PropertyOffset_PropertyDefine;

	private TArray<FSharpherealReflectionPropertyGenerateDefine>? _PropertyDefine;

	internal static int __PropertyOffset_FunctionDefine;

	private TArray<FSharpherealReflectionFunctionGenerateDefine>? _FunctionDefine;

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Name), value);
		}
	}

	public unsafe string Super
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Super));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Super), value);
		}
	}

	public TArray<FSharpherealReflectionPropertyGenerateDefine> PropertyDefine
	{
		get
		{
			FastCheckIsValid();
			return _PropertyDefine ?? (_PropertyDefine = new TArray<FSharpherealReflectionPropertyGenerateDefine>(NativePtr + __PropertyOffset_PropertyDefine, MemoryOwner ?? this));
		}
		set
		{
			PropertyDefine.CopyAssign(value);
		}
	}

	public TArray<FSharpherealReflectionFunctionGenerateDefine> FunctionDefine
	{
		get
		{
			FastCheckIsValid();
			return _FunctionDefine ?? (_FunctionDefine = new TArray<FSharpherealReflectionFunctionGenerateDefine>(NativePtr + __PropertyOffset_FunctionDefine, MemoryOwner ?? this));
		}
		set
		{
			FunctionDefine.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Sharphereal.SharpherealReflectionClassGenerateDefine", ref _ScriptStructPtr);
	}

	public FSharpherealReflectionClassGenerateDefine()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealReflectionClassGenerateDefine(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealReflectionClassGenerateDefine(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealReflectionClassGenerateDefine(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealReflectionClassGenerateDefine(Pointer, MemoryOwner);
	}
}
