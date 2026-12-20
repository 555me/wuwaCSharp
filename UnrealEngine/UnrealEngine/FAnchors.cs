using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Slate.Anchors")]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FAnchors : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Slate.Anchors";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Minimum;

	internal static int __PropertyOffset_Maximum;

	public unsafe FVector2D Minimum
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Minimum);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Minimum) = value;
		}
	}

	public unsafe FVector2D Maximum
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Maximum);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Maximum) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Slate.Anchors", ref _ScriptStructPtr);
	}

	public FAnchors()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAnchors(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAnchors(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAnchors(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAnchors(Pointer, MemoryOwner);
	}
}
