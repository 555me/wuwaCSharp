using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BasedMovementInfo")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FBasedMovementInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.BasedMovementInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MovementBase;

	internal static int __PropertyOffset_BoneName;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Rotation;

	internal static int __PropertyOffset_bServerHasBaseComponent;

	internal static int __PropertyOffset_bRelativeRotation;

	internal static int __PropertyOffset_bServerHasVelocity;

	public unsafe UPrimitiveComponent? MovementBase
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPrimitiveComponent>((void**)(NativePtr + __PropertyOffset_MovementBase));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MovementBase), value);
		}
	}

	public unsafe FName BoneName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_BoneName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_BoneName) = value;
		}
	}

	public unsafe FVector_NetQuantize100 Location
	{
		get
		{
			return *(FVector_NetQuantize100*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVector_NetQuantize100*)(NativePtr + __PropertyOffset_Location) = value;
		}
	}

	public unsafe FRotator Rotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_Rotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_Rotation) = value;
		}
	}

	public unsafe bool bServerHasBaseComponent
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bServerHasBaseComponent);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bServerHasBaseComponent) = value;
		}
	}

	public unsafe bool bRelativeRotation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRelativeRotation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRelativeRotation) = value;
		}
	}

	public unsafe bool bServerHasVelocity
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bServerHasVelocity);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bServerHasVelocity) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.BasedMovementInfo", ref _ScriptStructPtr);
	}

	public FBasedMovementInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FBasedMovementInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FBasedMovementInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FBasedMovementInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FBasedMovementInfo(Pointer, MemoryOwner);
	}
}
