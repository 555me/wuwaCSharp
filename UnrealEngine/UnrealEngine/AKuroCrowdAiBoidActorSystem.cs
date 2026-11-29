#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCrowdAi.KuroCrowdAiBoidActorSystem")]
[UnrealStructLayout(2608, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2608)]
public class AKuroCrowdAiBoidActorSystem : ABakedBoneMeshActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __InitGpuNpc_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/KuroCrowdAi.KuroCrowdAiBoidActorSystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BakedBoneMeshComp;

	internal static int __PropertyOffset_MaterialControllerComp;

	internal static int __PropertyOffset_MaxBoidCount;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_HalfHeight;

	internal static int __PropertyOffset_RelativeTrans;

	internal static int __PropertyOffset_MaxSpeed;

	internal static int __PropertyOffset_MaxAccel;

	internal static int __PropertyOffset_GroundFriction;

	internal static int __PropertyOffset_MovingRadiusFactor;

	internal static int __PropertyOffset_WalkMinSpeed;

	internal static int __PropertyOffset_IdleMaxSpeed;

	internal static int __PropertyOffset_TurnInterpSpeed;

	internal static int __PropertyOffset_FleeRadius;

	internal static int __PropertyOffset_MovingFleeRadiusFactor;

	internal static int __PropertyOffset_ArrivalRadius;

	internal static int __PropertyOffset_MinDistToNavEdge;

	internal static int __PropertyOffset_ExtraQueryOffset;

	internal static int __PropertyOffset_IdlePerformMinCD;

	internal static int __PropertyOffset_IdlePerformMaxCD;

	internal static int __PropertyOffset_IdlePerformMaxPortion;

	internal static int __PropertyOffset_BoidIdToInstanceIdMap;

	private TMap<int, int>? _BoidIdToInstanceIdMap;

	internal static int __PropertyOffset_AnimStateConfig;

	private TMap<int, EKuroCrowdAiBoidAnimState>? _AnimStateConfig;

	internal static int __PropertyOffset_AnimSequenceConfig;

	private TArray<FKuroCrowdAiAnimSequenceConfig>? _AnimSequenceConfig;

	internal static int __PropertyOffset_MaterialEffectWithTextureConfig;

	private TMap<UKuroMaterialControllerDataAsset, int>? _MaterialEffectWithTextureConfig;

	public unsafe UBakedBoneMeshComponent? BakedBoneMeshComp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBakedBoneMeshComponent>((void**)(NativePtr + __PropertyOffset_BakedBoneMeshComp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BakedBoneMeshComp), value);
		}
	}

	public unsafe UKuroMaterialControllerComponent? MaterialControllerComp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroMaterialControllerComponent>((void**)(NativePtr + __PropertyOffset_MaterialControllerComp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaterialControllerComp), value);
		}
	}

	public unsafe int MaxBoidCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxBoidCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxBoidCount) = value;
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

	public unsafe FTransform RelativeTrans
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_RelativeTrans);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_RelativeTrans) = value;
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

	public unsafe float MovingRadiusFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MovingRadiusFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MovingRadiusFactor) = value;
		}
	}

	public unsafe float WalkMinSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WalkMinSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WalkMinSpeed) = value;
		}
	}

	public unsafe float IdleMaxSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_IdleMaxSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_IdleMaxSpeed) = value;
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

	public unsafe float MovingFleeRadiusFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MovingFleeRadiusFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MovingFleeRadiusFactor) = value;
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

	public unsafe float IdlePerformMinCD
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_IdlePerformMinCD);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_IdlePerformMinCD) = value;
		}
	}

	public unsafe float IdlePerformMaxCD
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_IdlePerformMaxCD);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_IdlePerformMaxCD) = value;
		}
	}

	public unsafe float IdlePerformMaxPortion
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_IdlePerformMaxPortion);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_IdlePerformMaxPortion) = value;
		}
	}

	public TMap<int, int> BoidIdToInstanceIdMap
	{
		get
		{
			FastCheckIsValid();
			return _BoidIdToInstanceIdMap ?? (_BoidIdToInstanceIdMap = new TMap<int, int>(NativePtr + __PropertyOffset_BoidIdToInstanceIdMap, this));
		}
		set
		{
			BoidIdToInstanceIdMap.CopyAssign(value);
		}
	}

	public TMap<int, EKuroCrowdAiBoidAnimState> AnimStateConfig
	{
		get
		{
			FastCheckIsValid();
			return _AnimStateConfig ?? (_AnimStateConfig = new TMap<int, EKuroCrowdAiBoidAnimState>(NativePtr + __PropertyOffset_AnimStateConfig, this));
		}
		set
		{
			AnimStateConfig.CopyAssign(value);
		}
	}

	public TArray<FKuroCrowdAiAnimSequenceConfig> AnimSequenceConfig
	{
		get
		{
			FastCheckIsValid();
			return _AnimSequenceConfig ?? (_AnimSequenceConfig = new TArray<FKuroCrowdAiAnimSequenceConfig>(NativePtr + __PropertyOffset_AnimSequenceConfig, this));
		}
		set
		{
			AnimSequenceConfig.CopyAssign(value);
		}
	}

	public TMap<UKuroMaterialControllerDataAsset, int> MaterialEffectWithTextureConfig
	{
		get
		{
			FastCheckIsValid();
			return _MaterialEffectWithTextureConfig ?? (_MaterialEffectWithTextureConfig = new TMap<UKuroMaterialControllerDataAsset, int>(NativePtr + __PropertyOffset_MaterialEffectWithTextureConfig, this));
		}
		set
		{
			MaterialEffectWithTextureConfig.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroCrowdAiBoidActorSystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroCrowdAiBoidActorSystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SwitchBoidToPerformState(int BoidId)
	{
		__SwitchBoidToPerformState_Internal(NativePtr, BoidId);
	}

	public unsafe int SpawnBoidActor(in FTransform InTransform, bool bForce = true)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = InTransform;
		return __SpawnBoidActor_Internal(NativePtr, in reference, bForce);
	}

	public virtual bool InitGpuNpc()
	{
		return __InitGpuNpc_Internal(NativePtr);
	}

	protected virtual bool InitGpuNpc_Implementation()
	{
		return __InitGpuNpc_Implementation_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SwitchBoidToPerformState_Internal(nint @this, int BoidId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnBoidActor_Internal(nint @this, in FTransform InTransform, bool bForce);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __InitGpuNpc_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __InitGpuNpc_Implementation_Internal(nint @this);

	static AKuroCrowdAiBoidActorSystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCrowdAi.KuroCrowdAiBoidActorSystem");
	}

	protected AKuroCrowdAiBoidActorSystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
