using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Sharphereal.SharpherealReflectionPropertyTypeGenerateDefine")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FSharpherealReflectionPropertyTypeGenerateDefine : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Sharphereal.SharpherealReflectionPropertyTypeGenerateDefine";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TypeCode;

	internal static int __PropertyOffset_MetaType;

	public unsafe ESharpherealReflectionTypeCode TypeCode
	{
		get
		{
			return *(ESharpherealReflectionTypeCode*)(NativePtr + __PropertyOffset_TypeCode);
		}
		set
		{
			*(ESharpherealReflectionTypeCode*)(NativePtr + __PropertyOffset_TypeCode) = value;
		}
	}

	public unsafe string MetaType
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_MetaType));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_MetaType), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Sharphereal.SharpherealReflectionPropertyTypeGenerateDefine", ref _ScriptStructPtr);
	}

	public FSharpherealReflectionPropertyTypeGenerateDefine()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealReflectionPropertyTypeGenerateDefine(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealReflectionPropertyTypeGenerateDefine(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealReflectionPropertyTypeGenerateDefine(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealReflectionPropertyTypeGenerateDefine(Pointer, MemoryOwner);
	}
}
