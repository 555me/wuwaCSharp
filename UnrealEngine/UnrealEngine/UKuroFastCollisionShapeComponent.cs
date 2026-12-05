#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFastCollision.KuroFastCollisionShapeComponent")]
[UnrealStructLayout(400, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 400)]
public class UKuroFastCollisionShapeComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroFastCollision.KuroFastCollisionShapeComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CenterSource;

	internal static int __PropertyOffset_SceneComponent;

	internal static int __PropertyOffset_RotationSource;

	internal static int __PropertyOffset_RelativeLocation;

	internal static int __PropertyOffset_RelativeRotation;

	internal static int __PropertyOffset_Kind;

	internal static int __PropertyOffset_Center_Manual;

	internal static int __PropertyOffset_bEnableCCD;

	internal static int __PropertyOffset_Channel;

	internal static int __PropertyOffset_QueryMask;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_HalfExtent;

	internal static int __PropertyOffset_BoxRot;

	internal static int __PropertyOffset_Axis;

	internal static int __PropertyOffset_HalfLength;

	internal static int __PropertyOffset_ConeAxis;

	internal static int __PropertyOffset_ConeHalfAngle;

	internal static int __PropertyOffset_ConeHeight;

	internal static int __PropertyOffset_OnKFCBeginOverlap;

	private FKuroFastCollisionOverlapSignature? _OnKFCBeginOverlap;

	internal static int __PropertyOffset_OnKFCEndOverlap;

	private FKuroFastCollisionOverlapSignature? _OnKFCEndOverlap;

	public unsafe EKuroFastCollisionCenterSource CenterSource
	{
		get
		{
			return *(EKuroFastCollisionCenterSource*)(NativePtr + __PropertyOffset_CenterSource);
		}
		set
		{
			*(EKuroFastCollisionCenterSource*)(NativePtr + __PropertyOffset_CenterSource) = value;
		}
	}

	public unsafe TWeakObjectPtr<USceneComponent> SceneComponent
	{
		get
		{
			return *(TWeakObjectPtr<USceneComponent>*)(NativePtr + __PropertyOffset_SceneComponent);
		}
		set
		{
			*(TWeakObjectPtr<USceneComponent>*)(NativePtr + __PropertyOffset_SceneComponent) = value;
		}
	}

	public unsafe EKuroFastCollisionRotationSource RotationSource
	{
		get
		{
			return *(EKuroFastCollisionRotationSource*)(NativePtr + __PropertyOffset_RotationSource);
		}
		set
		{
			*(EKuroFastCollisionRotationSource*)(NativePtr + __PropertyOffset_RotationSource) = value;
		}
	}

	public unsafe FVector RelativeLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_RelativeLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_RelativeLocation) = value;
		}
	}

	public unsafe FRotator RelativeRotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_RelativeRotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_RelativeRotation) = value;
		}
	}

	public unsafe ECollisionShapeKind Kind
	{
		get
		{
			return *(ECollisionShapeKind*)(NativePtr + __PropertyOffset_Kind);
		}
		set
		{
			*(ECollisionShapeKind*)(NativePtr + __PropertyOffset_Kind) = value;
		}
	}

	public unsafe FVector Center_Manual
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Center_Manual);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Center_Manual) = value;
		}
	}

	public unsafe bool bEnableCCD
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableCCD);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableCCD) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionChannel> Channel
	{
		get
		{
			return *(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_Channel);
		}
		set
		{
			*(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_Channel) = value;
		}
	}

	public unsafe int QueryMask
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_QueryMask);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_QueryMask) = value;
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

	public unsafe FVector HalfExtent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_HalfExtent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_HalfExtent) = value;
		}
	}

	public unsafe FQuat BoxRot
	{
		get
		{
			return *(FQuat*)(NativePtr + __PropertyOffset_BoxRot);
		}
		set
		{
			*(FQuat*)(NativePtr + __PropertyOffset_BoxRot) = value;
		}
	}

	public unsafe FVector Axis
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Axis);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Axis) = value;
		}
	}

	public unsafe float HalfLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HalfLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HalfLength) = value;
		}
	}

	public unsafe FVector ConeAxis
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ConeAxis);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ConeAxis) = value;
		}
	}

	public unsafe float ConeHalfAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ConeHalfAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ConeHalfAngle) = value;
		}
	}

	public unsafe float ConeHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ConeHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ConeHeight) = value;
		}
	}

	public FKuroFastCollisionOverlapSignature OnKFCBeginOverlap
	{
		get
		{
			FastCheckIsValid();
			return _OnKFCBeginOverlap ?? (_OnKFCBeginOverlap = new FKuroFastCollisionOverlapSignature(NativePtr + __PropertyOffset_OnKFCBeginOverlap, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnKFCBeginOverlap, value?.NativePtr ?? 0);
		}
	}

	public FKuroFastCollisionOverlapSignature OnKFCEndOverlap
	{
		get
		{
			FastCheckIsValid();
			return _OnKFCEndOverlap ?? (_OnKFCEndOverlap = new FKuroFastCollisionOverlapSignature(NativePtr + __PropertyOffset_OnKFCEndOverlap, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnKFCEndOverlap, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroFastCollisionShapeComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroFastCollisionShapeComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroFastCollisionShapeComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFastCollision.KuroFastCollisionShapeComponent");
	}

	protected UKuroFastCollisionShapeComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
