using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Level.KeepFollowing;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Level/KeepFollowing/SFreeFollowingConfig.SFreeFollowingConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SFreeFollowingConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/KeepFollowing/SFreeFollowingConfig.SFreeFollowingConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Enable;

	internal static int __PropertyOffset_FollowOnRight;

	internal static int __PropertyOffset_AutoChangeSide;

	internal static int __PropertyOffset_StartFollowingRadius;

	internal static int __PropertyOffset_WalkStartFollowingRadius;

	internal static int __PropertyOffset_FollowRadius;

	internal static int __PropertyOffset_WalkFollowRadius;

	internal static int __PropertyOffset_MaxForwardOffset;

	internal static int __PropertyOffset_FullForwardOffsetSpeed;

	internal static int __PropertyOffset_SideAngleTolerance;

	internal static int __PropertyOffset_OffsetAngle;

	internal static int __PropertyOffset_MovementIntentSmoothingTime;

	internal static int __PropertyOffset_StopConfirmTime;

	internal static int __PropertyOffset_WalkBehindTargetPauseTime;

	internal static int __PropertyOffset_RunReferenceDirectionSmoothingTime;

	internal static int __PropertyOffset_SprintReferenceDirectionSmoothingTime;

	internal static int __PropertyOffset_EnableNavMeshPath;

	internal static int __PropertyOffset_EnableLocalMovementHold;

	internal static int __PropertyOffset_LocalMovementEnterRate;

	internal static int __PropertyOffset_LocalMovementEnterConfirmTime;

	internal static int __PropertyOffset_DebugDraw;

	public unsafe bool Enable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable) = value;
		}
	}

	public unsafe bool FollowOnRight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowOnRight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowOnRight) = value;
		}
	}

	public unsafe bool AutoChangeSide
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoChangeSide);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoChangeSide) = value;
		}
	}

	public unsafe float StartFollowingRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartFollowingRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartFollowingRadius) = value;
		}
	}

	public unsafe float WalkStartFollowingRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkStartFollowingRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkStartFollowingRadius) = value;
		}
	}

	public unsafe float FollowRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowRadius) = value;
		}
	}

	public unsafe float WalkFollowRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkFollowRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkFollowRadius) = value;
		}
	}

	public unsafe float MaxForwardOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxForwardOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxForwardOffset) = value;
		}
	}

	public unsafe float FullForwardOffsetSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FullForwardOffsetSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FullForwardOffsetSpeed) = value;
		}
	}

	public unsafe float SideAngleTolerance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SideAngleTolerance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SideAngleTolerance) = value;
		}
	}

	public unsafe float OffsetAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetAngle) = value;
		}
	}

	public unsafe float MovementIntentSmoothingTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MovementIntentSmoothingTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MovementIntentSmoothingTime) = value;
		}
	}

	public unsafe float StopConfirmTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopConfirmTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopConfirmTime) = value;
		}
	}

	public unsafe float WalkBehindTargetPauseTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkBehindTargetPauseTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkBehindTargetPauseTime) = value;
		}
	}

	public unsafe float RunReferenceDirectionSmoothingTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RunReferenceDirectionSmoothingTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RunReferenceDirectionSmoothingTime) = value;
		}
	}

	public unsafe float SprintReferenceDirectionSmoothingTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintReferenceDirectionSmoothingTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintReferenceDirectionSmoothingTime) = value;
		}
	}

	public unsafe bool EnableNavMeshPath
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableNavMeshPath);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableNavMeshPath) = value;
		}
	}

	public unsafe bool EnableLocalMovementHold
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableLocalMovementHold);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableLocalMovementHold) = value;
		}
	}

	public unsafe float LocalMovementEnterRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocalMovementEnterRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocalMovementEnterRate) = value;
		}
	}

	public unsafe float LocalMovementEnterConfirmTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocalMovementEnterConfirmTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocalMovementEnterConfirmTime) = value;
		}
	}

	public unsafe bool DebugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Level/KeepFollowing/SFreeFollowingConfig.SFreeFollowingConfig", ref _ScriptStructPtr));
	}

	public SFreeFollowingConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SFreeFollowingConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SFreeFollowingConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SFreeFollowingConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SFreeFollowingConfig(Pointer, MemoryOwner);
	}
}
