using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.ClimbInfoStruct")]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FClimbInfoStruct : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroAnim.ClimbInfoStruct";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_IsClimbMoving;

	internal static int __PropertyOffset_ClimbInput;

	internal static int __PropertyOffset_OnWallAngle;

	public unsafe bool IsClimbMoving
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsClimbMoving);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsClimbMoving) = value;
		}
	}

	public unsafe FVector2D ClimbInput
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_ClimbInput);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_ClimbInput) = value;
		}
	}

	public unsafe float OnWallAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OnWallAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OnWallAngle) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroAnim.ClimbInfoStruct", ref _ScriptStructPtr);
	}

	public FClimbInfoStruct()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FClimbInfoStruct(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FClimbInfoStruct(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FClimbInfoStruct(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FClimbInfoStruct(Pointer, MemoryOwner);
	}
}
