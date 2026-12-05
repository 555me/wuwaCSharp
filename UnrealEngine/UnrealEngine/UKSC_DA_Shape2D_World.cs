using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_Shape2D_World")]
[UnrealStructLayout(432, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 432)]
public class UKSC_DA_Shape2D_World : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_Shape2D_World";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Gravity;

	internal static int __PropertyOffset_GravityDir;

	internal static int __PropertyOffset_RotateRange;

	internal static int __PropertyOffset_RotateDuration;

	internal static int __PropertyOffset_LaunchSpeed;

	internal static int __PropertyOffset_DirectionCurve;

	internal static int __PropertyOffset_LaunchHitEffect;

	internal static int __PropertyOffset_LaunchHitEffectPower1;

	internal static int __PropertyOffset_LaunchHitEffectPower2;

	internal static int __PropertyOffset_LaunchHitEffectPower3;

	internal static int __PropertyOffset_LaunchHitEffectOffset;

	internal static int __PropertyOffset_InitLocation;

	internal static int __PropertyOffset_MoveDelaySeconds;

	internal static int __PropertyOffset_MoveDelayMaxDistance;

	internal static int __PropertyOffset_MoveMaxDistanceNeedSpeed;

	internal static int __PropertyOffset_MoveDistanceInertialSpeed;

	internal static int __PropertyOffset_CollisionDamageId0;

	internal static int __PropertyOffset_CollisionDamageId1;

	internal static int __PropertyOffset_CollisionDamageId2;

	internal static int __PropertyOffset_CollisionDamageId3;

	internal static int __PropertyOffset_PowerCollisionTag1;

	internal static int __PropertyOffset_PowerCollisionTag2;

	internal static int __PropertyOffset_PowerCollisionTag3;

	internal static int __PropertyOffset_PowerCollisionBuff1;

	internal static int __PropertyOffset_PowerCollisionBuff2;

	internal static int __PropertyOffset_PowerCollisionBuff3;

	internal static int __PropertyOffset_CollisionDamageEffect0;

	internal static int __PropertyOffset_CollisionDamageEffect1;

	internal static int __PropertyOffset_CollisionDamageEffect2;

	internal static int __PropertyOffset_CollisionDamageEffect3;

	internal static int __PropertyOffset_CollisionDamageEffectMaxCount;

	internal static int __PropertyOffset_PowerCollisionCount1;

	internal static int __PropertyOffset_PowerCollisionCount2;

	internal static int __PropertyOffset_PowerCollisionCount3;

	internal static int __PropertyOffset_RecoverSprintEnergy;

	internal static int __PropertyOffset_RecoverSprintEnergyCD;

	internal static int __PropertyOffset_CollisionDamageCD;

	internal static int __PropertyOffset_CollisionDamageCDInIgnore;

	internal static int __PropertyOffset_DisableCollisionDamageTag;

	internal static int __PropertyOffset_DeadTag;

	internal static int __PropertyOffset_PlayerBeHitColor;

	internal static int __PropertyOffset_PlayerBeHitColorCD;

	internal static int __PropertyOffset_EnemyBeHitColor;

	internal static int __PropertyOffset_EnemyBeHitColorCD;

	internal static int __PropertyOffset_BeHitColorDuration;

	public unsafe float Gravity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Gravity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Gravity) = value;
		}
	}

	public unsafe FVector2D GravityDir
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_GravityDir);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_GravityDir) = value;
		}
	}

	public unsafe float RotateRange
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotateRange);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotateRange) = value;
		}
	}

	public unsafe float RotateDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotateDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotateDuration) = value;
		}
	}

	public unsafe float LaunchSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LaunchSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LaunchSpeed) = value;
		}
	}

	public unsafe UCurveFloat? DirectionCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_DirectionCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DirectionCurve), value);
		}
	}

	public unsafe UEffectModelBase? LaunchHitEffect
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_LaunchHitEffect));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LaunchHitEffect), value);
		}
	}

	public unsafe UEffectModelBase? LaunchHitEffectPower1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_LaunchHitEffectPower1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LaunchHitEffectPower1), value);
		}
	}

	public unsafe UEffectModelBase? LaunchHitEffectPower2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_LaunchHitEffectPower2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LaunchHitEffectPower2), value);
		}
	}

	public unsafe UEffectModelBase? LaunchHitEffectPower3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_LaunchHitEffectPower3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LaunchHitEffectPower3), value);
		}
	}

	public unsafe FTransform LaunchHitEffectOffset
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_LaunchHitEffectOffset);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_LaunchHitEffectOffset) = value;
		}
	}

	public unsafe FVector2D InitLocation
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_InitLocation);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_InitLocation) = value;
		}
	}

	public unsafe float MoveDelaySeconds
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MoveDelaySeconds);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MoveDelaySeconds) = value;
		}
	}

	public unsafe float MoveDelayMaxDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MoveDelayMaxDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MoveDelayMaxDistance) = value;
		}
	}

	public unsafe float MoveMaxDistanceNeedSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MoveMaxDistanceNeedSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MoveMaxDistanceNeedSpeed) = value;
		}
	}

	public unsafe float MoveDistanceInertialSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MoveDistanceInertialSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MoveDistanceInertialSpeed) = value;
		}
	}

	public unsafe long CollisionDamageId0
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_CollisionDamageId0);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_CollisionDamageId0) = value;
		}
	}

	public unsafe long CollisionDamageId1
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_CollisionDamageId1);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_CollisionDamageId1) = value;
		}
	}

	public unsafe long CollisionDamageId2
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_CollisionDamageId2);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_CollisionDamageId2) = value;
		}
	}

	public unsafe long CollisionDamageId3
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_CollisionDamageId3);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_CollisionDamageId3) = value;
		}
	}

	public unsafe FGameplayTag PowerCollisionTag1
	{
		get
		{
			return *(FGameplayTag*)(NativePtr + __PropertyOffset_PowerCollisionTag1);
		}
		set
		{
			*(FGameplayTag*)(NativePtr + __PropertyOffset_PowerCollisionTag1) = value;
		}
	}

	public unsafe FGameplayTag PowerCollisionTag2
	{
		get
		{
			return *(FGameplayTag*)(NativePtr + __PropertyOffset_PowerCollisionTag2);
		}
		set
		{
			*(FGameplayTag*)(NativePtr + __PropertyOffset_PowerCollisionTag2) = value;
		}
	}

	public unsafe FGameplayTag PowerCollisionTag3
	{
		get
		{
			return *(FGameplayTag*)(NativePtr + __PropertyOffset_PowerCollisionTag3);
		}
		set
		{
			*(FGameplayTag*)(NativePtr + __PropertyOffset_PowerCollisionTag3) = value;
		}
	}

	public unsafe UKSC_DA_Buff? PowerCollisionBuff1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DA_Buff>((void**)(NativePtr + __PropertyOffset_PowerCollisionBuff1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PowerCollisionBuff1), value);
		}
	}

	public unsafe UKSC_DA_Buff? PowerCollisionBuff2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DA_Buff>((void**)(NativePtr + __PropertyOffset_PowerCollisionBuff2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PowerCollisionBuff2), value);
		}
	}

	public unsafe UKSC_DA_Buff? PowerCollisionBuff3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DA_Buff>((void**)(NativePtr + __PropertyOffset_PowerCollisionBuff3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PowerCollisionBuff3), value);
		}
	}

	public unsafe UEffectModelBase? CollisionDamageEffect0
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_CollisionDamageEffect0));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CollisionDamageEffect0), value);
		}
	}

	public unsafe UEffectModelBase? CollisionDamageEffect1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_CollisionDamageEffect1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CollisionDamageEffect1), value);
		}
	}

	public unsafe UEffectModelBase? CollisionDamageEffect2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_CollisionDamageEffect2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CollisionDamageEffect2), value);
		}
	}

	public unsafe UEffectModelBase? CollisionDamageEffect3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_CollisionDamageEffect3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CollisionDamageEffect3), value);
		}
	}

	public unsafe byte CollisionDamageEffectMaxCount
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_CollisionDamageEffectMaxCount);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_CollisionDamageEffectMaxCount) = value;
		}
	}

	public unsafe int PowerCollisionCount1
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PowerCollisionCount1);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PowerCollisionCount1) = value;
		}
	}

	public unsafe int PowerCollisionCount2
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PowerCollisionCount2);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PowerCollisionCount2) = value;
		}
	}

	public unsafe int PowerCollisionCount3
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PowerCollisionCount3);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PowerCollisionCount3) = value;
		}
	}

	public unsafe float RecoverSprintEnergy
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RecoverSprintEnergy);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RecoverSprintEnergy) = value;
		}
	}

	public unsafe float RecoverSprintEnergyCD
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RecoverSprintEnergyCD);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RecoverSprintEnergyCD) = value;
		}
	}

	public unsafe float CollisionDamageCD
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CollisionDamageCD);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CollisionDamageCD) = value;
		}
	}

	public unsafe float CollisionDamageCDInIgnore
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CollisionDamageCDInIgnore);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CollisionDamageCDInIgnore) = value;
		}
	}

	public unsafe FGameplayTag DisableCollisionDamageTag
	{
		get
		{
			return *(FGameplayTag*)(NativePtr + __PropertyOffset_DisableCollisionDamageTag);
		}
		set
		{
			*(FGameplayTag*)(NativePtr + __PropertyOffset_DisableCollisionDamageTag) = value;
		}
	}

	public unsafe FGameplayTag DeadTag
	{
		get
		{
			return *(FGameplayTag*)(NativePtr + __PropertyOffset_DeadTag);
		}
		set
		{
			*(FGameplayTag*)(NativePtr + __PropertyOffset_DeadTag) = value;
		}
	}

	public unsafe FLinearColor PlayerBeHitColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_PlayerBeHitColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_PlayerBeHitColor) = value;
		}
	}

	public unsafe float PlayerBeHitColorCD
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PlayerBeHitColorCD);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PlayerBeHitColorCD) = value;
		}
	}

	public unsafe FLinearColor EnemyBeHitColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_EnemyBeHitColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_EnemyBeHitColor) = value;
		}
	}

	public unsafe float EnemyBeHitColorCD
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EnemyBeHitColorCD);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EnemyBeHitColorCD) = value;
		}
	}

	public unsafe float BeHitColorDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BeHitColorDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BeHitColorDuration) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_DA_Shape2D_World()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DA_Shape2D_World(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_DA_Shape2D_World()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_Shape2D_World");
	}

	protected UKSC_DA_Shape2D_World(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
