using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroBudClimbingArriveParams")]
[UnrealStructLayout(144, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 144)]
public class FKuroBudClimbingArriveParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMovement.KuroBudClimbingArriveParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_LeftHandArriveDrift;

	internal static int __PropertyOffset_LeftHandArriveSpeed;

	internal static int __PropertyOffset_LeftHandArriveTransform;

	internal static int __PropertyOffset_RightHandArriveDrift;

	internal static int __PropertyOffset_RightHandArriveSpeed;

	internal static int __PropertyOffset_RightHandArriveTransform;

	internal static int __PropertyOffset_FallbackArriveDistance;

	internal static int __PropertyOffset_FallbackArriveDuration;

	internal static int __PropertyOffset_FallbackLaunchSpeed;

	public unsafe float LeftHandArriveDrift
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LeftHandArriveDrift);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LeftHandArriveDrift) = value;
		}
	}

	public unsafe float LeftHandArriveSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LeftHandArriveSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LeftHandArriveSpeed) = value;
		}
	}

	public unsafe FTransform LeftHandArriveTransform
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_LeftHandArriveTransform);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_LeftHandArriveTransform) = value;
		}
	}

	public unsafe float RightHandArriveDrift
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RightHandArriveDrift);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RightHandArriveDrift) = value;
		}
	}

	public unsafe float RightHandArriveSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RightHandArriveSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RightHandArriveSpeed) = value;
		}
	}

	public unsafe FTransform RightHandArriveTransform
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_RightHandArriveTransform);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_RightHandArriveTransform) = value;
		}
	}

	public unsafe float FallbackArriveDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FallbackArriveDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FallbackArriveDistance) = value;
		}
	}

	public unsafe float FallbackArriveDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FallbackArriveDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FallbackArriveDuration) = value;
		}
	}

	public unsafe float FallbackLaunchSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FallbackLaunchSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FallbackLaunchSpeed) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMovement.KuroBudClimbingArriveParams", ref _ScriptStructPtr);
	}

	public FKuroBudClimbingArriveParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroBudClimbingArriveParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroBudClimbingArriveParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroBudClimbingArriveParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroBudClimbingArriveParams(Pointer, MemoryOwner);
	}
}
