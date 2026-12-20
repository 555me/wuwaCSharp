using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroFlowerFlyingFocusParams")]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 8)]
public class FKuroFlowerFlyingFocusParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMovement.KuroFlowerFlyingFocusParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CameraPitchDeadZone;

	public unsafe FVector2D CameraPitchDeadZone
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_CameraPitchDeadZone);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_CameraPitchDeadZone) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMovement.KuroFlowerFlyingFocusParams", ref _ScriptStructPtr);
	}

	public FKuroFlowerFlyingFocusParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroFlowerFlyingFocusParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroFlowerFlyingFocusParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroFlowerFlyingFocusParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroFlowerFlyingFocusParams(Pointer, MemoryOwner);
	}
}
