using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCrowdAi.KuroCrowdAiBoidComponent")]
[UnrealStructLayout(592, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 592)]
public class UKuroCrowdAiBoidComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroCrowdAi.KuroCrowdAiBoidComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_UpdatedComponent;

	internal static int __PropertyOffset_BoidId;

	internal static int __PropertyOffset_GroupId;

	internal static int __PropertyOffset_WatchingBoidId;

	internal static int __PropertyOffset_Transform;

	internal static int __PropertyOffset_Velocity;

	internal static int __PropertyOffset_Steering;

	internal static int __PropertyOffset_Gravity;

	internal static int __PropertyOffset_LastTransform;

	internal static int __PropertyOffset_LastVelocity;

	internal static int __PropertyOffset_LastSteering;

	internal static int __PropertyOffset_IsCrowdAiControlled;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_HalfHeight;

	internal static int __PropertyOffset_MaxSpeed;

	internal static int __PropertyOffset_MaxAccel;

	internal static int __PropertyOffset_GroundFriction;

	internal static int __PropertyOffset_LocationOffset;

	internal static int __PropertyOffset_RotationOffset;

	internal static int __PropertyOffset_FleeRadius;

	internal static int __PropertyOffset_ArrivalRadius;

	internal static int __PropertyOffset_MinDistToNavEdge;

	internal static int __PropertyOffset_ExtraQueryOffset;

	internal static int __PropertyOffset_bStickToGround;

	internal static int __PropertyOffset_TurnThresholdSpeed;

	internal static int __PropertyOffset_TurnInterpSpeed;

	internal static int __PropertyOffset_ExtrusionRadius;

	internal static int __PropertyOffset_ShapeCollisionTagName;

	public unsafe USceneComponent? UpdatedComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_UpdatedComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_UpdatedComponent), value);
		}
	}

	public unsafe int BoidId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BoidId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BoidId) = value;
		}
	}

	public unsafe int GroupId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GroupId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GroupId) = value;
		}
	}

	public unsafe int WatchingBoidId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_WatchingBoidId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_WatchingBoidId) = value;
		}
	}

	public unsafe FTransform Transform
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_Transform);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_Transform) = value;
		}
	}

	public unsafe FVector Velocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Velocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Velocity) = value;
		}
	}

	public unsafe FVector Steering
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Steering);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Steering) = value;
		}
	}

	public unsafe FVector Gravity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Gravity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Gravity) = value;
		}
	}

	public unsafe FTransform LastTransform
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_LastTransform);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_LastTransform) = value;
		}
	}

	public unsafe FVector LastVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LastVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LastVelocity) = value;
		}
	}

	public unsafe FVector LastSteering
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LastSteering);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LastSteering) = value;
		}
	}

	public unsafe bool IsCrowdAiControlled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsCrowdAiControlled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsCrowdAiControlled) = value;
		}
	}

	public unsafe float Radius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	public unsafe float HalfHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HalfHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HalfHeight) = value;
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

	public unsafe float MaxAccel
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxAccel);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxAccel) = value;
		}
	}

	public unsafe float GroundFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GroundFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GroundFriction) = value;
		}
	}

	public unsafe FVector LocationOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LocationOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LocationOffset) = value;
		}
	}

	public unsafe FRotator RotationOffset
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_RotationOffset);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_RotationOffset) = value;
		}
	}

	public unsafe float FleeRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FleeRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FleeRadius) = value;
		}
	}

	public unsafe float ArrivalRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ArrivalRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ArrivalRadius) = value;
		}
	}

	public unsafe float MinDistToNavEdge
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinDistToNavEdge);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinDistToNavEdge) = value;
		}
	}

	public unsafe float ExtraQueryOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ExtraQueryOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ExtraQueryOffset) = value;
		}
	}

	public unsafe bool bStickToGround
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStickToGround);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStickToGround) = value;
		}
	}

	public unsafe float TurnThresholdSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TurnThresholdSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TurnThresholdSpeed) = value;
		}
	}

	public unsafe float TurnInterpSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TurnInterpSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TurnInterpSpeed) = value;
		}
	}

	public unsafe float ExtrusionRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ExtrusionRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ExtrusionRadius) = value;
		}
	}

	public unsafe FName ShapeCollisionTagName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_ShapeCollisionTagName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_ShapeCollisionTagName) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCrowdAiBoidComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCrowdAiBoidComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void InitializeShapeBoids()
	{
		__InitializeShapeBoids_Internal(NativePtr);
	}

	public void EnableBoidCollision(bool bEnable)
	{
		__EnableBoidCollision_Internal(NativePtr, bEnable);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitializeShapeBoids_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableBoidCollision_Internal(nint @this, bool bEnable);

	static UKuroCrowdAiBoidComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCrowdAi.KuroCrowdAiBoidComponent");
	}

	protected UKuroCrowdAiBoidComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
