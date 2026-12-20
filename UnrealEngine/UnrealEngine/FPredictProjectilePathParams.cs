#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PredictProjectilePathParams")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 104)]
public class FPredictProjectilePathParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.PredictProjectilePathParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_StartLocation;

	internal static int __PropertyOffset_LaunchVelocity;

	internal static int __PropertyOffset_bTraceWithCollision;

	internal static int __PropertyOffset_ProjectileRadius;

	internal static int __PropertyOffset_MaxSimTime;

	internal static int __PropertyOffset_bTraceWithChannel;

	internal static int __PropertyOffset_TraceChannel;

	internal static int __PropertyOffset_ObjectTypes;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _ObjectTypes;

	internal static int __PropertyOffset_ActorsToIgnore;

	private TArray<AActor>? _ActorsToIgnore;

	internal static int __PropertyOffset_SimFrequency;

	internal static int __PropertyOffset_OverrideGravityZ;

	internal static int __PropertyOffset_DrawDebugType;

	internal static int __PropertyOffset_DrawDebugTime;

	internal static int __PropertyOffset_bTraceComplex;

	internal static int __PropertyOffset_bOverrideGravity;

	internal static int __PropertyOffset_OverrideGravity;

	public unsafe FVector StartLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_StartLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_StartLocation) = value;
		}
	}

	public unsafe FVector LaunchVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LaunchVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LaunchVelocity) = value;
		}
	}

	public unsafe bool bTraceWithCollision
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTraceWithCollision);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTraceWithCollision) = value;
		}
	}

	public unsafe float ProjectileRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ProjectileRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ProjectileRadius) = value;
		}
	}

	public unsafe float MaxSimTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSimTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSimTime) = value;
		}
	}

	public unsafe bool bTraceWithChannel
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTraceWithChannel);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTraceWithChannel) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionChannel> TraceChannel
	{
		get
		{
			return *(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_TraceChannel);
		}
		set
		{
			*(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_TraceChannel) = value;
		}
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>> ObjectTypes
	{
		get
		{
			FastCheckIsValid();
			return _ObjectTypes ?? (_ObjectTypes = new TArray<TEnumAsByte<EObjectTypeQuery>>(NativePtr + __PropertyOffset_ObjectTypes, MemoryOwner ?? this));
		}
		set
		{
			ObjectTypes.CopyAssign(value);
		}
	}

	public TArray<AActor> ActorsToIgnore
	{
		get
		{
			FastCheckIsValid();
			return _ActorsToIgnore ?? (_ActorsToIgnore = new TArray<AActor>(NativePtr + __PropertyOffset_ActorsToIgnore, MemoryOwner ?? this));
		}
		set
		{
			ActorsToIgnore.CopyAssign(value);
		}
	}

	public unsafe float SimFrequency
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SimFrequency);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SimFrequency) = value;
		}
	}

	public unsafe float OverrideGravityZ
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OverrideGravityZ);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OverrideGravityZ) = value;
		}
	}

	public unsafe TEnumAsByte<EDrawDebugTrace> DrawDebugType
	{
		get
		{
			return *(TEnumAsByte<EDrawDebugTrace>*)(NativePtr + __PropertyOffset_DrawDebugType);
		}
		set
		{
			*(TEnumAsByte<EDrawDebugTrace>*)(NativePtr + __PropertyOffset_DrawDebugType) = value;
		}
	}

	public unsafe float DrawDebugTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DrawDebugTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DrawDebugTime) = value;
		}
	}

	public unsafe bool bTraceComplex
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTraceComplex);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTraceComplex) = value;
		}
	}

	public unsafe bool bOverrideGravity
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideGravity);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideGravity) = value;
		}
	}

	public unsafe FVector OverrideGravity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_OverrideGravity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_OverrideGravity) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.PredictProjectilePathParams", ref _ScriptStructPtr);
	}

	public FPredictProjectilePathParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FPredictProjectilePathParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FPredictProjectilePathParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FPredictProjectilePathParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FPredictProjectilePathParams(Pointer, MemoryOwner);
	}
}
