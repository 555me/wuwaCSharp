#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_SceneMovement")]
[UnrealStructLayout(336, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 336)]
public class UKSC_SceneMovement : UKSC_BaseObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_SceneMovement";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnSceneSegmentFinish__DelegateSignature_NativeFunctionPtr;

	public static nint __OnSceneMoveThreshold__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_LoadedSceneSegmentDa;

	private TMap<UKSC_DA_SceneSegmentContainer, int>? _LoadedSceneSegmentDa;

	internal static int __PropertyOffset_MovementDirection;

	internal static int __PropertyOffset_MovementRight;

	internal static int __PropertyOffset_MovementUp;

	internal static int __PropertyOffset_MovementTarget;

	internal static int __PropertyOffset_SegmentRotation;

	internal static int __PropertyOffset_SceneSegmentLength;

	internal static int __PropertyOffset_SceneSegmentCount;

	internal static int __PropertyOffset_SceneSegmentGenerateCount;

	internal static int __PropertyOffset_MoveDistance;

	internal static int __PropertyOffset_OnSceneSegmentFinish;

	private FOnSceneSegmentFinish? _OnSceneSegmentFinish;

	internal static int __PropertyOffset_OnSceneMoveThreshold;

	private FOnSceneMoveThreshold? _OnSceneMoveThreshold;

	internal static int __PropertyOffset_MoveDistanceThreshold;

	internal static int __PropertyOffset_MoveSpeed;

	internal static int __PropertyOffset_SceneSegments;

	private TArray<AKSC_SceneSegment>? _SceneSegments;

	internal static int __PropertyOffset_SceneSegmentContainer;

	public TMap<UKSC_DA_SceneSegmentContainer, int> LoadedSceneSegmentDa
	{
		get
		{
			FastCheckIsValid();
			return _LoadedSceneSegmentDa ?? (_LoadedSceneSegmentDa = new TMap<UKSC_DA_SceneSegmentContainer, int>(NativePtr + __PropertyOffset_LoadedSceneSegmentDa, this));
		}
		set
		{
			LoadedSceneSegmentDa.CopyAssign(value);
		}
	}

	public unsafe FVector MovementDirection
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_MovementDirection);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_MovementDirection) = value;
		}
	}

	public unsafe FVector MovementRight
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_MovementRight);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_MovementRight) = value;
		}
	}

	public unsafe FVector MovementUp
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_MovementUp);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_MovementUp) = value;
		}
	}

	public unsafe FVector MovementTarget
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_MovementTarget);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_MovementTarget) = value;
		}
	}

	public unsafe FRotator SegmentRotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_SegmentRotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_SegmentRotation) = value;
		}
	}

	public unsafe float SceneSegmentLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SceneSegmentLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SceneSegmentLength) = value;
		}
	}

	public unsafe int SceneSegmentCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SceneSegmentCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SceneSegmentCount) = value;
		}
	}

	public unsafe int SceneSegmentGenerateCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SceneSegmentGenerateCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SceneSegmentGenerateCount) = value;
		}
	}

	public unsafe float MoveDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MoveDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MoveDistance) = value;
		}
	}

	public FOnSceneSegmentFinish OnSceneSegmentFinish
	{
		get
		{
			FastCheckIsValid();
			return _OnSceneSegmentFinish ?? (_OnSceneSegmentFinish = new FOnSceneSegmentFinish(NativePtr + __PropertyOffset_OnSceneSegmentFinish, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSceneSegmentFinish, value?.NativePtr ?? 0);
		}
	}

	public FOnSceneMoveThreshold OnSceneMoveThreshold
	{
		get
		{
			FastCheckIsValid();
			return _OnSceneMoveThreshold ?? (_OnSceneMoveThreshold = new FOnSceneMoveThreshold(NativePtr + __PropertyOffset_OnSceneMoveThreshold, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSceneMoveThreshold, value?.NativePtr ?? 0);
		}
	}

	public unsafe float MoveDistanceThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MoveDistanceThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MoveDistanceThreshold) = value;
		}
	}

	public unsafe float MoveSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MoveSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MoveSpeed) = value;
		}
	}

	public TArray<AKSC_SceneSegment> SceneSegments
	{
		get
		{
			FastCheckIsValid();
			return _SceneSegments ?? (_SceneSegments = new TArray<AKSC_SceneSegment>(NativePtr + __PropertyOffset_SceneSegments, this));
		}
		set
		{
			SceneSegments.CopyAssign(value);
		}
	}

	public unsafe UKSC_DA_SceneSegmentContainer? SceneSegmentContainer
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DA_SceneSegmentContainer>((void**)(NativePtr + __PropertyOffset_SceneSegmentContainer));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SceneSegmentContainer), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_SceneMovement()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_SceneMovement(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetSegmentRotation(in FRotator NewSegmentRotation)
	{
		__SetSegmentRotation_Internal(NativePtr, in NewSegmentRotation);
	}

	public void SetSceneSegment(UKSC_DA_SceneSegmentContainer? NewSceneSegment, int GenerateCount = -1)
	{
		__SetSceneSegment_Internal(NativePtr, NewSceneSegment?.NativePtr ?? IntPtr.Zero, GenerateCount);
	}

	public void SetMovementDirection(in FVector NewMovementDirection)
	{
		__SetMovementDirection_Internal(NativePtr, in NewMovementDirection);
	}

	public void D_SetMovementTarget(in FVectorDouble NewMovementTarget)
	{
		__D_SetMovementTarget_Internal(NativePtr, in NewMovementTarget);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSegmentRotation_Internal(nint @this, in FRotator NewSegmentRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSceneSegment_Internal(nint @this, nint NewSceneSegment, int GenerateCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMovementDirection_Internal(nint @this, in FVector NewMovementDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SetMovementTarget_Internal(nint @this, in FVectorDouble NewMovementTarget);

	static UKSC_SceneMovement()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_SceneMovement");
	}

	protected UKSC_SceneMovement(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
