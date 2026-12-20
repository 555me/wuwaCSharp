#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Sharphereal.SharpherealReflectionStructGenerateDefine")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FSharpherealReflectionStructGenerateDefine : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Sharphereal.SharpherealReflectionStructGenerateDefine";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_Super;

	internal static int __PropertyOffset_PropertyDefine;

	private TArray<FSharpherealReflectionPropertyGenerateDefine>? _PropertyDefine;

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

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Sharphereal.SharpherealReflectionStructGenerateDefine", ref _ScriptStructPtr);
	}

	public FSharpherealReflectionStructGenerateDefine()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealReflectionStructGenerateDefine(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealReflectionStructGenerateDefine(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealReflectionStructGenerateDefine(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealReflectionStructGenerateDefine(Pointer, MemoryOwner);
	}
}
