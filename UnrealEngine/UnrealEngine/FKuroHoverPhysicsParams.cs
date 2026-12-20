using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroHoverPhysicsParams")]
[UnrealStructLayout(12, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 12)]
public class FKuroHoverPhysicsParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMovement.KuroHoverPhysicsParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Acceleration;

	internal static int __PropertyOffset_Deceleration;

	internal static int __PropertyOffset_MaxSpeed;

	public unsafe float Acceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Acceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Acceleration) = value;
		}
	}

	public unsafe float Deceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Deceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Deceleration) = value;
		}
	}

	public unsafe float MaxSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSpeed) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMovement.KuroHoverPhysicsParams", ref _ScriptStructPtr);
	}

	public FKuroHoverPhysicsParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroHoverPhysicsParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroHoverPhysicsParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroHoverPhysicsParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroHoverPhysicsParams(Pointer, MemoryOwner);
	}
}
