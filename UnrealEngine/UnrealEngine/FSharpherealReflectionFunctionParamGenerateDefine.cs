#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Sharphereal.SharpherealReflectionFunctionParamGenerateDefine")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FSharpherealReflectionFunctionParamGenerateDefine : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Sharphereal.SharpherealReflectionFunctionParamGenerateDefine";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_Mode;

	internal static int __PropertyOffset_TypeDefine;

	private TArray<FSharpherealReflectionPropertyTypeGenerateDefine>? _TypeDefine;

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

	public unsafe ESharpherealReflectionUFunctionParamMode Mode
	{
		get
		{
			return *(ESharpherealReflectionUFunctionParamMode*)(NativePtr + __PropertyOffset_Mode);
		}
		set
		{
			*(ESharpherealReflectionUFunctionParamMode*)(NativePtr + __PropertyOffset_Mode) = value;
		}
	}

	public TArray<FSharpherealReflectionPropertyTypeGenerateDefine> TypeDefine
	{
		get
		{
			FastCheckIsValid();
			return _TypeDefine ?? (_TypeDefine = new TArray<FSharpherealReflectionPropertyTypeGenerateDefine>(NativePtr + __PropertyOffset_TypeDefine, MemoryOwner ?? this));
		}
		set
		{
			TypeDefine.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Sharphereal.SharpherealReflectionFunctionParamGenerateDefine", ref _ScriptStructPtr);
	}

	public FSharpherealReflectionFunctionParamGenerateDefine()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealReflectionFunctionParamGenerateDefine(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealReflectionFunctionParamGenerateDefine(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealReflectionFunctionParamGenerateDefine(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealReflectionFunctionParamGenerateDefine(Pointer, MemoryOwner);
	}
}
