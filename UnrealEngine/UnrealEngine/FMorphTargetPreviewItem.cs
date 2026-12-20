using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MorphTargetPreviewItem")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FMorphTargetPreviewItem : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.MorphTargetPreviewItem";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MorphName;

	internal static int __PropertyOffset_PreviewValue;

	public unsafe string MorphName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_MorphName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_MorphName), value);
		}
	}

	public unsafe float PreviewValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PreviewValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PreviewValue) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.MorphTargetPreviewItem", ref _ScriptStructPtr);
	}

	public FMorphTargetPreviewItem()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMorphTargetPreviewItem(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMorphTargetPreviewItem(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMorphTargetPreviewItem(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMorphTargetPreviewItem(Pointer, MemoryOwner);
	}
}
